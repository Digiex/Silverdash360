// The picture page on Avalonia, from PicturePage.xaml.cs: shows the pictures queued in MediaService. Left and right go
// through them, A starts or stops a slideshow, B goes back. A picture is fetched by URL like the player's media (from
// a media server, or the dashboard's own server for a file on a drive), then decoded off the UI thread to fit the
// screen. Its layout, from PicturePage.xaml, is PicturePage.axaml.
using System;
using System.IO;
using Adk360.Controls;
using Adk360.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Silverdash360.Core;
using Silverdash360.Modules;
using Silverdash360.Services.Media;

namespace Silverdash360.Pages
{
    public sealed partial class PicturePage : AppPage
    {
        public const string Address = "/Pages/PicturePage.xaml";

        // The file is read whole into the console's small memory: larger ones aren't tried.
        private const long MaxBytes = 24L << 20;
        private const int SlideMs = 5000;

        private readonly DashboardContext context;
        // The compat timer (Compat/Threading.cs), not Avalonia's: Avalonia's stops for good after a Tick that throws.
        private readonly System.Windows.Threading.DispatcherTimer slideshow = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromMilliseconds(SlideMs) };
        private bool retried;
        // Counts the pictures asked for, so a late one doesn't replace a newer. Read on the fetches' threads too.
        private volatile int loads;
        // Whether the picture asked for last is still on its way: the slideshow waits for it.
        private bool loading;

        public PicturePage(DashboardContext context)
        {
            this.context = context;
            InitializeComponent();
            // Not past a picture that hasn't arrived: on a slow link none would ever be shown.
            slideshow.Tick += delegate
            {
                if (!loading)
                {
                    Step(1);
                }
            };
            AddHandler(GamePad.ButtonDownEvent, (object sender, GamePadButtonEventArgs e) => OnButtonDown(e));
            AddHandler(GamePad.MediaCommandEvent, (object sender, GamePadMediaCommandEventArgs e) => e.Handled = Do(e.Command));
        }

        private MediaService Media { get { return context.Media; } }

        /// <summary>The page while it's shown, for the debug server.</summary>
        public static PicturePage Current { get; private set; }

        /// <summary>The picture's size once decoded, or empty.</summary>
        public Size PictureSize
        {
            get
            {
                Bitmap bitmap = picture.Source as Bitmap;
                return bitmap != null ? new Size(bitmap.PixelSize.Width, bitmap.PixelSize.Height) : new Size();
            }
        }

        public string Status { get { return statusText.Text; } }

        protected override void OnNavigatedTo(NavigationArgs e)
        {
            Current = this;
            Show();
            FocusHelper.Focus(holder);
        }

        protected override void OnNavigatedFrom()
        {
            if (Current == this)
            {
                Current = null;
            }
            slideshow.Stop();
            Adk360.Platform.ScreenSaver.Suppressed = false;
            loads++;
            loading = false;
            SetPicture(null);
        }

        private void OnButtonDown(GamePadButtonEventArgs e)
        {
            switch (e.Button)
            {
                case GamePadButton.DPadLeft:
                    Step(-1);
                    e.Handled = true;
                    break;
                case GamePadButton.DPadRight:
                    Step(1);
                    e.Handled = true;
                    break;
                case GamePadButton.A:
                    RunSlideshow(!slideshow.IsEnabled);
                    e.Handled = true;
                    break;
            }
        }

        private void RunSlideshow(bool run)
        {
            if (run)
            {
                slideshow.Start();
            }
            else
            {
                slideshow.Stop();
            }
            // A slideshow goes on with no button pressed, so the screen isn't dimmed over it; over a single picture,
            // which stays as it is, it still is.
            Adk360.Platform.ScreenSaver.Suppressed = run && Media.Queue != null && Media.Queue.Count > 1;
            statusText.Text = Legend();
        }

        // A media remote's buttons; false for one the page has no use for.
        private bool Do(MediaCommand command)
        {
            switch (command)
            {
                case MediaCommand.Next: Step(1); return true;
                case MediaCommand.Previous: Step(-1); return true;
                case MediaCommand.Play: RunSlideshow(true); return true;
                case MediaCommand.Pause: RunSlideshow(false); return true;
                case MediaCommand.PlayPause: RunSlideshow(!slideshow.IsEnabled); return true;
                case MediaCommand.Stop: Frame?.GoBack(); return true;
                default: return false;
            }
        }

        public void Step(int step)
        {
            if (Media.Queue == null || Media.Queue.Count == 0)
            {
                return;
            }
            Media.Position = (Media.Position + step + Media.Queue.Count) % Media.Queue.Count;
            Show();
        }

        private string Legend()
        {
            return Strings.Format(slideshow.IsEnabled ? "Picture.Legend.StopSlideshow" : "Picture.Legend.StartSlideshow",
                                  Media.Position + 1, Media.Queue != null ? Media.Queue.Count : 0);
        }

        private void Show()
        {
            MediaEntry entry = Media.Current;
            if (entry == null)
            {
                statusText.Text = Strings.Get("Picture.NothingToShow");
                return;
            }
            nameText.Text = entry.Name;
            if (entry.Size > MaxBytes)
            {
                loads++;
                loading = false;
                SetPicture(null);
                statusText.Text = Strings.Format("Picture.TooLarge", Legend());
                return;
            }
            retried = false;
            Load(entry);
        }

        private void Load(MediaEntry entry)
        {
            statusText.Text = Legend();
            int load = ++loads;
            loading = true;
            Uri url;
            try
            {
                url = entry.Source.Locate(entry);
            }
            catch (Exception e)
            {
                loading = false;
                SetPicture(null);
                statusText.Text = Strings.Format("Picture.CantShowBecause", e.Message, Legend());
                return;
            }
            Core.Background.Run(() => Fetch(url, () => load != loads), delegate(Bitmap bitmap, Exception error)
            {
                if (load != loads)
                {
                    if (bitmap != null)
                    {
                        bitmap.Dispose();
                    }
                    return;
                }
                loading = false;
                if (error == null && bitmap != null)
                {
                    SetPicture(bitmap);
                    // Each picture gets its full time on screen, however long it took to arrive.
                    if (slideshow.IsEnabled)
                    {
                        slideshow.Stop();
                        slideshow.Start();
                    }
                    return;
                }
                if (error is Http.TooLargeException)
                {
                    SetPicture(null);
                    statusText.Text = Strings.Format("Picture.TooLarge", Legend());
                    return;
                }
                Log.Write("Picture failed: {0}: {1}", entry, error != null ? error.Message : "");
                // A file from a drive, which loopback may not have reached:
                // once more, through the console's own address.
                if (!retried && entry.Url == null && Media.UseConsoleAddress())
                {
                    retried = true;
                    Load(entry);
                    return;
                }
                SetPicture(null);
                statusText.Text = Strings.Format("Picture.CantShow", Legend());
            });
        }

        // On a background thread: the file, then the picture decoded small enough for the screen. Null once stale
        // says another picture was asked for since, which spares the rest of the work. A file past MaxBytes isn't
        // read, whatever size its entry gave.
        private static Bitmap Fetch(Uri url, Func<bool> stale)
        {
            byte[] bytes;
            using (Http.Response response = Http.Send("GET", url, null, null))
            {
                if (response.Status != 200)
                {
                    throw new IOException(Strings.Format("MediaSource.Http.Answered", url, response.Status));
                }
                if (stale())
                {
                    return null;
                }
                bytes = response.ReadBytes(MaxBytes);
            }
            if (stale())
            {
                return null;
            }
            int width, height;
            double scale = ImageSize.Read(bytes, out width, out height) ? FitScale(width, height) : 1;
            using (MemoryStream stream = new MemoryStream(bytes))
            {
                // Never larger than it is: the screen scales a small one up as it's drawn.
                return scale < 1
                    ? Bitmap.DecodeToWidth(stream, Math.Max(1, (int)Math.Round(width * scale)), BitmapInterpolationMode.MediumQuality)
                    : new Bitmap(stream);
            }
        }

        // How much smaller a picture is shown: to fit the output's pixels, 1920x1080 on 1080p, both ways.
        private static double FitScale(int width, int height)
        {
            Adk360.Platform.XsdkGpu gpu = Adk360.Platform.XboxApp.Gpu;
            double screenWidth = gpu != null ? gpu.Width : 1280;
            double screenHeight = gpu != null ? gpu.Height : 720;
            return Math.Min(screenWidth / width, screenHeight / height);
        }

        private void SetPicture(Bitmap bitmap)
        {
            Bitmap old = picture.Source as Bitmap;
            picture.Source = bitmap;
            if (old != null && old != bitmap)
            {
                old.Dispose();
            }
        }

        /// <summary>For the XAML previewer only: the layout, with no dashboard behind it. Code that calls it doesn't build.</summary>
        [System.Obsolete("For the XAML previewer only: give the page its DashboardContext.", true)]
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public PicturePage()
        {
            InitializeComponent();
            picture.Source = DesignSamples.Picture("SplashScreenImage.png");
            nameText.Text = "SplashScreenImage.png";
            statusText.Text = "1280 x 720";
        }
    }
}

// The picture page on Avalonia, from PicturePage.xaml and PicturePage.xaml.cs: shows the pictures queued in
// MediaService. Left and right go through them, A starts or stops a slideshow, B goes back. A picture is fetched by
// URL like the player's media (from a media server, or the dashboard's own server for a file on a drive), then
// decoded off the UI thread to the screen's width.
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
    public sealed class PicturePage : AppPage
    {
        public const string Address = "/Pages/PicturePage.xaml";

        // The file is read whole into the console's small memory: larger ones aren't tried.
        private const long MaxBytes = 24L << 20;
        private const int SlideMs = 5000;
        // Decoded no wider than the screen.
        private const int DecodeWidth = 1280;

        private readonly DashboardContext context;
        private readonly DispatcherTimer slideshow = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(SlideMs) };
        private readonly Image picture = new Image { Stretch = Stretch.Uniform };
        // Holds focus, so the controller's buttons reach the page.
        private readonly Border holder = new Border { Focusable = true, Background = Brushes.Transparent };
        private readonly TextBlock nameText = new Adk360.Controls.TextLabel { FontSize = 24, Foreground = Brushes.White };
        private readonly TextBlock statusText = new Adk360.Controls.TextLabel
        {
            FontSize = 18, Foreground = Silverdash360.Controls.Theme.SubText, Margin = new Thickness(0, 4, 0, 0),
        };
        private bool retried;
        // Counts the pictures asked for, so a late one doesn't replace a newer.
        private int loads;

        public PicturePage(DashboardContext context)
        {
            this.context = context;
            holder.Child = picture;
            Content = new Panel
            {
                Background = Brushes.Black,
                Children =
                {
                    holder,
                    new StackPanel { Margin = new Thickness(64, 36), VerticalAlignment = VerticalAlignment.Bottom, Children = { nameText, statusText } },
                },
            };
            slideshow.Tick += delegate { Step(1); };
            AddHandler(GamePad.ButtonDownEvent, (object sender, GamePadButtonEventArgs e) => OnButtonDown(e));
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
            loads++;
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
                    if (slideshow.IsEnabled)
                    {
                        slideshow.Stop();
                    }
                    else
                    {
                        slideshow.Start();
                    }
                    statusText.Text = Legend();
                    e.Handled = true;
                    break;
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
            Uri url;
            try
            {
                url = entry.Source.Locate(entry);
            }
            catch (Exception e)
            {
                SetPicture(null);
                statusText.Text = Strings.Format("Picture.CantShowBecause", e.Message, Legend());
                return;
            }
            Core.Background.Run(() => Fetch(url), delegate(Bitmap bitmap, Exception error)
            {
                if (load != loads)
                {
                    if (bitmap != null)
                    {
                        bitmap.Dispose();
                    }
                    return;
                }
                if (error == null && bitmap != null)
                {
                    SetPicture(bitmap);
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

        // On a background thread: the file, then the picture decoded small enough for the screen.
        private static Bitmap Fetch(Uri url)
        {
            byte[] bytes;
            using (Http.Response response = Http.Send("GET", url, null, null))
            {
                if (response.Status != 200)
                {
                    throw new IOException(Strings.Format("MediaSource.Http.Answered", url, response.Status));
                }
                bytes = response.ReadBytes();
            }
            using (MemoryStream stream = new MemoryStream(bytes))
            {
                return Bitmap.DecodeToWidth(stream, DecodeWidth, BitmapInterpolationMode.MediumQuality);
            }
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
    }
}

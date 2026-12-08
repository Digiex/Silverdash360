using System.Linq;
using Adk360.Controls;
using Adk360.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Silverdash360.Controls;
using Silverdash360.Core;
using Silverdash360.Model;
using Silverdash360.Lists;

namespace Silverdash360.Modules
{
    /// <summary>
    /// The signed-in profile's gamer card and the titles it played with their
    /// achievement progress. A opens a title, Y signs in or switches profile,
    /// X shows friends.
    /// </summary>
    public sealed class ProfileModule : DashboardModule
    {
        private Image picture;
        private TextBlock initials;
        private TextBlock gamertag;
        private TextBlock gamerscore;
        private TextBlock details;
        private TextBlock motto;
        private TileGrid played;

        public ProfileModule(DashboardContext context) : base(context)
        {
        }

        public override string Id { get { return "me"; } }
        public override string Header { get { return Strings.Get("Hub.Section.Me"); } }
        public override int Order { get { return 40; } }
        public override string Legend { get { return Strings.Get("Me.Legend"); } }

        protected override Control CreateView()
        {
            Grid view = new Grid { ColumnDefinitions = new ColumnDefinitions("380,*") };

            StackPanel card = new StackPanel { Margin = new Thickness(0, 0, 32, 0) };
            Grid frame = new Grid { Width = 128, Height = 128, HorizontalAlignment = HorizontalAlignment.Left, Background = Theme.Panel };
            initials = Theme.TextBlock("", 52, Theme.Text);
            initials.HorizontalAlignment = HorizontalAlignment.Center;
            initials.VerticalAlignment = VerticalAlignment.Center;
            frame.Children.Add(initials);
            picture = new Image { Stretch = Stretch.UniformToFill };
            frame.Children.Add(picture);
            card.Children.Add(frame);
            gamertag = Theme.TextBlock("", 38, Theme.Text);
            gamertag.Margin = new Thickness(0, 16, 0, 0);
            card.Children.Add(gamertag);
            gamerscore = Theme.TextBlock("", 26, Theme.Accent);
            card.Children.Add(gamerscore);
            details = Theme.TextBlock("", 18, Theme.SubText);
            details.TextWrapping = TextWrapping.Wrap;
            details.Margin = new Thickness(0, 12, 0, 0);
            card.Children.Add(details);
            motto = Theme.TextBlock("", 18, Theme.Text);
            motto.TextWrapping = TextWrapping.Wrap;
            motto.FontStyle = FontStyle.Italic;
            motto.Margin = new Thickness(0, 12, 0, 0);
            card.Children.Add(motto);
            view.Children.Add(card);

            played = new TileGrid
            {
                Direction = ScrollDirection.Vertical,
                Lines = 1,
                TileWidth = 760,
                TileHeight = 76,
                Spacing = 10,
                TileTemplate = new RowTemplate(o => Row((TitleEntry)o)),
            };
            Avalonia.Controls.Grid.SetColumn(played, 1);
            view.Children.Add(played);

            ForwardEdges(played, Edge.Left, Edge.Right);
            Grid = played;
            played.ItemInvoked += delegate(object sender, ItemEventArgs e) { Context.OpenTitle((TitleEntry)e.Item); };
            played.ItemButton += delegate(object sender, ItemEventArgs e)
            {
                Gamer gamer = Context.Library.Gamer;
                if (e.Button == GamePadButton.Y)
                {
                    Context.Profiles.ShowSignin();
                    e.Handled = true;
                }
                else if (e.Button == GamePadButton.X && gamer != null)
                {
                    Context.Profiles.ShowFriends(gamer);
                    e.Handled = true;
                }
            };
            return view;
        }

        private RowData Row(TitleEntry title)
        {
            return new RowData
            {
                Title = title.Name,
                Subtitle = ProfileCard.PlayedSubtitle(title),
                Detail = ProfileCard.PlayedDetail(title),
                Progress = title.Played.Progress,
                ArtSeed = title.TitleId,
                Art = done => Context.Images.TitleArt(title, Context.UserIndex, image => done(image)),
            };
        }

        public override void Activate()
        {
            Focus(played);
        }

        public override void Refresh()
        {
            if (played == null)
            {
                return;
            }
            Gamer gamer = Context.Library.Gamer;
            ProfileCard card = ProfileCard.For(gamer);
            picture.Source = null;
            gamertag.Text = card.Gamertag;
            gamerscore.Text = card.Gamerscore;
            details.Text = card.Details;
            motto.Text = card.Motto;
            if (gamer == null)
            {
                initials.Text = "?";
                played.EmptyText = "";
                played.Items = null;
                return;
            }
            initials.Text = Theme.Initials(gamer.Gamertag);
            Context.Images.GamerPicture(gamer, source =>
            {
                picture.Source = source;
                initials.Text = "";
            });
            played.EmptyText = Strings.Get("Me.NoPlayedTitles");
            played.Items = ProfileCard.Played(Context.Library).Cast<object>().ToList();
        }
    }
}

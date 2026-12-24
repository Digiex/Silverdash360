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
            // The layout is ProfileView.axaml.
            ProfileView view = new ProfileView();
            picture = view.picture;
            initials = view.initials;
            gamertag = view.gamertag;
            gamerscore = view.gamerscore;
            details = view.details;
            motto = view.motto;
            played = view.played;
            // The card names a button when nobody's signed in.
            LastInput.DeviceChanged += delegate { details.Text = ProfileCard.For(Context.Library.Gamer).Details; };
            played.TileTemplate = new RowTemplate(o => Row((TitleEntry)o));

            ForwardEdges(played, Edge.Left, Edge.Right);
            Grid = played;
            played.ItemInvoked += delegate(object sender, ItemEventArgs e) { Context.OpenTitle((TitleEntry)e.Item); };
            // The right mouse button on a title: its page, with what can be done with it, as Start shows.
            played.ItemMenu += delegate(object sender, ItemEventArgs e)
            {
                TitleEntry title = e.Item as TitleEntry;
                if (title != null)
                {
                    Context.ShowDetails(title);
                    e.Handled = true;
                }
            };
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

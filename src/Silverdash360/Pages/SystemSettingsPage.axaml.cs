// The system settings page on Avalonia, from SystemSettingsPage.xaml.cs. Its layout, from SystemSettingsPage.xaml, is
// SystemSettingsPage.axaml.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Adk360.Controls;
using Adk360.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using Silverdash360.Core;
using Silverdash360.Modules;
using Silverdash360.Native;
using Silverdash360.Services;

namespace Silverdash360.Pages
{
    /// <summary>
    /// The Xbox Dashboard's Console Settings, page by page as it has them
    /// (<see cref="ConsoleSettings"/>). Without a query, its categories;
    /// with ?group=, a category's items or a page an item opens; with
    /// ?setting=, a setting's choices; with ?trial=1, a display setting just
    /// tried, kept only if A is pressed in time. After a start again from a
    /// page of settings (<see cref="ResumeAt"/>), it goes on to that page a
    /// page at a time, so B comes back through them, then to a trial.
    /// </summary>
    public sealed partial class SystemSettingsPage : AppPage, ISettingHost
    {
        public const string Address = "/Pages/SystemSettingsPage.xaml";

        private sealed class Category
        {
            public string Name;
            public string Description;
        }

        private sealed class Answer
        {
            public string Title;
            public string Detail;
            public Action Do;
        }

        private List<ConsoleSetting> settings;
        private string group;
        private ConsoleSetting chosen;
        private ConsoleSettings.Trial trial;
        // The compat timer (Compat/Threading.cs), not Avalonia's: Avalonia's stops for good after a Tick that throws.
        private System.Windows.Threading.DispatcherTimer countdown;
        private int secondsLeft;
        private bool busy;

        public SystemSettingsPage(DashboardContext context)
        {
            Context = context;
            InitializeComponent();
            Rows.AddHandler(GamePad.ButtonDownEvent, (object sender, GamePadButtonEventArgs e) => { if (shown) OnResetButton(sender, e); },
                            Avalonia.Interactivity.RoutingStrategies.Bubble, true);
            Rows.AddHandler(GamePad.TriggerMovedEvent, (object sender, GamePadTriggerMovedEventArgs e) => { if (shown) OnResetTrigger(sender, e); },
                            Avalonia.Interactivity.RoutingStrategies.Bubble, true);
            Rows.TileTemplate = new RowTemplate(Describe) { IconSize = 0 };
            Rows.ItemInvoked += delegate(object sender, ItemEventArgs e) { Invoke(e.Item); };
        }

        private static DashboardContext Context;
        // Between OnNavigatedTo and OnNavigatedFrom: the reset sequence listens.
        private bool shown;

        protected override void OnNavigatedTo(NavigationArgs e)
        {
            NetworkSettings.Changed += OnNetworkChanged;
            shown = true;
            if (e.Query.ContainsKey("trial"))
            {
                ShowTrial();
            }
            else
            {
                string title;
                if (e.Query.TryGetValue("setting", out title))
                {
                    string page;
                    e.Query.TryGetValue("group", out page);
                    chosen = Find(Load(), page, title);
                }
                else
                {
                    e.Query.TryGetValue("group", out group);
                    if (e.Back)
                    {
                        NetworkSettings.CameBackTo(group);
                    }
                }
                Show();
                Resume();
            }
            FocusHelper.Focus(Rows);
        }

        // A setting with choices, by its page and title: a title alone can be two items', as the item that opens a page
        // and the setting on that page are both IP Settings. With no page given, the first of that title.
        private static ConsoleSetting Find(List<ConsoleSetting> all, string page, string title)
        {
            return all.FirstOrDefault(s => s.Title == title && s.Choices != null && (page == null || s.Group == page));
        }

        // The address of a setting's choices: its title, then its page.
        private static string SettingQuery(ConsoleSetting setting)
        {
            return "setting=" + Uri.EscapeDataString(setting.Title) +
                   (setting.Group != null ? "&group=" + Uri.EscapeDataString(setting.Group) : "");
        }

        // Each page's row last opened, by PageKey, so going back to it
        // selects the row that was left, as the Xbox Dashboard does.
        private static readonly Dictionary<string, int> opened = new Dictionary<string, int>();

        private string PageKey
        {
            get { return chosen != null ? "setting=" + chosen.Title : "group=" + (group ?? ""); }
        }

        private static string resumePage;
        private static bool resumeTrial;

        /// <summary>
        /// Has the page opened next go on to a page of settings ("" for the
        /// categories), and then to the display setting on trial if there is one.
        /// </summary>
        public static void ResumeAt(string page, bool trial)
        {
            resumePage = page ?? "";
            resumeTrial = trial;
        }

        // The next page on the way back to the one Silverdash360 was started
        // again from, or the trial once there; going back later goes nowhere.
        private void Resume()
        {
            string next;
            if (!TakeResumeStep(group, settings ?? Load(), out next))
            {
                return;
            }
            if (next != null)
            {
                object item = Rows.Items.FirstOrDefault(r =>
                    r is Category ? ((Category)r).Name == next : r is ConsoleSetting && ((ConsoleSetting)r).Opens == next);
                int row = item != null ? Rows.Items.IndexOf(item) : -1;
                if (row >= 0)
                {
                    opened[PageKey] = row;
                }
            }
            Dispatcher.UIThread.Post(() => { Open(next != null ? "group=" + Uri.EscapeDataString(next) : "trial=1"); });
        }

        /// <summary>
        /// The next step on the way back to the page <see cref="ResumeAt"/>
        /// names, for a page of settings showing <paramref name="group"/> (null
        /// for the categories), so a shell's own settings page can go back as
        /// this one does: true with <paramref name="next"/> the page to open
        /// next (its ?group=), or with null for the display setting on trial
        /// (?trial=1); false when there's nowhere to go on to. The way is
        /// forgotten once its last step is taken, or once a page off it asks.
        /// </summary>
        public static bool TakeResumeStep(string group, IList<ConsoleSetting> settings, out string next)
        {
            next = null;
            if (resumePage == null)
            {
                return false;
            }
            List<string> path = PathTo(resumePage, settings);
            int at = group == null ? 0 : path.IndexOf(group) + 1;
            next = at > 0 || group == null ? (at < path.Count ? path[at] : null) : null;
            if (next != null)
            {
                return true;
            }
            bool trialNext = resumeTrial && (group == null ? path.Count == 0 : at > 0);
            resumePage = null;
            resumeTrial = false;
            return trialNext;
        }

        // The pages from the categories down to a page: its category, then
        // each page an item on the one before opens.
        private static List<string> PathTo(string page, IList<ConsoleSetting> all)
        {
            List<string> path = new List<string>();
            while (!string.IsNullOrEmpty(page) && path.Count < 8)
            {
                path.Insert(0, page);
                if (ConsoleSettings.Categories.Any(c => c.Key == page))
                {
                    break;
                }
                string opens = page;
                ConsoleSetting opener = all.FirstOrDefault(s => s.Opens == opens);
                page = opener != null ? opener.Group : null;
            }
            return path;
        }

        protected override void OnNavigatedFrom()
        {
            NetworkSettings.Changed -= OnNetworkChanged;
            shown = false;
            if (countdown != null)
            {
                countdown.Stop();
            }
            // B leaves a trial as not kept.
            if (trial != null && !busy)
            {
                LeaveTrial();
            }
        }

        // The trial's page was left: the old setting back for good. No further timing is tried, as nobody would see
        // the question about it, and nothing goes back, as the frame is already leaving this page.
        private void LeaveTrial()
        {
            ConsoleSettings.Trial left = trial;
            trial = null;
            bool live = false;
            try
            {
                live = ConsoleSettings.PutTrialBack(left);
            }
            catch (Exception e)
            {
                Log.Write("Console setting {0} wasn't put back: {1}", left.Setting.Title, e);
            }
            if (!live)
            {
                StartAgain(Strings.Get("SystemSettings.Trial.GoingBack"), left.Setting.Group);
            }
        }

        private List<ConsoleSetting> Load()
        {
            try
            {
                settings = ConsoleSettings.All();
            }
            catch (Exception error)
            {
                Log.Write("Console settings can't be read: {0}", error);
                settings = new List<ConsoleSetting>();
                Context.ShowStatus(Strings.Format("SystemSettings.CantRead", error.Message));
            }
            return settings;
        }

        /// <summary>Shows the page as the settings are now, keeping the row selected.</summary>
        public void Refresh()
        {
            Load();
            if (chosen != null)
            {
                chosen = Find(settings, chosen.Group, chosen.Title) ?? chosen;
            }
            Show();
        }

        private void Show()
        {
            if (settings == null)
            {
                Load();
            }
            int selected = Rows.SelectedIndex;
            int left;
            if (selected < 0 && opened.TryGetValue(PageKey, out left))
            {
                selected = left;
            }
            List<object> rows = new List<object>();
            if (chosen != null)
            {
                TitleText.Text = chosen.Title;
                IntroText.Text = Strings.Format("SystemSettings.DescriptionAndEffect", chosen.Description, EffectText(chosen.Effect));
                if (chosen.Choices != null)
                {
                    rows.AddRange(chosen.Choices.Cast<object>());
                }
                if (selected < 0)
                {
                    SettingChoice current = Safe(() => chosen.Current());
                    selected = current != null ? chosen.Choices.IndexOf(current) : 0;
                }
            }
            else if (group != null)
            {
                TitleText.Text = PageTitle(group);
                KeyValuePair<string, string> category = ConsoleSettings.Categories.FirstOrDefault(c => c.Key == group);
                IntroText.Text = category.Value ?? "";
                if (group == ConsoleSettings.TvSizePage)
                {
                    IntroText.Text = Strings.Format("SystemSettings.YourTvIs", Safe(() => settings.First(s => s.Opens == group).ValueText()));
                }
                rows.AddRange(settings.Where(s => s.Group == group).Cast<object>());
            }
            else
            {
                TitleText.Text = Strings.Get("SystemSettings.Title");
                IntroText.Text = Strings.Get("SystemSettings.Intro");
                foreach (KeyValuePair<string, string> category in ConsoleSettings.Categories)
                {
                    if (settings.Any(s => s.Group == category.Key))
                    {
                        rows.Add(new Category { Name = category.Key, Description = category.Value });
                    }
                }
            }
            Rows.Items = rows;
            Rows.SelectedIndex = Math.Max(0, Math.Min(selected, rows.Count - 1));
        }

        // A page's shown title: Network Settings' pages are by an English id,
        // Console Settings' by their shown name.
        private static string PageTitle(string page)
        {
            return NetworkSettings.PageTitle(page) ?? page;
        }

        private static string EffectText(SettingEffect effect)
        {
            switch (effect)
            {
                case SettingEffect.RestartDashboard: return Strings.Get("SystemSettings.Effect.RestartDashboard");
                case SettingEffect.TestDisplay:
                    return Strings.Get(ConsoleSettings.DisplayChangesLive ? "SystemSettings.Effect.TestDisplayNow" : "SystemSettings.Effect.TestDisplay");
                case SettingEffect.ChangeDisplay:
                    return Strings.Get(ConsoleSettings.DisplayChangesLive ? "SystemSettings.Effect.AtOnce" : "SystemSettings.Effect.RestartDashboard");
                case SettingEffect.RestartConsole: return Strings.Get("SystemSettings.Effect.RestartConsole");
                case SettingEffect.NextStart: return Strings.Get("SystemSettings.Effect.NextStart");
                case SettingEffect.Draft: return "";
                default: return Strings.Get("SystemSettings.Effect.AtOnce");
            }
        }

        private static T Safe<T>(Func<T> read) where T : class
        {
            try
            {
                return read();
            }
            catch (Exception e)
            {
                Log.Write("A console setting can't be read: {0}", e.Message);
                return null;
            }
        }

        private RowData Describe(object item)
        {
            Category category = item as Category;
            if (category != null)
            {
                // What the Xbox Dashboard shows beside it: the values of its items.
                string values = category.Name == ConsoleSettings.SystemInfoPage
                    ? SystemInfo.Summary()
                    : string.Join(", ", settings.Where(s => s.Group == category.Name && s.Opens == null)
                                                .Take(2).Select(s => Safe(() => s.ValueText())).Where(v => !string.IsNullOrEmpty(v)).ToArray());
                return new RowData { Title = PageTitle(category.Name), Subtitle = category.Description, Detail = values };
            }
            ConsoleSetting setting = item as ConsoleSetting;
            if (setting != null)
            {
                string disabled = Safe(() => setting.Disabled != null ? setting.Disabled() : null);
                return new RowData
                {
                    Title = setting.Title,
                    Subtitle = disabled ?? setting.Description,
                    Detail = Safe(() => setting.ValueText()),
                    Dimmed = disabled != null,
                };
            }
            SettingChoice choice = item as SettingChoice;
            if (choice != null)
            {
                SettingChoice current = Safe(() => chosen.Current());
                return new RowData
                {
                    Title = choice.Name,
                    Detail = current == choice ? Strings.Get("SystemSettings.Current") : choice.Label ?? "",
                    Dimmed = choice.Unavailable,
                };
            }
            Answer answer = (Answer)item;
            return new RowData { Title = answer.Title, Detail = answer.Detail };
        }

        private void Invoke(object item)
        {
            if (busy)
            {
                return;
            }
            opened[PageKey] = Rows.SelectedIndex;
            Category category = item as Category;
            if (category != null)
            {
                // A category with one setting is its choices, as Auto-Play is.
                List<ConsoleSetting> items = settings.Where(s => s.Group == category.Name).ToList();
                Open(items.Count == 1 && items[0].Choices != null ? SettingQuery(items[0])
                                                                  : "group=" + Uri.EscapeDataString(category.Name));
                return;
            }
            ConsoleSetting setting = item as ConsoleSetting;
            if (setting != null)
            {
                string disabled = Safe(() => setting.Disabled != null ? setting.Disabled() : null);
                if (disabled != null)
                {
                    Context.ShowStatus(disabled);
                }
                else if (setting.Run != null)
                {
                    setting.Run(this);
                }
                else if (setting.Opens != null)
                {
                    if (setting.OnOpen != null)
                    {
                        try
                        {
                            setting.OnOpen();
                        }
                        catch (Exception e)
                        {
                            // Said, and the page opens all the same, as it shows what it can: one that saves what
                            // its opening reads refuses to by itself.
                            Log.Write("{0}: what its page opens with can't be read: {1}", setting.Title, e);
                            Context.ShowStatus(Strings.Format("SystemSettings.CantRead", e.Message));
                        }
                    }
                    Open("group=" + Uri.EscapeDataString(setting.Opens));
                }
                else if (setting.Choices != null)
                {
                    Open(SettingQuery(setting));
                }
                return;
            }
            SettingChoice choice = item as SettingChoice;
            if (choice != null)
            {
                Choose(choice);
                return;
            }
            Answer answer = item as Answer;
            if (answer != null)
            {
                answer.Do();
            }
        }

        private static void Open(string query)
        {
            // A page opened afresh starts at its top, or its setting's value.
            string page = query.Split('&')[0];
            int equals = page.IndexOf('=');
            if (equals > 0)
            {
                opened.Remove(page.Substring(0, equals + 1) + Uri.UnescapeDataString(page.Substring(equals + 1)));
            }
            Context.Navigate(new Uri("/Pages/SystemSettingsPage.xaml?" + query, UriKind.Relative));
        }

        // Takes the choice and does what it needs to take it into use, once
        // its question, if it has one, is answered yes.
        private void Choose(SettingChoice choice)
        {
            if (choice.Unavailable)
            {
                Context.ShowStatus(Strings.Format("SystemSettings.DisplayDoesntTake", choice.Name));
                return;
            }
            if (choice.Run != null)
            {
                choice.Run(this);
                return;
            }
            SettingChoice current = Safe(() => chosen.Current());
            if (current != null && current.Value == choice.Value)
            {
                Back();
                return;
            }
            if (chosen.Confirm != null)
            {
                // The Xbox Dashboard's message box: Yes and No, No first in
                // focus, and nothing written on No.
                TitleText.Text = chosen.Title;
                IntroText.Text = chosen.Confirm;
                Rows.Items = new List<object>
                {
                    new Answer { Title = Strings.Get("SystemSettings.Yes"), Do = () => Take(choice) },
                    new Answer { Title = Strings.Get("SystemSettings.No"), Do = Back },
                };
                Rows.SelectedIndex = 1;
                return;
            }
            Take(choice);
        }

        private void Take(SettingChoice choice)
        {
            bool live = false;
            try
            {
                if (chosen.Effect == SettingEffect.TestDisplay)
                {
                    live = ConsoleSettings.StartTrial(chosen, choice);
                }
                else
                {
                    chosen.Write(choice.Value);
                    if (chosen.Effect != SettingEffect.Draft)
                    {
                        Log.Write("Console setting {0}: {1} ({2:X8})", chosen.Title, choice.Name, choice.Value);
                    }
                }
            }
            catch (Exception e)
            {
                Log.Write("Console setting {0} wasn't changed: {1}", chosen.Title, e);
                Context.ShowStatus(Strings.Format("SystemSettings.NotChanged", chosen.Title, e.Message));
                return;
            }
            switch (chosen.Effect)
            {
                case SettingEffect.TestDisplay:
                    // Shown already: asked here whether to keep it, as after a start in it.
                    if (live)
                    {
                        ShowTrial();
                        break;
                    }
                    StartAgain(Strings.Get("SystemSettings.StartingAgain"), chosen.Group);
                    break;
                case SettingEffect.RestartDashboard:
                    StartAgain(Strings.Get("SystemSettings.StartingAgain"), chosen.Group);
                    break;
                case SettingEffect.ChangeDisplay:
                    if (ConsoleSettings.ChangeDisplay())
                    {
                        Context.ShowStatus(Strings.Format("SystemSettings.Changed", chosen.Title, choice.Name));
                        Back();
                        break;
                    }
                    StartAgain(Strings.Get("SystemSettings.StartingAgain"), chosen.Group);
                    break;
                case SettingEffect.RestartConsole:
                    Restart(Strings.Get("SystemSettings.RestartingConsole"), XConfig.Restart, Strings.Get("SystemSettings.Effect.RestartConsole"));
                    break;
                case SettingEffect.NextStart:
                    Context.ShowStatus(Strings.Format("SystemSettings.ChangedNextStart", chosen.Title, choice.Name));
                    Back();
                    break;
                case SettingEffect.Draft:
                    Back();
                    break;
                default:
                    Context.ShowStatus(Strings.Format("SystemSettings.Changed", chosen.Title, choice.Name));
                    Back();
                    break;
            }
        }

        // Says so, lets the screen show it, then restarts in the background.
        // Starts Silverdash360 again, to come back to this page of settings.
        private void StartAgain(string text, string page)
        {
            try
            {
                ConsoleSettings.SaveReturn(page);
            }
            catch (Exception e)
            {
                Log.Write("The page to come back to wasn't saved: {0}", e.Message);
            }
            Restart(text, SystemService.RestartDashboard, Strings.Get("SystemSettings.Effect.RestartDashboard"));
        }

        // notDone is what's shown when the restart didn't happen: what the setting still needs.
        private void Restart(string text, Action restart, string notDone)
        {
            busy = true;
            IntroText.Text = text;
            Context.ShowStatus(text);
            new Thread(delegate()
            {
                Thread.Sleep(500);
                try
                {
                    restart();
                }
                catch (Exception e)
                {
                    // Nothing catches above a thread: left alone, it would end Silverdash360.
                    Log.Write("The restart failed: {0}", e);
                }
                // It returns only when it couldn't restart: the page takes buttons again.
                Core.Background.OnUi(delegate
                {
                    busy = false;
                    IntroText.Text = notDone;
                    Context.ShowStatus(notDone);
                });
            }) { IsBackground = true, Name = "Restart" }.Start();
        }

        public void Ask(string title, string description, string text, Action<string> done)
        {
            // As typed, an empty answer too: a setting's own action says what spaces and nothing typed mean to it.
            BasicSettings.AskAsTyped(Context, title, description, text, done);
        }

        public void Status(string text)
        {
            Context.ShowStatus(text);
        }

        public void Confirm(string title, string text, Action yes)
        {
            TitleText.Text = title;
            IntroText.Text = text;
            Rows.Items = new List<object>
            {
                new Answer { Title = Strings.Get("SystemSettings.Yes"), Do = yes },
                new Answer { Title = Strings.Get("SystemSettings.No"), Do = Show },
            };
            Rows.SelectedIndex = 1;
        }

        // System Info's hidden Reset System Settings: its button sequence,
        // then the Xbox Dashboard's question (dash 17559, 0x92280E68).
        private List<string> resetSequence;
        private int resetAt;
        private bool resetWrong;
        private readonly bool[] triggerPulled = new bool[2];

        private void OnResetButton(object sender, GamePadButtonEventArgs e)
        {
            // A held D-pad direction repeats; the code takes each press once.
            if (e.IsRepeat)
            {
                return;
            }
            string name;
            switch (e.Button)
            {
                case GamePadButton.A: name = "A"; break;
                case GamePadButton.X: name = "X"; break;
                case GamePadButton.Y: name = "Y"; break;
                case GamePadButton.LeftShoulder: name = "LB"; break;
                case GamePadButton.RightShoulder: name = "RB"; break;
                case GamePadButton.DPadUp: name = "Up"; break;
                case GamePadButton.DPadDown: name = "Down"; break;
                case GamePadButton.DPadLeft: name = "Left"; break;
                case GamePadButton.DPadRight: name = "Right"; break;
                default: return;
            }
            ResetPress(name);
        }

        private void OnResetTrigger(object sender, GamePadTriggerMovedEventArgs e)
        {
            int side = e.Side == GamePadSide.Left ? 0 : 1;
            if (e.Position >= 0.5 && !triggerPulled[side])
            {
                triggerPulled[side] = true;
                ResetPress(side == 0 ? SystemInfo.LeftTrigger : SystemInfo.RightTrigger);
            }
            else if (e.Position < 0.3)
            {
                triggerPulled[side] = false;
            }
        }

        private void ResetPress(string button)
        {
            if (group != ConsoleSettings.SystemInfoPage || chosen != null || Rows.SelectedItem is Answer)
            {
                return;
            }
            if (resetSequence == null)
            {
                resetSequence = Safe(() => SystemInfo.ResetSequence()) ?? new List<string>();
            }
            if (resetSequence.Count == 0)
            {
                return;
            }
            if (button != resetSequence[resetAt])
            {
                if (resetAt < 6)
                {
                    // A wrong one among the first six starts it over.
                    resetAt = button == resetSequence[0] ? 1 : 0;
                    resetWrong = false;
                    return;
                }
                resetWrong = true;
            }
            resetAt++;
            if (resetAt < resetSequence.Count)
            {
                return;
            }
            bool wrong = resetWrong;
            resetAt = 0;
            resetWrong = false;
            if (wrong)
            {
                Back();
                return;
            }
            Confirm(SystemInfo.ResetTitle, SystemInfo.ResetQuestion, delegate
            {
                busy = true;
                IntroText.Text = Strings.Get("SystemSettings.Resetting");
                try
                {
                    SystemInfo.ResetSystemSettings();
                }
                catch (Exception error)
                {
                    busy = false;
                    Log.Write("System settings weren't reset: {0}", error);
                    Context.ShowStatus(Strings.Format("SystemSettings.NotReset", error.Message));
                }
            });
        }

        private void OnNetworkChanged()
        {
            // Not while a question is up: it would go.
            if (!(Rows.SelectedItem is Answer))
            {
                Refresh();
            }
        }

        public void Back()
        {
            Frame?.GoBack();
        }

        // A display setting just tried: kept with A on Keep, put back after
        // TrialSeconds or with Go back, as the Xbox Dashboard does, since a
        // display that can't show it shows nothing to press A on.
        private void ShowTrial()
        {
            trial = ConsoleSettings.PendingTrial();
            if (trial == null)
            {
                Back();
                return;
            }
            SettingChoice now = trial.Setting.Choices.FirstOrDefault(c => c.Value == trial.New);
            SettingChoice before = trial.Setting.Choices.FirstOrDefault(c => c.Value == trial.Old);
            TitleText.Text = Strings.Get("SystemSettings.Trial.Title");
            Legend.Text = Strings.Get("SystemSettings.Trial.Legend");
            Rows.Items = new List<object>
            {
                new Answer { Title = Strings.Get("SystemSettings.Trial.Keep"), Detail = now != null ? now.Name : "", Do = () => EndTrial(true) },
                new Answer { Title = Strings.Get("SystemSettings.Trial.GoBack"), Detail = before != null ? before.Name : "", Do = () => EndTrial(false) },
            };
            Rows.SelectedIndex = 0;
            secondsLeft = ConsoleSettings.TrialSeconds;
            ShowCountdown();
            countdown = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            countdown.Tick += delegate
            {
                secondsLeft--;
                ShowCountdown();
                if (secondsLeft <= 0)
                {
                    EndTrial(false);
                }
            };
            countdown.Start();
        }

        private void ShowCountdown()
        {
            IntroText.Text = Strings.Format("SystemSettings.Trial.Question", Math.Max(0, secondsLeft));
        }

        private void EndTrial(bool keep)
        {
            if (busy || trial == null)
            {
                return;
            }
            countdown.Stop();
            if (keep)
            {
                try
                {
                    ConsoleSettings.KeepTrial(trial);
                }
                catch (Exception e)
                {
                    Log.Write("Console setting {0}: the timing wasn't kept: {1}", trial.Setting.Title, e);
                }
                Context.ShowStatus(Strings.Format("SystemSettings.Trial.Kept", trial.Setting.Title));
                trial = null;
                Back();
                return;
            }
            bool retrying = false, live = false;
            try
            {
                retrying = ConsoleSettings.RevertTrial(trial, out live);
            }
            catch (Exception e)
            {
                Log.Write("Console setting {0} wasn't put back: {1}", trial.Setting.Title, e);
            }
            if (live)
            {
                // The next timing on trial, asked about again; or the old setting shown, and back to the page.
                if (retrying)
                {
                    ShowTrial();
                    return;
                }
                trial = null;
                Back();
                return;
            }
            // Ended here either way: leaving the page afterwards, where the start again didn't happen, doesn't end it
            // a second time.
            string page = trial.Setting.Group;
            trial = null;
            StartAgain(retrying ? Strings.Get("SystemSettings.Trial.Retrying")
                                : Strings.Get("SystemSettings.Trial.GoingBack"), page);

        }

        /// <summary>For the XAML previewer only: the layout, with no dashboard behind it. Code that calls it doesn't build.</summary>
        [System.Obsolete("For the XAML previewer only: give the page its DashboardContext.", true)]
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public SystemSettingsPage()
        {
            InitializeComponent();
            TitleText.Text = Strings.Get("SystemSettings.Title");
            IntroText.Text = Strings.Get("SystemSettings.Intro");
            Rows.TileTemplate = new RowTemplate(o => (RowData)o) { IconSize = 0 };
            Rows.Items = ConsoleSettings.Categories.Select(c => (object)new RowData { Title = PageTitle(c.Key), Subtitle = c.Value }).ToList();
        }
    }
}

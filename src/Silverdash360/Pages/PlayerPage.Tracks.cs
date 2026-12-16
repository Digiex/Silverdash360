// The player's audio tracks and subtitles: two buttons after the others, each there when the entry has a choice, and
// the list each opens over the picture. What's picked is kept in the settings by its language, and the next entries
// start with it; until then the sound is the console's language's when there is one, and no subtitles show but the
// forced ones. A subtitle file beside a video, with its name, is one of the choices.
using System;
using System.Collections.Generic;
using System.Linq;
using Adk360.Controls;
using Adk360.Input;
using Adk360.Platform;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Silverdash360.Core;
using Silverdash360.Services;
using Silverdash360.Services.Media;

namespace Silverdash360.Pages
{
    public sealed partial class PlayerPage
    {
        // Icons on a 24 by 24 grid.
        public const string AudioIcon = "M3,9 H7 L12,4 V20 L7,15 H3 Z M15,8 L16.5,6.5 C19.5,9.5 19.5,14.5 16.5,17.5 L15,16 C17,14 17,10 15,8 Z";
        public const string SubtitleIcon = "F0 M2,5 H22 V19 H2 Z M5,11 V13 H9 V11 Z M11,11 V13 H19 V11 Z M5,15 V17 H14 V15 Z M16,15 V17 H19 V15 Z";

        /// <summary>The settings: a language's code, "off" for the subtitles, or empty for not picked.</summary>
        public const string AudioSetting = "player.audio";
        public const string SubtitleSetting = "player.subtitles";
        private const string Off = "off";

        // How far up the subtitles go while the controls show, and when they don't.
        private const double SubtitlesOverControls = 220;
        private const double SubtitlesAlone = 48;
        // The list shows this many at a time, around the one focused.
        private const int TracksShown = 9;

        private sealed class Choice
        {
            public string Name;
            public bool Picked;
            public Action Pick;
        }

        private List<Choice> choices;
        private int choice;

        // The codes a file gives its tracks' languages (ISO 639-2, both forms), and Silverdash's.
        private static readonly Dictionary<string, string> LanguageCodes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "eng", "en" }, { "ger", "de" }, { "deu", "de" }, { "fre", "fr" }, { "fra", "fr" }, { "spa", "es" },
            { "ita", "it" }, { "jpn", "ja" }, { "kor", "ko" }, { "por", "pt" }, { "pol", "pl" }, { "rus", "ru" },
            { "swe", "sv" }, { "tur", "tr" }, { "nor", "nb" }, { "nob", "nb" }, { "no", "nb" }, { "dut", "nl" },
            { "nld", "nl" }, { "fin", "fi" }, { "dan", "da" }, { "gre", "el" }, { "ell", "el" }, { "hun", "hu" },
            { "cze", "cs" }, { "ces", "cs" }, { "slo", "sk" }, { "slk", "sk" }, { "chi", "zh" }, { "zho", "zh" },
            { "est", "et" }, { "lav", "lv" }, { "lit", "lt" }, { "ukr", "uk" }, { "rum", "ro" }, { "ron", "ro" },
        };

        /// <summary>A track's language as Silverdash names it ("en" for "eng" and "en-US"); empty when it has none.</summary>
        public static string LanguageOf(string code)
        {
            if (string.IsNullOrEmpty(code) || code == "und")
            {
                return "";
            }
            string known;
            string first = code.Split('-', '_')[0];
            return LanguageCodes.TryGetValue(first, out known) ? known : first.ToLowerInvariant();
        }

        // The codes to look for a language by: Silverdash's and the files'.
        private static IEnumerable<string> CodesOf(string language)
        {
            string code = LanguageOf(language);
            return code.Length == 0 ? new string[0]
                : new[] { code }.Concat(LanguageCodes.Where(l => l.Value == code).Select(l => l.Key));
        }

        private static MediaOptions OptionsFor(MediaEntry entry)
        {
            return new MediaOptions
            {
                UserAgent = "Silverdash360/" + BuildInfo.Version,
                PreferredLanguages = CodesOf(Settings.Get(AudioSetting, "")).Concat(CodesOf(Languages.ConsoleLanguage)).Distinct().ToList(),
                SubtitleFiles = entry.SubtitleFiles,
            };
        }

        // Once an entry is open: its subtitles as they were last picked, and the buttons it has use for.
        private void ShowTracks()
        {
            string wanted = Settings.Get(SubtitleSetting, "");
            if (wanted == Off)
            {
                player.SubtitleTrack = -1;
            }
            else if (wanted.Length > 0)
            {
                MediaTrack track = player.SubtitleTracks.Where(t => LanguageOf(t.Language) == wanted)
                                                        .OrderBy(t => t.IsForced ? 1 : 0).FirstOrDefault();
                if (track != null)
                {
                    player.SubtitleTrack = track.Index;
                }
            }
            audioButton.IsVisible = player.AudioTracks.Count > 1;
            subtitleButton.IsVisible = player.Width > 0 && player.SubtitleTracks.Count > 0;
        }

        private void HideTracks()
        {
            CloseChoices();
            audioButton.IsVisible = false;
            subtitleButton.IsVisible = false;
            if (focusedButton >= AudioButton)
            {
                focusedButton = PlayButton;
            }
        }

        private static string NameOf(MediaTrack track, int place)
        {
            string language = LanguageOf(track.Language);
            string name = language.Length == 0 ? "" : Languages.NameOf(language);
            if (name == language)
            {
                // A language with no translation here goes by its code.
                name = name.ToUpperInvariant();
            }
            List<string> parts = new[] { name, track.Title, track.IsForced ? Strings.Get("Player.Forced") : null }
                .Where(s => !string.IsNullOrEmpty(s)).ToList();
            return parts.Count > 0 ? string.Join("  ·  ", parts) : Strings.Format("Player.Track", place);
        }

        private void OpenAudio()
        {
            if (player == null)
            {
                return;
            }
            MediaPlayer mine = player;
            OpenChoices(Strings.Get("Player.Audio"), mine.AudioTracks.Select((track, i) => new Choice
            {
                Name = NameOf(track, i + 1),
                Picked = track.Index == mine.AudioTrack,
                Pick = () =>
                {
                    mine.AudioTrack = track.Index;
                    Settings.Set(AudioSetting, LanguageOf(track.Language));
                },
            }).ToList());
        }

        private void OpenSubtitles()
        {
            if (player == null)
            {
                return;
            }
            MediaPlayer mine = player;
            List<Choice> list = new List<Choice>
            {
                new Choice
                {
                    Name = Strings.Get("Player.SubtitlesOff"),
                    Picked = mine.SubtitleTrack < 0,
                    Pick = () =>
                    {
                        mine.SubtitleTrack = -1;
                        Settings.Set(SubtitleSetting, Off);
                    },
                },
            };
            list.AddRange(mine.SubtitleTracks.Select((track, i) => new Choice
            {
                Name = NameOf(track, i + 1),
                Picked = track.Index == mine.SubtitleTrack,
                Pick = () =>
                {
                    mine.SubtitleTrack = track.Index;
                    Settings.Set(SubtitleSetting, LanguageOf(track.Language));
                },
            }));
            OpenChoices(Strings.Get("Player.Subtitles"), list);
        }

        private void OpenChoices(string title, List<Choice> list)
        {
            choices = list;
            choice = Math.Max(0, list.FindIndex(c => c.Picked));
            choicesTitle.Text = title;
            choicesPanel.IsVisible = true;
            ShowChoices();
        }

        private void CloseChoices()
        {
            choices = null;
            choicesPanel.IsVisible = false;
        }

        private void ShowChoices()
        {
            choiceRows.Children.Clear();
            int first = Math.Max(0, Math.Min(choice - TracksShown / 2, choices.Count - TracksShown));
            foreach (int i in Enumerable.Range(first, Math.Min(TracksShown, choices.Count)))
            {
                bool focused = i == choice;
                choiceRows.Children.Add(new Border
                {
                    Background = focused ? Brushes.White : Brushes.Transparent,
                    CornerRadius = new CornerRadius(4),
                    Padding = new Thickness(14, 7),
                    Child = new TextLabel
                    {
                        Text = (choices[i].Picked ? "✓  " : "") + choices[i].Name,
                        FontSize = 20,
                        Foreground = focused ? Brushes.Black : Brushes.White,
                        TextTrimming = TextTrimming.CharacterEllipsis,
                    },
                });
            }
        }

        // What a button does while the list is open: nothing else on the page gets it.
        private void PressInChoices(GamePadButton button)
        {
            switch (button)
            {
                case GamePadButton.DPadUp:
                case GamePadButton.DPadDown:
                    choice = (choice + (button == GamePadButton.DPadUp ? -1 : 1) + choices.Count) % choices.Count;
                    ShowChoices();
                    break;
                case GamePadButton.A:
                    Choice picked = choices[choice];
                    CloseChoices();
                    picked.Pick();
                    break;
                case GamePadButton.B:
                    CloseChoices();
                    break;
            }
        }
    }
}

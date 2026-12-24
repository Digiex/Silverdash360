using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

namespace Silverdash360.Services.Sources
{
    /// <summary>
    /// A game or app a source found installed: what it's called, how the source's launcher wants it started, and the
    /// pictures the launcher keeps of it on this PC.
    /// </summary>
    public sealed class PcGame
    {
        /// <summary>The source's id, such as "epic".</summary>
        public string Source;

        /// <summary>What the source knows it by: the same after every scan, so what the user set for it stays.</summary>
        public string Id;

        public string Name;

        /// <summary>The folder it's installed in, or null. Two sources' games in one folder are one game.</summary>
        public string Folder;

        /// <summary>What Windows starts for it: a program's path, or an address such as steam://rungameid/10.</summary>
        public string Target;

        /// <summary>What the program is started with, or null.</summary>
        public string Arguments;

        /// <summary>The folder a program starts in, or null for the shell's choice.</summary>
        public string WorkingFolder;

        /// <summary>
        /// What's started in place of <see cref="Target"/> when the user gave it parameters, which then follow
        /// <see cref="ParametersArguments"/>; null where the launcher has no way to pass any.
        /// </summary>
        public string ParametersTarget;
        public string ParametersArguments;

        /// <summary>On the Apps shelf rather than Games.</summary>
        public bool IsApp;

        public long Size;
        public DateTime Updated;
        /// <summary>UTC; null when the source doesn't say.</summary>
        public DateTime? LastPlayed;

        /// <summary>Picture files of the launcher's own: the box front, the backdrop and the icon; null for none.</summary>
        public string Cover;
        public string Background;
        public string Icon;

        /// <summary>
        /// Where the launcher's servers have its box front and backdrop, when the source knows (PcOnlineArt asks
        /// the stores that are asked by the game's id); null for none.
        /// </summary>
        public string CoverUrl;

        public string BackgroundUrl;

        /// <summary>A packaged app's family name, which Microsoft's catalogue knows it by; the Xbox app's too, whose <see cref="Id"/> is a launcher's.</summary>
        public string CatalogId;

        /// <summary>
        /// Whether a packaged app came from the Microsoft Store, whose catalogue is then asked for its pictures
        /// (PcOnlineArt). One installed from elsewhere isn't asked about: its name is nobody else's to know.
        /// </summary>
        public bool InCatalog;

        /// <summary>The name is the game's folder's, as its launcher's records gave none: shown, but not searched for anywhere.</summary>
        public bool NameIsFolder;

        /// <summary>A program whose icon Windows shows, when there's no <see cref="Icon"/>.</summary>
        public string IconProgram;

        /// <summary>The title ID the library knows it by, given when it's listed.</summary>
        public uint TitleId;

        /// <summary>Whether the user's parameters can be passed to it.</summary>
        public bool TakesParameters
        {
            get { return ParametersTarget != null; }
        }

        /// <summary>Whether what's started is a file, which has to be there, rather than an address.</summary>
        public static bool IsFile(string target)
        {
            return target != null && target.Length > 2 && target[1] == ':' && (target[2] == '\\' || target[2] == '/');
        }

        /// <summary>A program started directly: its parameters follow its own arguments.</summary>
        public PcGame Program(string program, string arguments, string workingFolder)
        {
            Target = ParametersTarget = program;
            Arguments = ParametersArguments = string.IsNullOrWhiteSpace(arguments) ? null : arguments.Trim();
            WorkingFolder = workingFolder;
            IconProgram = IconProgram ?? program;
            return this;
        }

        /// <summary>How Windows' shell starts it, with the user's parameters (null or empty for none).</summary>
        public ProcessStartInfo StartInfo(string parameters)
        {
            bool with = !string.IsNullOrWhiteSpace(parameters) && TakesParameters;
            string target = with ? ParametersTarget : Target;
            string arguments = with ? ((ParametersArguments ?? "") + " " + parameters.Trim()).Trim() : Arguments;
            ProcessStartInfo start = new ProcessStartInfo(target) { UseShellExecute = true };
            if (!string.IsNullOrEmpty(arguments))
            {
                start.Arguments = arguments;
            }
            if (IsFile(target) && !string.IsNullOrEmpty(WorkingFolder))
            {
                start.WorkingDirectory = WorkingFolder;
            }
            return start;
        }

        /// <summary>A folder's path made alike for comparing: whole, lower case, with no slash at its end.</summary>
        public static string FolderKey(string folder)
        {
            if (string.IsNullOrWhiteSpace(folder))
            {
                return null;
            }
            try
            {
                return Path.GetFullPath(folder.Replace('/', '\\')).TrimEnd('\\').ToLowerInvariant();
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>A name made alike for comparing: its letters and digits, lower case, so "Game: The™ Sequel" is "gamethesequel".</summary>
        public static string NameKey(string name)
        {
            System.Text.StringBuilder key = new System.Text.StringBuilder();
            foreach (char c in (name ?? "").Normalize(System.Text.NormalizationForm.FormKD))
            {
                if (char.IsLetterOrDigit(c))
                {
                    key.Append(char.ToLowerInvariant(c));
                }
            }
            return key.ToString();
        }

        public override string ToString()
        {
            return Source + ":" + Id;
        }
    }

    /// <summary>
    /// Somewhere games or apps come from on a PC: a store's launcher, read from the records it keeps on this PC of
    /// what it installed (its files and the registry). Nobody is signed in, and nothing of the launcher's is written.
    /// Finding the games asks nothing of any server; a cover the launcher doesn't keep on this PC is asked of the
    /// store's servers afterwards, unless that's switched off (PcOnlineArt, which says what is sent).
    /// </summary>
    public interface IGameSource
    {
        /// <summary>For settings and title IDs, such as "epic"; never changes.</summary>
        string Id { get; }

        /// <summary>As the store calls itself.</summary>
        string Name { get; }

        /// <summary>The letter its titles' IDs start with (PcTitles).</summary>
        char Prefix { get; }

        /// <summary>Whether the launcher, or anything it installed, is on this PC.</summary>
        bool IsInstalled(PcEnvironment pc);

        /// <summary>What it has installed; empty when it isn't there. Reads files: call it from a background thread.</summary>
        List<PcGame> Games(PcEnvironment pc);

        /// <summary>The launcher itself, as apps to list (Steam has two: itself and Big Picture); empty when it isn't there.</summary>
        List<PcGame> Launchers(PcEnvironment pc);

        /// <summary>Changes when something is installed or removed: quick, as it's asked each time the window is back in front.</summary>
        string Stamp(PcEnvironment pc);
    }
}

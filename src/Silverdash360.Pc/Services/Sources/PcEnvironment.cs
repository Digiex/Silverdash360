using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32;

namespace Silverdash360.Services.Sources
{
    /// <summary>
    /// What the game sources read of the PC: the registry, Windows' folders and
    /// packaged apps' names. Only read: nothing here writes. The tests give the
    /// sources a made-up one (<see cref="FixtureEnvironment"/>).
    /// </summary>
    public class PcEnvironment
    {
        /// <summary>The PC itself, or the made-up one --sources names.</summary>
        public static PcEnvironment Current = new PcEnvironment();

        /// <summary>A registry value as text, by its key such as HKLM\SOFTWARE\Valve\Steam; "" names a key's own value. Null when it isn't there.</summary>
        public virtual string RegistryValue(string key, string name)
        {
            try
            {
                using (RegistryKey opened = Open(key))
                {
                    object value = opened != null ? opened.GetValue(name) : null;
                    return value != null ? Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture) : null;
                }
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>The names of a key's own keys; none when it isn't there.</summary>
        public virtual List<string> RegistryKeys(string key)
        {
            try
            {
                using (RegistryKey opened = Open(key))
                {
                    return opened != null ? opened.GetSubKeyNames().ToList() : new List<string>();
                }
            }
            catch (Exception)
            {
                return new List<string>();
            }
        }

        /// <summary>The names of a key's values; none when it isn't there.</summary>
        public virtual List<string> RegistryValueNames(string key)
        {
            try
            {
                using (RegistryKey opened = Open(key))
                {
                    return opened != null ? opened.GetValueNames().ToList() : new List<string>();
                }
            }
            catch (Exception)
            {
                return new List<string>();
            }
        }

        /// <summary>A key's values as text, by name, read in one go; empty when it isn't there.</summary>
        public virtual Dictionary<string, string> RegistryValues(string key)
        {
            Dictionary<string, string> values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                using (RegistryKey opened = Open(key))
                {
                    foreach (string name in opened != null ? opened.GetValueNames() : new string[0])
                    {
                        values[name] = Convert.ToString(opened.GetValue(name), System.Globalization.CultureInfo.InvariantCulture);
                    }
                }
            }
            catch (Exception)
            {
            }
            return values;
        }

        private static RegistryKey Open(string key)
        {
            int slash = key.IndexOf('\\');
            string hive = slash > 0 ? key.Substring(0, slash) : key;
            RegistryHive which = hive == "HKCU" ? RegistryHive.CurrentUser : hive == "HKCR" ? RegistryHive.ClassesRoot : RegistryHive.LocalMachine;
            using (RegistryKey root = RegistryKey.OpenBaseKey(which, RegistryView.Registry64))
            {
                return root.OpenSubKey(slash > 0 ? key.Substring(slash + 1) : "", false);
            }
        }

        public const string ProgramData = "ProgramData";
        public const string LocalAppData = "LocalAppData";
        public const string AppData = "AppData";

        /// <summary>One of Windows' folders, by the names above.</summary>
        public virtual string Folder(string name)
        {
            return Environment.GetFolderPath(name == ProgramData ? Environment.SpecialFolder.CommonApplicationData
                : name == LocalAppData ? Environment.SpecialFolder.LocalApplicationData
                : Environment.SpecialFolder.ApplicationData);
        }

        /// <summary>
        /// A packaged app's text by its resource, such as
        /// @{Package_1.0_x64__id?ms-resource://Package/Resources/AppName}, in Windows' language; null when Windows
        /// has none.
        /// </summary>
        public virtual string Resource(string indirect)
        {
            try
            {
                StringBuilder text = new StringBuilder(512);
                return SHLoadIndirectString(indirect, text, text.Capacity, IntPtr.Zero) == 0 && text.Length > 0 ? text.ToString() : null;
            }
            catch (Exception)
            {
                return null;
            }
        }

        [DllImport("shlwapi.dll", CharSet = CharSet.Unicode)]
        private static extern int SHLoadIndirectString(string source, StringBuilder text, int size, IntPtr reserved);

        /// <summary>The keys Windows lists installed programs under, for all users and for this one.</summary>
        /// <summary>Where a store's catalogue or pictures are asked for (PcOnlineArt), by a name: the usual address on a PC.</summary>
        // The stores' own servers, by the ends of their names: the catalogues asked about a game, and where the
        // pictures they and Epic's launcher name are. xboxlive.com is where Microsoft's catalogue has older games'
        // pictures, and unrealengine.com where Epic's has some of its own.
        private static readonly string[] ArtServers =
        {
            "microsoft.com", "s-microsoft.com", "xboxlive.com", "gog.com", "gog-statics.com", "steampowered.com", "steamstatic.com",
            "epicgames.com", "unrealengine.com",
        };

        /// <summary>
        /// Whether a cover may be asked for at an address: only by https, and only of the stores' own servers,
        /// whatever a launcher's records or a server's answer name.
        /// </summary>
        public virtual bool MayFetch(Uri address)
        {
            return address.Scheme == Uri.UriSchemeHttps &&
                   ArtServers.Any(s => string.Equals(address.Host, s, StringComparison.OrdinalIgnoreCase) || address.Host.EndsWith("." + s, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>Called as a scan of the sources starts: nothing on a PC; the tests' fixture can make a scan take its time.</summary>
        public virtual void Pace()
        {
        }

        public virtual string Endpoint(string name, string usual)
        {
            return usual;
        }

        public static readonly string[] UninstallKeys =
        {
            @"HKLM\SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall",
            @"HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall",
            @"HKCU\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall",
        };

        /// <summary>
        /// The program Windows starts for an address such as steam://, from the protocol's own registration; null when
        /// nothing has it, or the program isn't there.
        /// </summary>
        public string ProtocolProgram(string scheme)
        {
            foreach (string classes in new[] { @"HKCU\Software\Classes\", @"HKLM\SOFTWARE\Classes\" })
            {
                string program = ProgramOf(RegistryValue(classes + scheme + @"\shell\open\command", ""));
                if (program != null && File.Exists(program))
                {
                    return program;
                }
            }
            return null;
        }

        /// <summary>The program of a command line: what's in its first quotes, or up to its first .exe.</summary>
        public static string ProgramOf(string command)
        {
            if (string.IsNullOrWhiteSpace(command))
            {
                return null;
            }
            command = command.Trim();
            if (command[0] == '"')
            {
                int end = command.IndexOf('"', 1);
                return end > 1 ? command.Substring(1, end - 1) : null;
            }
            int exe = command.IndexOf(".exe", StringComparison.OrdinalIgnoreCase);
            return exe > 0 ? command.Substring(0, exe + 4) : null;
        }
    }

    /// <summary>
    /// A made-up PC in a folder, for the tests and for --sources: registry.txt has a registry value a line (the key,
    /// a tab, the name, a tab, the value), and the folders ProgramData, LocalAppData and AppData stand for Windows'.
    /// A packaged app's text is its resource's last part.
    /// </summary>
    public sealed class FixtureEnvironment : PcEnvironment
    {
        private readonly string root;
        private readonly List<string[]> values = new List<string[]>();

        public FixtureEnvironment(string root)
        {
            this.root = Path.GetFullPath(root);
            string file = Path.Combine(this.root, "registry.txt");
            foreach (string line in File.Exists(file) ? File.ReadAllLines(file) : new string[0])
            {
                string[] parts = line.Split('\t');
                if (parts.Length == 3)
                {
                    values.Add(parts);
                }
            }
        }

        private static bool Same(string a, string b)
        {
            return string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
        }

        public override string RegistryValue(string key, string name)
        {
            return values.Where(v => Same(v[0], key) && Same(v[1], name)).Select(v => v[2]).FirstOrDefault();
        }

        public override List<string> RegistryKeys(string key)
        {
            string under = key + "\\";
            return values.Where(v => v[0].StartsWith(under, StringComparison.OrdinalIgnoreCase))
                         .Select(v => v[0].Substring(under.Length).Split('\\')[0])
                         .Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        }

        public override List<string> RegistryValueNames(string key)
        {
            return values.Where(v => Same(v[0], key)).Select(v => v[1]).ToList();
        }

        public override Dictionary<string, string> RegistryValues(string key)
        {
            Dictionary<string, string> found = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (string[] value in values.Where(v => Same(v[0], key)))
            {
                found[value[1]] = value[2];
            }
            return found;
        }

        public override string Folder(string name)
        {
            return Path.Combine(root, name);
        }

        // endpoints.txt: a name, a tab and the address a test's own server answers at; a name not there has no answer.
        public override string Endpoint(string name, string usual)
        {
            string file = Path.Combine(root, "endpoints.txt");
            foreach (string line in File.Exists(file) ? File.ReadAllLines(file) : new string[0])
            {
                string[] parts = line.Split('\t');
                if (parts.Length == 2 && Same(parts[0], name))
                {
                    return parts[1];
                }
            }
            return "http://127.0.0.1:9/none/";
        }

        // The tests' own server too, which is on this PC and named in endpoints.txt.
        public override bool MayFetch(Uri address)
        {
            string file = Path.Combine(root, "endpoints.txt");
            return base.MayFetch(address) ||
                   (address.IsLoopback && File.Exists(file) && File.ReadAllLines(file).Any(l => l.Contains("\t" + address.GetLeftPart(UriPartial.Authority) + "/")));
        }

        // scan-delay.txt: how many milliseconds a scan takes, for the tests of what goes on meanwhile.
        public override void Pace()
        {
            string file = Path.Combine(root, "scan-delay.txt");
            int ms;
            if (File.Exists(file) && int.TryParse(File.ReadAllText(file).Trim(), out ms) && ms > 0)
            {
                System.Threading.Thread.Sleep(Math.Min(ms, 30000));
            }
        }

        public override string Resource(string indirect)
        {
            int slash = indirect.LastIndexOf('/');
            return slash >= 0 ? indirect.Substring(slash + 1).TrimEnd('}') : null;
        }
    }
}

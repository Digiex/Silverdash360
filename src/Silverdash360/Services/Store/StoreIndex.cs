// The store's index (Digiex/Silverdash360-Store, FORMAT.md): its sections and apps, read from index.json. Each app keeps
// its JSON object as it came, which is what an install saves beside the app (StoreInstaller.ManifestName), so the
// version installed is known later.
using System;
using System.Collections.Generic;
using System.Linq;
using Silverdash360.Core;

namespace Silverdash360.Services.Store
{
    /// <summary>A file of a package: the first is the package, the rest its parts.</summary>
    public sealed class StoreFile
    {
        public string Url;
        /// <summary>Where a feed item's file goes, with \ separators ("DashLaunch\"); null for a release's zip.</summary>
        public string Path;
        /// <summary>"7z" for a feed item's archive to extract; null for a zip (a release's) or a file copied as it is.</summary>
        public string Archive;
        /// <summary>For a package that isn't an archive but an app's one file, its executable: the name it's kept under
        /// in the app's folder; null for an archive.</summary>
        public string File;
        public string UserAgent;
        /// <summary>The request's Accept header; */* when null. Not in a catalogue: the updater's.</summary>
        public string Accept;
        /// <summary>Downloads it also from a server whose certificate can't be checked
        /// (<see cref="Silverlight360.Https.HttpsClient.AllowUncheckable"/>). Not in a catalogue: the updater's.</summary>
        public bool AllowUncheckable;
        public string Sha256;
        public long Size = -1;
        public long Unpacked = -1;

        internal static StoreFile Parse(IDictionary<string, object> json)
        {
            if (json == null)
            {
                return null;
            }
            return new StoreFile
            {
                Url = JsonReader.String(json, "url"),
                Path = JsonReader.String(json, "path"),
                Archive = JsonReader.String(json, "archive"),
                File = JsonReader.String(json, "file"),
                UserAgent = JsonReader.String(json, "userAgent"),
                Sha256 = JsonReader.String(json, "sha256"),
                Size = (long)JsonReader.Number(json, "size", -1),
                Unpacked = (long)JsonReader.Number(json, "unpacked", -1),
            };
        }
    }

    public sealed class StoreApp
    {
        public const string Apps = "apps";
        public const string Games = "games";
        public const string Plugins = "plugins";
        public const string Shells = "shells";
        /// <summary>DashLaunch plugins: a category of their own.</summary>
        public const string DashLaunch = "dashlaunch";
        /// <summary>The store's categories, in the order they're listed.</summary>
        public static readonly string[] Categories = { Apps, Games, Plugins, Shells, DashLaunch };

        public const string Xbox360 = "xbox360";
        public const string Windows = "windows";
        public const string Managed = "managed";

        /// <summary>The platform this build of Silverdash360 is.</summary>
#if SILVERDASH_PC
        public const string ThisPlatform = Windows;
#else
        public const string ThisPlatform = Xbox360;
#endif

        /// <summary>The platform an entry of a format is when it doesn't say.</summary>
        internal static string DefaultPlatform(string format)
        {
            return format == "plugin" || format == "shell" ? Managed : format == "exe" ? Windows : Xbox360;
        }

        /// <summary>Whether it runs where this Silverdash360 does: managed, or made for this platform.</summary>
        public bool RunsHere
        {
            get { return Platform == Managed || Platform == ThisPlatform; }
        }

        public string Id;
        /// <summary>GitHub's number for the repository (negative for a feed's item), the same after a rename.</summary>
        public long RepoId;
        public string Name;
        /// <summary>"-" for a feed item that names none.</summary>
        public string Version;
        public string Category;
        /// <summary>xex, exe (a Windows program), plugin, shell or files.</summary>
        public string Format;
        /// <summary>What it runs on: <see cref="Xbox360"/>, <see cref="Windows"/> or <see cref="Managed"/> (both). An
        /// entry without one is its format's: xex and files are the console's, exe is Windows', plugins and shells
        /// managed.</summary>
        public string Platform;
        public string Summary;
        public string Description;
        public string Author;
        public string License;
        public string Source;
        /// <summary>The section's id (StoreIndex.Sections) for a feed's item; null for the store's own.</summary>
        public string Section;
        /// <summary>Where it goes, "Apps/<folder>" or "Plugins/<id>"; null when Silverdash can't place it.</summary>
        public string Install;
        public string Launch;
        /// <summary>For an app that comes with a DashLaunch plugin: the plugin's .xex in the app's folder, which
        /// DashLaunch loads as the console starts once it's named in launch.ini. Null for an app without one.</summary>
        public string DashLaunchPlugin;
        public string PluginId;
        public string Assembly;
        public string Icon;
        public string SizeText;
        public string Needs;
        public string Via;
        public bool Attested;
        /// <summary>The lowest Silverdash version it runs on, such as "1.0"; null when it doesn't say.</summary>
        public string MinSilverdash;
        /// <summary>The highest Silverdash version that lists it, such as "1.1.0", for what only an older version needs;
        /// null when it doesn't say.</summary>
        public string MaxSilverdash;
        /// <summary>The plugin API it was built for; 0 when the entry doesn't say (the package's plugin.json does).</summary>
        public int Api;
        public StoreFile Package;
        public List<StoreFile> Parts = new List<StoreFile>();
        /// <summary>The entry as index.json has it.</summary>
        public IDictionary<string, object> Json;

        /// <summary>The folder it's installed as: the last part of Install.</summary>
        public string Folder
        {
            get { return Install == null ? null : Install.Substring(Install.LastIndexOf('/') + 1); }
        }

        public bool IsPlugin
        {
            get { return Format == "plugin"; }
        }

        /// <summary>A plugin of DashLaunch's: a .xex it loads as the console starts, named in its launch.ini.</summary>
        public bool IsDashLaunch
        {
            get { return Format == "dashlaunch"; }
        }

        /// <summary>Whether it states a version an update can be told by.</summary>
        public bool HasVersion
        {
            get { return !string.IsNullOrEmpty(Version) && Version != "-"; }
        }

        /// <summary>Whether this Silverdash runs it, by the entry's platform, minSilverdash, maxSilverdash and api.</summary>
        public bool Fits
        {
            get { return RunsHere && Misfit(MinSilverdash, IsPlugin ? Api : 0) == null && Outgrown(MaxSilverdash) == null; }
        }

        /// <summary>Why this Silverdash is past what's only for versions up to one (the entry's maxSilverdash); null
        /// when it isn't, or the entry names none. 1.1 and 1.1.0 are the same version.</summary>
        internal static string Outgrown(string maxSilverdash)
        {
            return Outgrown(maxSilverdash, new Version(BuildInfo.Version));
        }

        internal static string Outgrown(string maxSilverdash, Version mine)
        {
            Version highest;
            string text = maxSilverdash ?? "";
            if (!System.Version.TryParse(text.IndexOf('.') < 0 ? text + ".0" : text, out highest))
            {
                return null;
            }
            return Padded(mine) > Padded(highest) ? Strings.Format("Store.OnlyOlder", maxSilverdash) : null;
        }

        // A version with every part given: 1.1 is 1.1.0.0, where Version itself has 1.1 below 1.1.0.
        private static Version Padded(Version version)
        {
            return new Version(version.Major, version.Minor, Math.Max(version.Build, 0), Math.Max(version.Revision, 0));
        }

        /// <summary>Why this Silverdash doesn't run what needs a version of it, or a plugin built for an API (0 when not
        /// known); null when it does.</summary>
        internal static string Misfit(string minSilverdash, int api)
        {
            Version needed;
            string text = minSilverdash ?? "";
            if (System.Version.TryParse(text.IndexOf('.') < 0 ? text + ".0" : text, out needed) && needed > new Version(BuildInfo.Version))
            {
                return Strings.Format("Store.NeedsNewer", minSilverdash);
            }
            if (api != 0 && !Silverdash360.Plugins.PluginHost.Takes(api))
            {
                return Strings.Format("Plugins.State.Api", api, Silverdash360.Plugins.PluginHost.ApiVersion);
            }
            return null;
        }

        /// <summary>Why Silverdash can't install it; null when it can.</summary>
        public string CantInstall
        {
            get
            {
                if (!RunsHere)
                {
                    return Strings.Format("Store.OtherPlatform", Platform == Windows ? "Windows" : Platform == Xbox360 ? "Xbox 360" : Platform);
                }
                string misfit = Misfit(MinSilverdash, IsPlugin ? Api : 0) ?? Outgrown(MaxSilverdash);
                if (misfit != null)
                {
                    return misfit;
                }
                if (Package == null || string.IsNullOrEmpty(Package.Url))
                {
                    return Strings.Get("Store.NoPackage");
                }
                if (Format == "shell")
                {
                    return Strings.Get("Store.NoShells");
                }
                if (Parts.Count > 0)
                {
                    return Strings.Get("Store.NoParts");
                }
                if (Install == null)
                {
                    return Strings.Get("Store.NoPlace");
                }
                // DashLaunch is told the plugin's file by a path, which has to be one it reads whole.
                // And code that loads as the console starts is only taken as a .xex whose bytes the store vouches for.
                if (IsDashLaunch && (Launch == null || !StoreInstaller.ValidName(Launch) ||
                                     !Launch.EndsWith(".xex", StringComparison.OrdinalIgnoreCase) ||
                                     string.IsNullOrEmpty(Package.Sha256) ||
                                     !Silverdash360.Services.DashLaunch.LaunchIni.ValidValue(Folder + "\\" + Launch)))
                {
                    return Strings.Get("Store.NoPackage");
                }
                return null;
            }
        }

        /// <summary>A size to show: the package's, or what the feed says.</summary>
        public string SizeShown
        {
            get
            {
                if (Package != null && Package.Size > 0)
                {
                    return SystemService.FormatSize(Package.Size);
                }
                return SizeText;
            }
        }

        internal static StoreApp Parse(IDictionary<string, object> json)
        {
            StoreApp app = new StoreApp
            {
                Json = json,
                Id = JsonReader.String(json, "id"),
                RepoId = (long)JsonReader.Number(json, "repoId", 0),
                Name = JsonReader.String(json, "name"),
                Version = JsonReader.String(json, "version") ?? "-",
                Category = JsonReader.String(json, "category") ?? Apps,
                Format = JsonReader.String(json, "format") ?? "xex",
                Summary = JsonReader.String(json, "summary") ?? "",
                Description = JsonReader.String(json, "description"),
                Author = JsonReader.String(json, "author") ?? "",
                License = JsonReader.String(json, "license"),
                Source = JsonReader.String(json, "source"),
                Section = JsonReader.String(json, "section"),
                Install = JsonReader.String(json, "install"),
                Launch = JsonReader.String(json, "launch"),
                DashLaunchPlugin = JsonReader.String(json, "dashlaunchPlugin"),
                PluginId = JsonReader.String(json, "pluginId"),
                Assembly = JsonReader.String(json, "assembly"),
                Icon = JsonReader.String(json, "icon"),
                SizeText = JsonReader.String(json, "sizeText"),
                Needs = JsonReader.String(json, "needs"),
                MinSilverdash = JsonReader.String(json, "minSilverdash"),
                MaxSilverdash = JsonReader.String(json, "maxSilverdash"),
                Api = (int)JsonReader.Number(json, "api", 0),
                Package = StoreFile.Parse(Member(json, "package")),
            };
            app.Platform = JsonReader.String(json, "platform") ?? DefaultPlatform(app.Format);
            object attested;
            app.Attested = json.TryGetValue("attested", out attested) && attested is bool && (bool)attested;
            IDictionary<string, object> via = Member(json, "via");
            app.Via = via != null ? JsonReader.String(via, "name") : null;
            object parts;
            if (json.TryGetValue("parts", out parts) && parts is List<object>)
            {
                foreach (object part in (List<object>)parts)
                {
                    StoreFile file = StoreFile.Parse(part as IDictionary<string, object>);
                    if (file != null)
                    {
                        app.Parts.Add(file);
                    }
                }
            }
            if (app.Id == null || app.Name == null)
            {
                return null;
            }
            // The executable to list is a path inside the app's folder: one that leads out of it is none.
            if (app.Launch != null && (app.Launch.IndexOf(':') >= 0 || app.Launch.Replace('\\', '/').Split('/').Any(p => p == "..")))
            {
                app.Launch = null;
            }
            // A file is kept under the name the store gives only when it's one the drives take: else there's no package.
            if (app.Package != null && app.Package.File != null && !StoreInstaller.ValidName(app.Package.File))
            {
                app.Package = null;
            }
            // A plugin of DashLaunch's beside an app is taken only as a .xex by a name DashLaunch reads whole.
            if (app.DashLaunchPlugin != null && (app.Format != "xex" || !StoreInstaller.ValidName(app.DashLaunchPlugin) ||
                                                 !app.DashLaunchPlugin.EndsWith(".xex", StringComparison.OrdinalIgnoreCase) ||
                                                 !Silverdash360.Services.DashLaunch.LaunchIni.ValidValue(app.DashLaunchPlugin)))
            {
                app.DashLaunchPlugin = null;
            }
            // A place the store names is taken only when it's one Silverdash keeps apps or plugins in, one folder deep,
            // and the one its format goes in.
            if (app.Install != null && (!ValidInstall(app.Install) ||
                                        app.Install.StartsWith("DashLaunch/") != app.IsDashLaunch ||
                                        app.Install.StartsWith("Plugins/") != app.IsPlugin))
            {
                app.Install = null;
            }
            return app;
        }

        private static bool ValidInstall(string install)
        {
            string[] parts = install.Split('/');
            return parts.Length == 2 && (parts[0] == "Apps" || parts[0] == "Plugins" || parts[0] == "DashLaunch") &&
                   StoreInstaller.ValidName(parts[1]);
        }

        internal static IDictionary<string, object> Member(IDictionary<string, object> json, string name)
        {
            object value;
            return json != null && json.TryGetValue(name, out value) ? value as IDictionary<string, object> : null;
        }
    }

    /// <summary>A part of the store with its own heading: a feed's items, such as ConsoleMods.org's.</summary>
    public sealed class StoreSection
    {
        public string Id;
        public string Name;
        public string Credit;
        public string Url;
    }

    public sealed class StoreIndex
    {
        public DateTime Generated;
        public List<StoreSection> Sections = new List<StoreSection>();
        public List<StoreApp> Apps = new List<StoreApp>();

        public StoreApp Find(string id)
        {
            return Apps.FirstOrDefault(a => string.Equals(a.Id, id, StringComparison.OrdinalIgnoreCase));
        }

        public static StoreIndex Parse(string text)
        {
            IDictionary<string, object> json = JsonReader.Parse(text) as IDictionary<string, object>;
            if (json == null || JsonReader.Number(json, "schema", 0) < 1)
            {
                // A later schema only adds fields (FORMAT.md), and the ones not known here are ignored.
                throw new FormatException(Strings.Get("Store.BadIndex"));
            }
            StoreIndex index = new StoreIndex();
            DateTime generated;
            if (DateTime.TryParse(JsonReader.String(json, "generated"), System.Globalization.CultureInfo.InvariantCulture,
                                  System.Globalization.DateTimeStyles.AdjustToUniversal, out generated))
            {
                index.Generated = generated;
            }
            object list;
            if (json.TryGetValue("sections", out list) && list is List<object>)
            {
                foreach (IDictionary<string, object> s in ((List<object>)list).OfType<IDictionary<string, object>>())
                {
                    index.Sections.Add(new StoreSection
                    {
                        Id = JsonReader.String(s, "id"),
                        Name = JsonReader.String(s, "name"),
                        Credit = JsonReader.String(s, "credit"),
                        Url = JsonReader.String(s, "url"),
                    });
                }
            }
            if (json.TryGetValue("apps", out list) && list is List<object>)
            {
                foreach (IDictionary<string, object> a in ((List<object>)list).OfType<IDictionary<string, object>>())
                {
                    StoreApp app = StoreApp.Parse(a);
                    if (app != null)
                    {
                        index.Apps.Add(app);
                    }
                }
            }
            return index;
        }
    }
}

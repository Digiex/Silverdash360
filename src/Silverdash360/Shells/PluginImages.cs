// The native images of the plugins and the shell plugin in use, compiled on the console itself when they're new or
// Silverdash360 is (an image fits only the framework and the app it was compiled against), and loaded at every start
// after that, so they run as compiled code as the app's own assemblies do, not through the JIT (Xbox360ADK
// library\Adk360.NativeImages, docs\aot.md "Compiling on the console").
//
// The kit compiles and loads an assembly beside default.xex (game:\<name>.dll, where the host's compiler and the
// runtime's assembly list find it), so a plugin's DLL is copied there first. Prepare, at the start, finds every one that
// needs an image and has them all compiled in one go: the title starts again, compiles them in place of the app, and
// starts the app again, which loads the images. One that twice leaves no image isn't tried again until it or
// Silverdash360 changes (aot\<name>.tried): it runs through the JIT, as all do in a build whose host can't compile
// (-NoDll).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Adk360;
using Silverdash360.Core;

namespace Silverdash360.Shells
{
    internal static class PluginImages
    {
        private const string AotFolder = "aot";
        private const string TriedSuffix = ".tried";
        // Compiles that leave no image: the first may have been cut off by the power.
        private const int Tries = 2;
        // The longest assembly name that gets an image: the console's drives take file names of 42 characters, and the
        // image's is the name and ".ni.dll".
        private const int MaxName = 35;

        // The assemblies whose images are in place.
        private static readonly HashSet<string> loaded = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        private static HashSet<string> package;

        /// <summary>
        /// Whether Silverdash360's own package has a DLL of this name beside default.xex, loaded yet or not, which no
        /// plugin's or shell's copy may replace: those files.txt and ni.txt name. A build without them owns none.
        /// </summary>
        public static bool IsPackages(string name)
        {
            lock (loaded)
            {
                if (package == null)
                {
                    package = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    foreach (string list in new[] { "files.txt", "ni.txt" }.Where(File.Exists))
                    {
                        // A file's name first on each line; ni.txt has its addresses after it.
                        foreach (string file in File.ReadAllLines(list).Select(l => l.Trim().Split(' ')[0]))
                        {
                            string suffix = new[] { ".ni.dll", ".dll" }.FirstOrDefault(s => file.EndsWith(s, StringComparison.OrdinalIgnoreCase));
                            if (suffix != null)
                            {
                                package.Add(file.Substring(0, file.Length - suffix.Length));
                            }
                        }
                    }
                }
                return package.Contains(name);
            }
        }

        /// <summary>An assembly to have compiled: its name, its file, and what the player calls it.</summary>
        public sealed class Wanted
        {
            public string Name;
            public string Path;
            public string Title;
        }

        /// <summary>
        /// Puts the assemblies' native images in place, before any of them loads. Where some have none, the title starts
        /// again to compile them, all in one go, and this doesn't return.
        /// </summary>
        public static void Prepare(IEnumerable<Wanted> assemblies)
        {
            List<Wanted> missing = new List<Wanted>();
            foreach (Wanted wanted in assemblies)
            {
                try
                {
                    string copy = CopyOf(wanted.Name);
                    if (wanted.Name.Length > MaxName)
                    {
                        // No file is made for it, and a copy an earlier start left isn't loaded in place of its file.
                        Log.Write("Plugin images: {0}'s name is over {1} characters, so through the JIT", wanted.Name, MaxName);
                        if (!IsPackages(wanted.Name) && File.Exists(copy))
                        {
                            File.Delete(copy);
                        }
                        continue;
                    }
                    // A copy made just now isn't in the runtime's list of assemblies until the next start; nor its image.
                    bool copied = Refresh(wanted.Path, copy);
                    long started = Environment.TickCount64;
                    if (!copied && NativeImages.Load(wanted.Name))
                    {
                        Log.Write("Plugin images: {0}'s native image loaded in {1} ms", wanted.Name, Environment.TickCount64 - started);
                        loaded.Add(wanted.Name);
                        File.Delete(TriedFile(wanted.Name));
                        continue;
                    }
                    if (TimesTried(wanted.Name, copy) >= Tries)
                    {
                        Log.Write("Plugin images: {0} was compiled and has no image, so through the JIT", wanted.Name);
                        continue;
                    }
                    missing.Add(wanted);
                }
                catch (Exception e)
                {
                    Log.Write("Plugin images: {0} has no native image: {1}", wanted.Name, e.Message);
                }
            }
            if (missing.Count > 0)
            {
                Compile(missing);
            }
        }

        private static void Compile(List<Wanted> missing)
        {
            string log = NativeImages.LastCompileLog.Trim();
            if (log.Length > 0)
            {
                Log.Write("Plugin images: the last compile said: {0}", log);
            }
            try
            {
                Directory.CreateDirectory(AotFolder);
                // One whose try can't be counted isn't compiled, as it would be at every start; the rest still are.
                List<Wanted> counted = new List<Wanted>();
                foreach (Wanted wanted in missing)
                {
                    try
                    {
                        string copy = CopyOf(wanted.Name);
                        File.WriteAllText(TriedFile(wanted.Name), Stamp(copy) + "\n" + (TimesTried(wanted.Name, copy) + 1));
                        counted.Add(wanted);
                    }
                    catch (Exception e)
                    {
                        Log.Write("Plugin images: {0} isn't compiled, so through the JIT: {1}", wanted.Name, e.Message);
                    }
                }
                if (counted.Count == 0)
                {
                    return;
                }
                Log.Write("Plugin images: compiling {0} on the console; the dashboard starts again",
                          string.Join(", ", counted.Select(w => w.Name)));
                Console.Out.Flush();
                // The host's own font has only English letters: the text is a picture, or else the host's own text.
                NativeImages.CompileScreen = CompileScreen.Draw(
                    Strings.Format("Plugins.Compiling", string.Join(", ", counted.Select(w => w.Title))));
                NativeImages.CompileAndRestart(counted.Select(w => w.Name).ToList());
            }
            catch (NotSupportedException)
            {
                // A -NoDll build: a copy would only be a second assembly of the same name.
                Log.Write("Plugin images: this build can't compile on the console, so the plugins run through the JIT");
                foreach (Wanted wanted in missing)
                {
                    File.Delete(CopyOf(wanted.Name));
                    File.Delete(TriedFile(wanted.Name));
                }
            }
            catch (Exception e)
            {
                Log.Write("Plugin images: can't compile: {0}", e.Message);
            }
        }

        /// <summary>
        /// The assembly at <paramref name="path"/>: from its native image when <see cref="Prepare"/> put it in place, else
        /// through the JIT.
        /// </summary>
        public static Assembly Load(string name, string path)
        {
#if SILVERDASH_PC
            return Services.PluginContext.Load(path);
#else
            return name != null && loaded.Contains(name) ? Assembly.Load(new AssemblyName(name)) : Assembly.LoadFrom(path);
#endif
        }

        /// <summary>
        /// Whether a plugin or a shell can be taken off and loaded again while Silverdash runs: on a PC, where each is
        /// loaded from its file's bytes into a context of its own (PluginContext). A console's is in use until
        /// Silverdash ends, and its native image is compiled at a start.
        /// </summary>
#if SILVERDASH_PC
        public static readonly bool HotReload = true;
#else
        public static readonly bool HotReload = false;
#endif

        /// <summary>Lets go of an assembly Load gave, where it can be (HotReload).</summary>
        public static void Unload(Assembly assembly)
        {
#if SILVERDASH_PC
            Services.PluginContext.Unload(assembly);
#endif
        }

        /// <summary>Whether a loaded assembly is the app's own, not a plugin's or a shell's loaded to be taken off again.</summary>
        public static bool IsApps(Assembly assembly)
        {
#if SILVERDASH_PC
            return Services.PluginContext.IsApps(assembly);
#else
            return true;
#endif
        }

        /// <summary>Takes off the images and copies of assemblies that are no plugin's or shell's any more.</summary>
        public static void Prune(ICollection<string> keep)
        {
            try
            {
                if (!Directory.Exists(AotFolder))
                {
                    return;
                }
                foreach (string name in Directory.GetFiles(AotFolder).Select(Path.GetFileName)
                                                 .Where(f => f.EndsWith(".hash") || f.EndsWith(TriedSuffix))
                                                 .Select(Path.GetFileNameWithoutExtension).Distinct().ToList())
                {
                    if (!keep.Contains(name, StringComparer.OrdinalIgnoreCase))
                    {
                        Remove(name);
                    }
                }
                NativeImages.Prune(keep.ToList());
            }
            catch (Exception e)
            {
                Log.Write("Plugin images: not tidied: {0}", e.Message);
            }
        }

        /// <summary>Takes off an assembly's image and its copy, as when its plugin is replaced or removed.</summary>
        public static void Remove(string name)
        {
            try
            {
                NativeImages.Remove(name);
                File.Delete(TriedFile(name));
                if (!IsPackages(name))
                {
                    File.Delete(CopyOf(name));
                }
                Log.Write("Plugin images: {0}'s taken off", name);
            }
            catch (Exception e)
            {
                Log.Write("Plugin images: {0}'s not taken off: {1}", name, e.Message);
            }
        }

        // Copies the plugin beside default.xex when the copy there differs; whether it did.
        private static bool Refresh(string path, string copy)
        {
            if (IsPackages(Path.GetFileNameWithoutExtension(copy)))
            {
                throw new IOException("Silverdash360 has a " + Path.GetFileName(copy) + " of its own");
            }
            if (File.Exists(copy))
            {
                FileInfo source = new FileInfo(path), target = new FileInfo(copy);
                if (source.Length == target.Length && SameBytes(path, copy))
                {
                    return false;
                }
            }
            File.Copy(path, copy, true);
            return true;
        }

        private static bool SameBytes(string a, string b)
        {
            byte[] x = File.ReadAllBytes(a), y = File.ReadAllBytes(b);
            return x.AsSpan().SequenceEqual(y);
        }

        private static string CopyOf(string name)
        {
            return Path.GetFullPath(name + ".dll");
        }

        private static string TriedFile(string name)
        {
            return Path.Combine(AotFolder, name + TriedSuffix);
        }

        // How many compiles of the file as it is, for this build, have been started.
        private static int TimesTried(string name, string copy)
        {
            string file = TriedFile(name);
            if (!File.Exists(file))
            {
                return 0;
            }
            string[] lines = File.ReadAllText(file).Split('\n');
            int times;
            return lines.Length > 1 && lines[0] == Stamp(copy) && int.TryParse(lines[1], out times) ? times : 0;
        }

        // The file as it is, its size and when it was written, and the build it would be compiled against.
        private static string Stamp(string file)
        {
            FileInfo info = new FileInfo(file);
            return info.Length + " " + info.LastWriteTimeUtc.Ticks + " " + typeof(PluginImages).Module.ModuleVersionId;
        }
    }
}

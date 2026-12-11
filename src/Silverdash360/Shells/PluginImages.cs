// A shell plugin's native image, compiled on the console itself the first time the plugin is used and loaded at every
// start after that, so the plugin runs as compiled code as the app's own assemblies do, not through the JIT (Xbox360ADK
// library\Adk360.NativeImages, docs\aot.md "Compiling on the console").
//
// The kit compiles and loads an assembly beside default.xex (game:\<name>.dll, where the host's compiler and the
// runtime's assembly list find it), so the plugin, Shells\<id>.dll, is copied there first. The compile runs in place of
// the app: the title starts again, compiles (the app's splash and "Compiling, please wait" meanwhile) and starts the app
// again, which loads the image. A compile that leaves no image isn't tried again for the same file (aot\<id>.tried):
// the plugin runs through the JIT, as it does in a build whose host can't compile (-NoDll).
using System;
using System.IO;
using System.Reflection;
using Adk360;
using Silverdash360.Core;

namespace Silverdash360.Shells
{
    internal static class PluginImages
    {
        private const string AotFolder = "aot";

        /// <summary>
        /// The plugin at <paramref name="path"/> as an assembly, from its native image when it has one; else the title
        /// starts again to compile it (and this doesn't return), else null for the caller to load it through the JIT.
        /// </summary>
        public static Assembly Load(string id, string path)
        {
            string copy = Path.GetFullPath(id + ".dll");
            bool copied;
            try
            {
                copied = Refresh(path, copy);
            }
            catch (Exception e)
            {
                Log.Write("Plugin images: can't copy {0} beside default.xex, so no native image: {1}", path, e.Message);
                return null;
            }
            long started = Environment.TickCount64;
            // A copy made just now isn't in the runtime's list of assemblies until the next start; nor its image.
            if (!copied && NativeImages.Load(id))
            {
                Log.Write("Plugin images: {0}'s native image loaded in {1} ms", id, Environment.TickCount64 - started);
                if (File.Exists(TriedFile(id)))
                {
                    File.Delete(TriedFile(id));
                }
                return Assembly.Load(new AssemblyName(id));
            }
            string stamp = Stamp(copy);
            if (File.Exists(TriedFile(id)) && File.ReadAllText(TriedFile(id)) == stamp)
            {
                string log = NativeImages.LastCompileLog;
                Log.Write("Plugin images: {0} was compiled once and has no image, so through the JIT{1}", id,
                          log.Length > 0 ? ": " + log.Trim() : "");
                return null;
            }
            try
            {
                Directory.CreateDirectory(AotFolder);
                File.WriteAllText(TriedFile(id), stamp);
                Log.Write("Plugin images: compiling {0}'s native image on the console; the dashboard starts again", id);
                Console.Out.Flush();
                NativeImages.CompileAndRestart(id);
            }
            catch (NotSupportedException)
            {
                // A -NoDll build: the copy would only be a second assembly of the same name.
                Log.Write("Plugin images: this build can't compile on the console, so {0} runs through the JIT", id);
                File.Delete(copy);
            }
            catch (Exception e)
            {
                Log.Write("Plugin images: can't compile {0}: {1}", id, e.Message);
            }
            return null;
        }

        // Copies the plugin beside default.xex when the copy there differs; whether it did.
        private static bool Refresh(string path, string copy)
        {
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

        private static string TriedFile(string id)
        {
            return Path.Combine(AotFolder, id + ".tried");
        }

        // The file as it is: its size and when it was written.
        private static string Stamp(string file)
        {
            FileInfo info = new FileInfo(file);
            return info.Length + " " + info.LastWriteTimeUtc.Ticks;
        }
    }
}

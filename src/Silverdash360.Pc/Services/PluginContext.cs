// A plugin's or a shell's assembly on a PC, loaded so that it can be taken off and loaded again while Silverdash runs:
// from the file's bytes, which leaves the file free to be replaced or deleted, and into a context of its own, as an
// assembly of a name is only loaded once into a context. What the app has (Silverdash360, the ADK, Avalonia, .NET) comes
// from the app, so that a plugin's IPlugin is the app's; a library the plugin brings beside it is loaded with it, the
// same way. A context that's taken off goes when nothing uses its assembly any more; nothing waits for that.
using System;
using System.IO;
using System.Reflection;
using System.Runtime.Loader;

namespace Silverdash360.Services
{
    public sealed class PluginContext : AssemblyLoadContext
    {
        private readonly string folder;

        private PluginContext(string folder, string name) : base(name, true)
        {
            this.folder = folder;
        }

        /// <summary>Loads the assembly in a file, in a context of its own.</summary>
        public static Assembly Load(string path)
        {
            path = Path.GetFullPath(path);
            return new PluginContext(Path.GetDirectoryName(path), "plugin " + path).FromFile(path);
        }

        /// <summary>Takes off the context an assembly was loaded in by Load; nothing for any other assembly.</summary>
        public static void Unload(Assembly assembly)
        {
            PluginContext context = assembly != null ? GetLoadContext(assembly) as PluginContext : null;
            if (context != null)
            {
                context.Unload();
            }
        }

        /// <summary>Whether an assembly is the app's own, not a plugin's or a shell's.</summary>
        public static bool IsApps(Assembly assembly)
        {
            return !(GetLoadContext(assembly) is PluginContext);
        }

        private Assembly FromFile(string path)
        {
            string symbols = Path.ChangeExtension(path, ".pdb");
            using (MemoryStream assembly = new MemoryStream(File.ReadAllBytes(path)))
            using (MemoryStream debug = File.Exists(symbols) ? new MemoryStream(File.ReadAllBytes(symbols)) : null)
            {
                return LoadFromStream(assembly, debug);
            }
        }

        protected override Assembly Load(AssemblyName name)
        {
            try
            {
                return Default.LoadFromAssemblyName(name);
            }
            catch (Exception)
            {
                // Not the app's: the plugin's own, beside it.
            }
            string path = Path.Combine(folder, name.Name + ".dll");
            return File.Exists(path) ? FromFile(path) : null;
        }
    }
}

// Silverdash360's part of its update planner: the kit builds it, with its own job reader and runner, into
// updater\planner.dll (the Xbox 360 ADK's docs/updater.md), which the version *before* this one loads to plan and do
// the update to this one, and this one loads once to settle in. Not part of Silverdash360.dll, and it uses nothing but
// .NET: no type of the dashboard's or the kit's.
using System.Collections.Generic;
using System.IO;

public static partial class UpdatePlanner
{
    // What the Silverlight builds (0.5.2 and older) had that no build since has, and files a release since
    // replaced under another name: Silverlight360.Https 0.1.0's https360.xex, and the Avalonia build's assembly
    // until 2026-12-13, Silverdash360.Avalonia.dll, with its image. INSTALL.txt stays: an install keeps it.
    static readonly string[] Silverlight =
    {
        "AppManifest.xaml", "Silverlight360.Common.dll", "Silverlight360.Common.ni.dll", "Silverlight360.Https.dll",
        "Silverlight360.Https.ni.dll", "Silverlight360.Https/curl-COPYING.txt",
        "Silverlight360.Https/mbedtls-LICENSE.txt", "SplashScreenImage.jpg", "SplashScreenImage480.jpg",
        "SplashScreenShell.png", "XboxAppManifest.xml", "cacert.pem", "https360.dll", "licenses/Selawik-OFL.txt",
        "https360.xex", "Silverdash360.Avalonia.dll", "aot/Silverdash360.Avalonia.ni.dll",
        "aot/Silverdash360.Avalonia.tried",
    };

    // 1.0.0's files that later builds don't have: the runtime's and the kit's assemblies and images, which are
    // inside default.xex since 1.1.0.
    static readonly string[] Loose =
    {
        "Adk360.Controls.dll", "Adk360.Controls.ni.dll", "Adk360.NativeImages.dll", "Adk360.Platform.dll",
        "Adk360.Platform.ni.dll", "Avalonia.Base.dll", "Avalonia.Base.ni.dll", "Avalonia.Controls.dll",
        "Avalonia.Controls.ni.dll", "Avalonia.DesignerSupport.dll", "Avalonia.Dialogs.dll", "Avalonia.HarfBuzz.dll",
        "Avalonia.HarfBuzz.ni.dll", "Avalonia.Headless.dll", "Avalonia.Markup.Xaml.dll", "Avalonia.Markup.dll",
        "Avalonia.Markup.ni.dll", "Avalonia.Metal.dll", "Avalonia.MicroCom.dll", "Avalonia.OpenGL.dll",
        "Avalonia.Remote.Protocol.dll", "Avalonia.Skia.dll", "Avalonia.Skia.ni.dll", "Avalonia.Themes.Simple.dll",
        "Avalonia.Vulkan.dll", "Avalonia.dll", "HarfBuzzSharp.dll", "HarfBuzzSharp.ni.dll", "MicroCom.Runtime.dll",
        "Microsoft.Win32.Primitives.dll", "SkiaSharp.dll", "SkiaSharp.ni.dll", "System.Collections.Concurrent.dll",
        "System.Collections.Immutable.dll", "System.Collections.Immutable.ni.dll",
        "System.Collections.NonGeneric.dll", "System.Collections.Specialized.dll", "System.Collections.dll",
        "System.Collections.ni.dll", "System.ComponentModel.Annotations.dll",
        "System.ComponentModel.EventBased~1.dll", "System.ComponentModel.Primitives.dll",
        "System.ComponentModel.TypeConver~1.dll", "System.ComponentModel.dll", "System.Console.dll",
        "System.Console.ni.dll", "System.Diagnostics.DiagnosticSou~1.dll", "System.Diagnostics.FileVersionInfo.dll",
        "System.Diagnostics.Process.dll", "System.Diagnostics.TraceSource.dll", "System.Diagnostics.Tracing.dll",
        "System.Drawing.Primitives.dll", "System.Formats.Asn1.dll", "System.IO.Compression.Brotli.dll",
        "System.IO.Compression.dll", "System.IO.FileSystem.DriveInfo.dll", "System.IO.MemoryMappedFiles.dll",
        "System.IO.Pipes.dll", "System.Linq.AsyncEnumerable.dll", "System.Linq.Expressions.dll", "System.Linq.dll",
        "System.Linq.ni.dll", "System.Memory.dll", "System.Net.Http.dll", "System.Net.Http.ni.dll",
        "System.Net.Mail.dll", "System.Net.NameResolution.dll", "System.Net.NetworkInformation.dll",
        "System.Net.Primitives.dll", "System.Net.Quic.dll", "System.Net.Requests.dll", "System.Net.Security.dll",
        "System.Net.Sockets.dll", "System.Net.WebClient.dll", "System.Net.WebHeaderCollection.dll",
        "System.Numerics.Vectors.dll", "System.ObjectModel.dll", "System.ObjectModel.ni.dll",
        "System.Private.CoreLib.dll", "System.Private.CoreLib.ni.dll", "System.Private.Uri.dll",
        "System.Private.Uri.ni.dll", "System.Private.Xml.Linq.dll", "System.Private.Xml.Linq.ni.dll",
        "System.Private.Xml.dll", "System.Private.Xml.ni.dll", "System.Reflection.Emit.ILGenerat~1.dll",
        "System.Reflection.Emit.Lightweight.dll", "System.Reflection.Emit.dll", "System.Reflection.Metadata.dll",
        "System.Reflection.Primitives.dll", "System.Resources.Writer.dll", "System.Runtime.InteropServices.dll",
        "System.Runtime.Intrinsics.dll", "System.Runtime.Loader.dll", "System.Runtime.Numerics.dll",
        "System.Runtime.Serialization.For~1.dll", "System.Runtime.dll", "System.Security.Claims.dll",
        "System.Security.Cryptography.dll", "System.Text.Encoding.CodePages.dll",
        "System.Text.Encoding.Extensions.dll", "System.Text.RegularExpressions.dll",
        "System.Threading.Channels.dll", "System.Threading.Thread.dll", "System.Threading.ThreadPool.dll",
        "System.Threading.dll", "System.Web.HttpUtility.dll", "System.Xml.ReaderWriter.dll",
        "System.Xml.XDocument.dll",
    };

    // The first word of each line of the app's list files, as names beside the host.
    static HashSet<string> Named(string app, params string[] lists)
    {
        var names = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);
        foreach (string list in lists)
        {
            string path = Path.Combine(app, list);
            if (!File.Exists(path))
                continue;
            foreach (string line in File.ReadAllLines(path))
            {
                string name = line.Trim().Split(' ')[0].Replace('\\', '/');
                if (name.Length > 0 && !name.StartsWith("#"))
                    names.Add(name);
            }
        }
        return names;
    }

    // Settling in, on this version's first start, however it got there: by its own updater, by 1.0.0's or a
    // Silverlight build's, which know nothing of this, or copied over an older install by hand. Deletes what those
    // versions left in the dashboard's folder, and what an update left unpacked. The kit's own steps, before these,
    // have moved the assemblies beside the host that this version doesn't list into bak (the host loads every one):
    // those are gone from here by then, and their images and the other files go now.
    static partial void Settle(IReadOnlyDictionary<string, string> update, ref string job)
    {
        string app = update["app"];
        foreach (string[] names in new[] { Silverlight, Loose })
        {
            foreach (string name in names)
            {
                if (File.Exists(Path.Combine(app, name.Replace('/', Path.DirectorySeparatorChar))))
                    job += "?delete\t" + name + "\n";
            }
        }
        // Images beside the host that this version doesn't name (files.txt, ni.txt): the Silverlight builds' (mscorlib,
        // System and the rest, some 70 with the base package's) and 1.0.0's. Plugins' and shells' images are in aot\.
        // And what the Silverlight builds' updater left of a file it replaced (.old) or didn't finish (.new).
        HashSet<string> named = Named(app, "files.txt", "ni.txt");
        if (named.Count > 0 && Directory.Exists(app))
        {
            foreach (string file in Directory.GetFiles(app))
            {
                string name = Path.GetFileName(file);
                bool image = name.EndsWith(".ni.dll", System.StringComparison.OrdinalIgnoreCase) && !named.Contains(name);
                bool swapped = name.EndsWith(".old", System.StringComparison.OrdinalIgnoreCase) ||
                               name.EndsWith(".new", System.StringComparison.OrdinalIgnoreCase);
                if ((image || swapped) && !job.Contains("\t" + name + "\n"))
                    job += "?delete\t" + name + "\n";
            }
        }
        // The Silverlight builds' Silverlight360.Https folder, once its files are gone, and an update's staging folder.
        job += "?rmdir\tSilverlight360.Https\n" + "?rmtree\t_release\n";
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using Silverdash360.Core;
using Silverdash360.Native;
using Silverdash360.Services;
using Silverlight360;

namespace Silverdash360.Debugging
{
    /// <summary>The server itself, the console, memory and the log.</summary>
    public sealed class SystemCommands : IDebugCommands
    {
        private const int PageSize = 4096;

        private readonly DebugServer server;

        public SystemCommands(DebugServer server)
        {
            this.server = server;
        }

        public void Register(DebugCommandSet commands)
        {
            commands.Add("help", "", "Lists the commands.", Help);
            commands.Add("ping", "", "Answers pong.", r => "pong");
            commands.Add("echo", "<text>", "Sends the text back.", r => r.Text);
            commands.Add("info", "", "The dashboard, the console and the server.", Info);
            commands.Add("memory", "[collect]", "Managed heap and the kernel's memory counts; collect runs the GC first.", Memory);
            commands.Add("assemblies", "", "The assemblies loaded so far, in the order they were.", r =>
            {
                System.Collections.Generic.List<object> names = new System.Collections.Generic.List<object>();
                foreach (System.Reflection.Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
                {
                    names.Add(assembly.GetName().Name);
                }
                return new JsonObject { { "count", names.Count }, { "names", names } };
            });
#if !SILVERDASH_PC
            commands.Add("memory.owners", "", "Writes who holds the C heap to game:\\alloc-owners.txt; owners is -1 unless the host was linked to count them.", r =>
            {
                try
                {
                    return new JsonObject { { "owners", xsdk_host_alloc_owners() }, { "file", "game:\\alloc-owners.txt" } };
                }
                catch (EntryPointNotFoundException)
                {
                    return new JsonObject { { "owners", -1 } };
                }
            });
            commands.Add("memory.large", "[reset]", "Large objects (8000 bytes and up) allocated since the last reset, by class; reset starts the count again.", r =>
            {
                try
                {
                    byte[] text = new byte[6000];
                    int length = xsdk_host_large_objects(text, text.Length, r.Text.Trim() == "reset" ? 1 : 0);
                    System.Collections.Generic.List<object> classes = new System.Collections.Generic.List<object>();
                    if (length > 0)
                    {
                        foreach (string line in System.Text.Encoding.UTF8.GetString(text, 0, length).Split('\n'))
                        {
                            classes.Add(line);
                        }
                    }
                    return new JsonObject { { "status", length }, { "classes", classes } };
                }
                catch (EntryPointNotFoundException)
                {
                    return new JsonObject { { "status", -1 } };
                }
            });
#endif
            commands.Add("images", "", "Images decoded so far, their pixels and time, and those kept.", r => UiThread.Invoke(() =>
            {
                ImageService images = server.Context.Images;
                return (object)new JsonObject
                {
                    { "decoded", images.Decoded },
                    { "decodedPixels", images.DecodedPixels },
                    { "decodeMs", images.DecodeTicks * 1000 / System.Diagnostics.Stopwatch.Frequency },
                    { "kept", images.Kept },
                    { "keptPixels", images.KeptPixels },
                    { "pending", images.Pending },
                };
            }));
            commands.Add("images.aurora", "[refresh]", "Aurora's folders found, the games in them, and the pictures read from them and their time; refresh looks for them again first.", r =>
            {
                AuroraArt aurora = server.Context.Images.Aurora;
                if (aurora == null)
                {
                    throw new DebugException("Aurora's art is the console's only.");
                }
                bool changed = r.Arg(0, "") == "refresh" && aurora.Refresh();
                return new JsonObject
                {
                    { "folders", string.Join(", ", aurora.Roots) },
                    { "games", aurora.Games },
                    { "scanMs", aurora.ScanMs },
                    { "pictures", aurora.Pictures },
                    { "picturesMs", aurora.PicturesMs },
                    { "changed", changed },
                };
            });
            commands.Add("log", "[count] [text]", "The latest lines the dashboard logged (kept: " + Log.Kept + "), or the latest with text in them.",
                         r => Matching(Log.Recent(Log.Kept), r.Int(0, 50), r.Arg(1, null)));
            commands.Add("time", "", "The runtime's local time and zone (TimeZoneInfo.Local) beside the console's by its settings.", Time);
            commands.Add("log.write","<text>", "Writes a line to the log (\"Marker: <text>\"), to find a moment by later.", r =>
            {
                r.Arg(0, "text", true);
                Log.Write("Marker: " + r.Text);
                return Log.Recent(1);
            });
            commands.Add("log.file", "[count] [text]", "The latest lines of " + OutputLog + ", the console output since the start (the " +
                         "runtime's lines too), or the latest with text in them.", r => Matching(ReadOutputLog(), r.Int(0, 100), r.Arg(1, null)));
            commands.Add("status", "<text>", "Shows a message in the hub's footer.", r =>
            {
                UiThread.Invoke(() => server.Context.ShowStatus(r.Text));
                return null;
            });
        }

        // The console output beside default.xex, open for writing while the dashboard runs.
        private const string OutputLog = "default.log";

        private static List<string> Matching(List<string> lines, int count, string text)
        {
            if (!string.IsNullOrEmpty(text))
            {
                lines = lines.FindAll(l => l.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0);
            }
            count = Math.Max(0, Math.Min(count, lines.Count));
            return lines.GetRange(lines.Count - count, count);
        }

        private static List<string> ReadOutputLog()
        {
            try
            {
                using (FileStream stream = new FileStream(OutputLog, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                using (StreamReader reader = new StreamReader(stream))
                {
                    List<string> lines = new List<string>();
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        lines.Add(line);
                    }
                    return lines;
                }
            }
            catch (Exception e)
            {
                throw new DebugException(OutputLog + " can't be read: " + e.Message);
            }
        }

        // The runtime's local time and its zone, which come from the console's time zone settings.
        private static object Time(DebugRequest request)
        {
            DateTime utc = DateTime.UtcNow;
            TimeZoneInfo local = TimeZoneInfo.Local;
            return new JsonObject
            {
                { "utc", utc.ToString("s", System.Globalization.CultureInfo.InvariantCulture) },
                { "now", DateTime.Now.ToString("s", System.Globalization.CultureInfo.InvariantCulture) },
                { "zoneId", local.Id },
                { "standardName", local.StandardName },
                { "daylightName", local.DaylightName },
                { "baseOffset", local.BaseUtcOffset.ToString() },
                { "offsetNow", local.GetUtcOffset(utc).ToString() },
                { "offsetJanuary", local.GetUtcOffset(new DateTime(utc.Year, 1, 15, 12, 0, 0, DateTimeKind.Utc)).ToString() },
                { "offsetJuly", local.GetUtcOffset(new DateTime(utc.Year, 7, 15, 12, 0, 0, DateTimeKind.Utc)).ToString() },
                { "daylightSaving", local.SupportsDaylightSavingTime },
                { "tz", Environment.GetEnvironmentVariable("TZ") },
            };
        }

        private object Help(DebugRequest request)
        {
            List<JsonObject> list = new List<JsonObject>();
            foreach (DebugCommand command in server.Commands.All)
            {
                list.Add(new JsonObject { { "name", command.Name }, { "usage", command.Usage }, { "help", command.Help } });
            }
            return list;
        }

        private object Info(DebugRequest request)
        {
            SystemService system = server.Context.System;
            return new JsonObject
            {
                { "app", typeof(App).Assembly.FullName },
                { "protocol", DebugServer.ProtocolVersion },
                { "systemVersion", system.SystemVersion },
                { "titleId", system.CurrentTitleId },
                { "language", system.Language },
                { "consoleTime", system.ConsoleTime },
                { "uptimeMs", Environment.TickCount64 - server.StartedAt },
                { "address", server.Context.Ftp.Address },
                { "debugPort", server.ListeningPort },
                { "debugClients", server.ClientCount },
                { "ftpRunning", server.Context.Ftp.IsRunning },
                { "processors", Environment.ProcessorCount },
            };
        }

        private static object Memory(DebugRequest request)
        {
            bool collect = request.Arg(0, "") == "collect";
            long before = GC.GetTotalMemory(false);
            JsonObject result = new JsonObject { { "managedBytes", before } };
            if (collect)
            {
                result.Add("managedBytesAfterCollect", GC.GetTotalMemory(true));
            }
            // The collections so far, young and whole-heap: a start's or a scroll's show how much the GC had to do.
            result.Add("collections", new JsonObject { { "minor", GC.CollectionCount(0) }, { "major", GC.CollectionCount(GC.MaxGeneration) } });
#if !SILVERDASH_PC
            // What Skia keeps on the GPU (textures of the images and layers drawn), which the kernel counts as physical.
            if (Adk360.Platform.XboxApp.Gpu != null)
            {
                var cache = Adk360.Platform.XboxApp.Gpu.ResourceCacheUsage();
                result.Add("gpuCache", new JsonObject
                {
                    { "resources", cache.Count },
                    { "bytes", cache.Bytes },
                    { "limitBytes", Adk360.Platform.XsdkGpu.ResourceCacheBytes },
                });
            }
#endif
#if !SILVERDASH_PC
            // The host's own count: the C heap (Skia, fonts, the runtime's own structures), its large blocks, which
            // are mapped apart from it, and the collector's heap.
            try
            {
                long[] host = new long[6];
                if (xsdk_host_memory(host, host.Length) >= 6)
                {
                    result.Add("host", new JsonObject
                    {
                        { "cHeapBytes", host[0] }, { "cHeapUsedBytes", host[1] }, { "cHeapFreeBytes", host[2] },
                        { "gcHeapBytes", host[3] }, { "gcUsedBytes", host[4] }, { "cHeapMappedBytes", host[5] },
                    });
                }
            }
            catch (EntryPointNotFoundException)
            {
                // A host older than the function.
            }
#endif
            using (NativeBuffer stats = new NativeBuffer(104))
            {
                stats.SetU32(0, 104);
                int status = Kernel.MmQueryStatistics(stats.Address);
                result.Add("kernelStatus", status);
                if (status == 0)
                {
                    result.Add("totalPhysicalBytes", (long)stats.U32(4) * PageSize);
                    result.Add("kernelBytes", (long)stats.U32(8) * PageSize);
                    result.Add("title", Section(stats, 12));
                    result.Add("system", Section(stats, 56));
                }
            }
            return result;
        }

#if !SILVERDASH_PC
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern int xsdk_host_memory(long[] values, int count);

        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern int xsdk_host_alloc_owners();

        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern int xsdk_host_large_objects(byte[] text, int size, int reset);
#endif

        private static JsonObject Section(NativeBuffer stats, int o)
        {
            return new JsonObject
            {
                { "availableBytes", (long)stats.U32(o) * PageSize },
                { "virtualBytes", (long)stats.U32(o + 4) },
                { "reservedVirtualBytes", (long)stats.U32(o + 8) },
                { "physicalBytes", (long)stats.U32(o + 12) * PageSize },
                { "poolBytes", (long)stats.U32(o + 16) * PageSize },
                { "stackBytes", (long)stats.U32(o + 20) * PageSize },
                { "imageBytes", (long)stats.U32(o + 24) * PageSize },
                { "heapBytes", (long)stats.U32(o + 28) * PageSize },
                { "virtualPageBytes", (long)stats.U32(o + 32) * PageSize },
                { "pageTableBytes", (long)stats.U32(o + 36) * PageSize },
                { "cacheBytes", (long)stats.U32(o + 40) * PageSize },
            };
        }
    }
}

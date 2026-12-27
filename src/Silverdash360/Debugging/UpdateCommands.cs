// Updates (Services/UpdateService.cs) from the debug channel, on the console and on a PC: a check, as if this build
// were another version and against a release kept elsewhere; a download checked as an update's is; and installing a
// release's zip from the drives.
using System;
using System.Threading;
using Silverdash360.Core;
using Silverdash360.Modules;
using Silverdash360.Services;
using Silverdash360.Services.Files;

namespace Silverdash360.Debugging
{
    public sealed class UpdateCommands : IDebugCommands
    {
        private readonly DashboardContext context;

        public UpdateCommands(DashboardContext context)
        {
            this.context = context;
        }

        private XboxFileSystem Files { get { return context.Ftp.Files; } }

        public void Register(DebugCommandSet commands)
        {
            commands.Add("update.check", "[asIfVersion] [releaseUrl]", "Looks for an update as if this build were the version given, and offers it; releaseUrl, an answer of GitHub's releases/latest kept elsewhere, is read in place of GitHub's from then on (off goes back to GitHub).", UpdateCheck);
            commands.Add("update.verify", "", "Downloads the latest release and checks it against its size and SHA-256, without installing it.", UpdateVerify);
            commands.Add("update.install", "<zipPath>", "Installs a release zip on this machine's drives (the console's, or a PC's), as an update would, and starts it.", UpdateInstall);
        }

        // The check as the hub's, against the version given, waiting for its
        // answer; a release found is offered.
        private object UpdateCheck(DebugRequest request)
        {
            Version than = request.Args.Count > 0 ? new Version(request.Args[0]) : UpdateService.Current;
            if (request.Args.Count > 1)
            {
                UpdateService.Source = request.Args[1] == "off" ? UpdateService.LatestUrl : request.Args[1];
            }
            JsonObject result = new JsonObject { { "asIf", than.ToString() } };
            bool done = false;
            UiThread.Invoke(() =>
            {
                context.Updates.Check(than, false, delegate(UpdateService.Release release, string why)
                {
                    if (release != null)
                    {
                        result.Add("found", release.Tag);
                        result.Add("zip", release.ZipUrl);
                        result.Add("size", release.ZipSize);
                        result.Add("sha256", release.ZipSha256);
                        result.Add("certificateUnchecked", release.CertificateUnchecked);
                        context.Updates.Offered = release;
                        context.OpenUpdate();
                    }
                    else
                    {
                        result.Add("none", why);
                    }
                    done = true;
                });
                return 0;
            });
            int start = Environment.TickCount;
            while (!done && Environment.TickCount - start < 30000)
            {
                Thread.Sleep(50);
            }
            return result;
        }

        // Downloads the latest release's zip and checks it, as an update
        // would, without installing it.
        private object UpdateVerify(DebugRequest request)
        {
            JsonObject result = new JsonObject();
            bool done = false;
            int start = Environment.TickCount;
            UiThread.Invoke(() =>
            {
                context.Updates.Check(new Version(0, 0), true, delegate(UpdateService.Release release, string why)
                {
                    if (release == null)
                    {
                        result.Add("none", why);
                        done = true;
                        return;
                    }
                    result.Add("release", release.Tag);
                    context.Updates.Verify(release, delegate(long bytes, string problem)
                    {
                        result.Add("bytes", bytes);
                        result.Add("problem", problem);
                        result.Add("ms", Environment.TickCount - start);
                        done = true;
                    });
                });
                return 0;
            });
            while (!done && Environment.TickCount - start < 300000)
            {
                Thread.Sleep(50);
            }
            return result;
        }

        // Installs a zip from the console's drives as an update would; the
        // dashboard starts the result, ending this run. What happens goes to
        // the log.
        private object UpdateInstall(DebugRequest request)
        {
            string path = XboxFileSystem.Combine("/", request.Arg(0, "zipPath", true));
            FileEntry entry = Files.Stat(path);
            if (entry == null)
            {
                throw new System.IO.FileNotFoundException(path);
            }
            UpdateService.Release release = new UpdateService.Release
            {
                Version = UpdateService.Current, Tag = "test", Name = "the test build", ZipSize = entry.Size,
            };
            UiThread.Invoke(() =>
            {
                context.Updates.InstallZip(release, path,
                                           (text, fraction) => Log.Write("Update: {0}", text),
                                           problem => Log.Write("Update failed: {0}", problem));
                return 0;
            });
            return new JsonObject { { "installing", path }, { "bytes", entry.Size } };
        }
    }
}

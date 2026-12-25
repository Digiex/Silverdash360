using System;
using System.IO;
using Silverdash360.Services.Install;
using Silverlight360;

namespace Silverdash360.Debugging
{
    /// <summary>The game package's writer tried out on files, with nothing of a console's needed.</summary>
    public sealed class InstallCommands : IDebugCommands
    {
        public void Register(DebugCommandSet commands)
        {
            commands.Add("install.image", "<image> <folder> [name]",
                         "Writes a file holding a game disc's volume as a content package into a folder of the machine " +
                         "this runs on: the header file, named as the package would be, and its folder of data files. " +
                         "Says what the volume and the package hold.", Image);
        }

        private static object Image(DebugRequest request)
        {
            string image = request.Arg(0, "");
            string folder = request.Arg(1, "");
            if (image.Length == 0 || folder.Length == 0)
            {
                throw new ArgumentException("install.image <image> <folder> [name]");
            }
            using (IDiscReader disc = new StreamDiscReader(new FileStream(image, FileMode.Open, FileAccess.Read)))
            {
                GdfVolume volume = GdfVolume.Open(disc);
                GdfEntry executable = volume.Find("default.xex");
                if (executable == null)
                {
                    throw new InvalidDataException("No default.xex in the volume.");
                }
                GameInfo game = GameInfo.Read(disc, executable);
                string name = GamePackage.FileName(game);
                Directory.CreateDirectory(folder);
                SvodWriter.Result written = SvodWriter.Write(disc, volume, new StreamInstallFolder(Path.Combine(folder, name + GamePackage.DataFolderSuffix)), null, null);
                File.WriteAllBytes(Path.Combine(folder, name), GamePackage.Header(game, written, request.Arg(2, "Game"), null));
                return new JsonObject
                {
                    { "header", name },
                    { "titleId", game.TitleId.ToString("X8") },
                    { "entries", volume.Entries.Count },
                    { "firstSector", volume.FirstSector },
                    { "endSector", volume.EndSector },
                    { "startBlock", written.StartBlock },
                    { "dataBlocks", written.DataBlocks },
                    { "files", written.Files },
                    { "size", written.Size },
                };
            }
        }
    }
}

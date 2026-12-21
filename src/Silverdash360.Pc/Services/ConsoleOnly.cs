using System;
using System.Collections.Generic;
using Silverdash360.Model;
using Silverdash360.Services.Files;
using Silverdash360.Services.Media;

// What the console has and a PC doesn't, with nothing in it: its content packages and its disc drive. And where
// Silverdash360 runs from. The console's are in Silverdash360\Services, in files of their classes' names.
namespace Silverdash360.Services
{
    /// <summary>Where the library's packages come from.</summary>
    public interface IContentSource
    {
        List<ContentItem> Enumerate(ulong xuid, Action<int> found, Action pace);
        List<ContentItem> Enumerate(ulong xuid, Action<int> found, Action pace, out bool complete);
        List<ContentItem> EnumerateTitle(ulong xuid, uint titleId);
        List<ContentItem> EnumerateType(ulong xuid, uint contentType, uint titleId);
        ContentMetadata ReadMetadata(ContentItem item, bool thumbnails);
        bool HoldsApp(ContentItem item);
        void LookInside(ContentItem item);
    }

    /// <summary>A PC has no content packages: its games and apps are all ExecutableScanner's.</summary>
    public sealed class XamContentSource : IContentSource
    {
        public List<ContentItem> Enumerate(ulong xuid, Action<int> found, Action pace) { return new List<ContentItem>(); }

        public List<ContentItem> Enumerate(ulong xuid, Action<int> found, Action pace, out bool complete)
        {
            complete = true;
            return new List<ContentItem>();
        }

        public List<ContentItem> EnumerateTitle(ulong xuid, uint titleId) { return new List<ContentItem>(); }
        public List<ContentItem> EnumerateType(ulong xuid, uint contentType, uint titleId) { return new List<ContentItem>(); }
        public ContentMetadata ReadMetadata(ContentItem item, bool thumbnails) { return null; }
        public bool HoldsApp(ContentItem item) { return false; }
        public void LookInside(ContentItem item) { }
    }

    /// <summary>The console's disc drive: a PC's isn't used, so there's never a disc.</summary>
    public sealed class DiscService
    {
        public DiscService(XboxFileSystem files, MediaService media) { }

        public DiscKind Kind { get { return DiscKind.None; } }
        public uint TitleId { get { return 0; } }
        public bool IsTrayOpen { get { return false; } }
        public bool Paused { get; set; }
        public bool IsReady { get { return true; } }

        public event EventHandler Changed;

        public void Start() { }
        public void ToggleTray() { }
        public TitleEntry AsTitle(Library library) { return null; }
    }

    /// <summary>The folder Silverdash360 runs from.</summary>
    public static class AppFolder
    {
        /// <summary>The console's folder for an update; not used on a PC.</summary>
        public const string StagingFolder = "_update";

        public const string DrivePrefix = "";

        public static string DevicePath()
        {
            return AppContext.BaseDirectory.TrimEnd('\\');
        }

        public static string Path(XboxFileSystem files)
        {
            return files.PathOf(DevicePath());
        }

        public static string KeptIn(XboxFileSystem files)
        {
            return Path(files);
        }
    }
}

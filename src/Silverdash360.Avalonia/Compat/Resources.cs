// Application.GetResourceStream as UpdateService uses it: a file from inside a zip.
using System;
using System.IO;
using System.IO.Compression;

namespace System.Windows.Resources
{
    public class StreamResourceInfo
    {
        public StreamResourceInfo(Stream stream, string contentType)
        {
            Stream = stream;
            ContentType = contentType;
        }

        public Stream Stream { get; }
        public string ContentType { get; }
    }
}

namespace System.Windows
{
    using System.Windows.Resources;

    public static class Application
    {
        /// <summary>A file in a zip, by its path in it; null when the zip hasn't it.</summary>
        public static StreamResourceInfo GetResourceStream(StreamResourceInfo zip, Uri uri)
        {
            zip.Stream.Position = 0;
            using ZipArchive archive = new ZipArchive(zip.Stream, ZipArchiveMode.Read, true);
            string name = uri.OriginalString.TrimStart('/').Replace('\\', '/');
            ZipArchiveEntry entry = archive.GetEntry(name);
            if (entry == null)
            {
                return null;
            }
            MemoryStream bytes = new MemoryStream();
            using (Stream stream = entry.Open())
            {
                stream.CopyTo(bytes);
            }
            bytes.Position = 0;
            return new StreamResourceInfo(bytes, null);
        }
    }
}

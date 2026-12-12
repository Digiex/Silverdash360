// A Stream over a KernelFile, so .NET's readers and writers (HttpsClient's downloads, ZipArchive, SharpCompress) reach a
// file on any drive by its tree path ("/Usb0/Apps/..."), which System.IO's own paths can't name. Reads and writes go
// through one pinned block at the stream's position.
using System;
using System.IO;
using Silverdash360.Services.Files;
using Silverlight360;

namespace Silverdash360.Services.Store
{
    public sealed class KernelStream : Stream
    {
        private const int BlockSize = 64 * 1024;

        private readonly KernelFile file;
        private readonly NativeBuffer block = new NativeBuffer(BlockSize);
        private readonly bool writing;
        private long length, position;
        private bool disposed;

        private KernelStream(KernelFile file, long length, bool writing)
        {
            this.file = file;
            this.length = length;
            this.writing = writing;
        }

        /// <summary>A file to read, by its tree path.</summary>
        public static KernelStream OpenRead(XboxFileSystem files, string path)
        {
            FileEntry entry = files.Stat(path);
            if (entry == null || entry.IsDirectory)
            {
                throw new FileNotFoundException(path);
            }
            return new KernelStream(files.OpenRead(path), entry.Size, false);
        }

        /// <summary>A new file (or one emptied), by its tree path.</summary>
        public static KernelStream Create(XboxFileSystem files, string path)
        {
            return new KernelStream(files.OpenWrite(path), 0, true);
        }

        public override bool CanRead { get { return !writing; } }
        public override bool CanSeek { get { return true; } }
        public override bool CanWrite { get { return writing; } }
        public override long Length { get { return length; } }

        public override long Position
        {
            get { return position; }
            set { position = value; }
        }

        public override int Read(byte[] buffer, int offset, int count)
        {
            int done = 0;
            while (count > 0 && position < length)
            {
                int want = (int)Math.Min(Math.Min(count, BlockSize), length - position);
                int got = file.Read(block, want, position);
                if (got <= 0)
                {
                    break;
                }
                Buffer.BlockCopy(block.Bytes, 0, buffer, offset, got);
                position += got;
                offset += got;
                count -= got;
                done += got;
            }
            return done;
        }

        public override void Write(byte[] buffer, int offset, int count)
        {
            while (count > 0)
            {
                int n = Math.Min(count, BlockSize);
                Buffer.BlockCopy(buffer, offset, block.Bytes, 0, n);
                file.Write(block, n, position);
                position += n;
                offset += n;
                count -= n;
                length = Math.Max(length, position);
            }
        }

        public override long Seek(long offset, SeekOrigin origin)
        {
            position = origin == SeekOrigin.Begin ? offset : origin == SeekOrigin.Current ? position + offset : length + offset;
            return position;
        }

        public override void SetLength(long value)
        {
            throw new NotSupportedException();
        }

        public override void Flush()
        {
        }

        protected override void Dispose(bool disposing)
        {
            // A BufferedStream over it disposes it too.
            if (disposing && !disposed)
            {
                disposed = true;
                file.Dispose();
                block.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}

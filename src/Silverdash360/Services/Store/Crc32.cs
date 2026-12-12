// CRC-32 (IEEE 802.3, as zip and 7z store it per file) of the bytes written through it, for checking what's unpacked:
// SharpCompress's readers don't check it themselves. Written as it goes to the stream under it.
using System;
using System.IO;

namespace Silverdash360.Services.Store
{
    public sealed class Crc32Stream : Stream
    {
        private static readonly uint[] Table = MakeTable();
        private readonly Stream inner;
        private uint crc = 0xFFFFFFFF;

        public Crc32Stream(Stream inner)
        {
            this.inner = inner;
        }

        /// <summary>The CRC of what's been written so far.</summary>
        public uint Value
        {
            get { return ~crc; }
        }

        private static uint[] MakeTable()
        {
            uint[] table = new uint[256];
            for (uint n = 0; n < 256; n++)
            {
                uint c = n;
                for (int k = 0; k < 8; k++)
                {
                    c = (c & 1) != 0 ? 0xEDB88320 ^ (c >> 1) : c >> 1;
                }
                table[n] = c;
            }
            return table;
        }

        public override void Write(byte[] buffer, int offset, int count)
        {
            uint c = crc;
            uint[] table = Table;
            int end = offset + count;
            for (int i = offset; i < end; i++)
            {
                c = table[(c ^ buffer[i]) & 0xFF] ^ (c >> 8);
            }
            crc = c;
            inner.Write(buffer, offset, count);
        }

        public override bool CanRead { get { return false; } }
        public override bool CanSeek { get { return false; } }
        public override bool CanWrite { get { return true; } }
        public override long Length { get { throw new NotSupportedException(); } }
        public override long Position { get { throw new NotSupportedException(); } set { throw new NotSupportedException(); } }
        public override void Flush() { inner.Flush(); }
        public override int Read(byte[] buffer, int offset, int count) { throw new NotSupportedException(); }
        public override long Seek(long offset, SeekOrigin origin) { throw new NotSupportedException(); }
        public override void SetLength(long value) { throw new NotSupportedException(); }
    }
}

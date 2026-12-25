using System;
using System.IO;
using System.Text;
using Silverlight360;

namespace Silverdash360.Services.Install
{
    /// <summary>What a game's executable says of itself: the title, its disc and its version.</summary>
    public sealed class GameInfo
    {
        public uint MediaId;
        public uint Version;
        public uint BaseVersion;
        public uint TitleId;
        public byte Platform;
        public byte ExecutableType;
        public byte DiscNumber;
        public byte DiscCount;

        private const uint Magic = 0x58455832; // "XEX2"
        private const uint ExecutionInfoKey = 0x00040006;
        private const int MaxHeaders = 0x10000;

        /// <summary>
        /// Reads it from the executable at a file of the volume: its headers start with the mark, the headers'
        /// size at 8 and a count at 0x14 of pairs of a key and a place; the one keyed 0x40006 is at the place of
        /// these fields. Throws InvalidDataException for a file that isn't one.
        /// </summary>
        public static GameInfo Read(IDiscReader disc, GdfEntry executable)
        {
            long file = executable.Sector * GdfVolume.Sector;
            using (NativeBuffer buffer = new NativeBuffer(MaxHeaders))
            {
                int want = (int)Math.Min(MaxHeaders, (executable.Size + GdfVolume.Sector - 1) / GdfVolume.Sector * GdfVolume.Sector);
                int read = disc.Read(buffer, 0, want, file);
                if (read < 0x18 || buffer.U32(0) != Magic)
                {
                    throw new InvalidDataException(Core.Strings.Get("Install.NotAGameDisc"));
                }
                uint count = buffer.U32(0x14);
                for (int i = 0; i < count && 0x20 + i * 8 <= read; i++)
                {
                    if (buffer.U32(0x18 + i * 8) != ExecutionInfoKey)
                    {
                        continue;
                    }
                    int at = (int)buffer.U32(0x1C + i * 8);
                    if (at < 0 || at + 0x14 > read)
                    {
                        break;
                    }
                    return new GameInfo
                    {
                        MediaId = buffer.U32(at),
                        Version = buffer.U32(at + 4),
                        BaseVersion = buffer.U32(at + 8),
                        TitleId = buffer.U32(at + 12),
                        Platform = buffer.U8(at + 16),
                        ExecutableType = buffer.U8(at + 17),
                        DiscNumber = buffer.U8(at + 18),
                        DiscCount = buffer.U8(at + 19),
                    };
                }
            }
            throw new InvalidDataException(Core.Strings.Get("Install.NotAGameDisc"));
        }
    }

    /// <summary>
    /// The header file of a game's content package, as a Games on Demand title has it: 0xB000 bytes beside the folder
    /// of data files (the header's name and ".data"). It says what the package is (content type 0x7000, the title,
    /// the disc and version), how the data files hold the volume (SvodWriter), and what to show for it: a name and
    /// two pictures, PNGs of 16 KB at most. The header's own hash covers it from the content type on.
    /// </summary>
    public static class GamePackage
    {
        public const uint ContentType = 0x00007000;
        public const int HeaderSize = 0xB000;
        public const int MaxPicture = 0x4000;
        public const string DataFolderSuffix = ".data";

        private const int LicencesAt = 0x22C;
        private const int HeaderHashAt = 0x32C;
        private const int HashedFrom = 0x344;
        private const int NameChars = 0x40;

        /// <summary>
        /// The package's file name, the same for a disc every time: twenty hex digits made from the title, the
        /// disc's ID and its number.
        /// </summary>
        public static string FileName(GameInfo game)
        {
            using (NativeBuffer key = new NativeBuffer(12))
            using (NativeBuffer hash = new NativeBuffer(SvodWriter.HashSize))
            {
                key.SetU32(0, game.TitleId);
                key.SetU32(4, game.MediaId);
                key.SetU32(8, game.DiscNumber);
                Sha1.Hash(key, 0, 12, hash, 0);
                StringBuilder name = new StringBuilder();
                for (int i = 0; i < 10; i++)
                {
                    name.Append(hash.Bytes[i].ToString("X2"));
                }
                return name.ToString();
            }
        }

        /// <summary>The folder of a drive's content a title's packages of this kind are in.</summary>
        public static string Folder(uint titleId)
        {
            return "Content/0000000000000000/" + titleId.ToString("X8") + "/" + ContentType.ToString("X8");
        }

        /// <summary>The header's bytes. picture may be null, and is left out when it's too large.</summary>
        public static byte[] Header(GameInfo game, SvodWriter.Result data, string name, byte[] picture)
        {
            using (NativeBuffer header = new NativeBuffer(HeaderSize))
            {
                byte[] b = header.Bytes;
                Encoding.ASCII.GetBytes("LIVE", 0, 4, b, 0);
                // One licence, for anyone.
                for (int i = 0; i < 8; i++)
                {
                    b[LicencesAt + i] = 0xFF;
                }
                header.SetU32(0x340, 0xAD0E);
                header.SetU32(0x344, ContentType);
                header.SetU32(0x348, 2);
                header.SetU32(0x354, game.MediaId);
                header.SetU32(0x358, game.Version);
                header.SetU32(0x35C, game.BaseVersion);
                header.SetU32(0x360, game.TitleId);
                b[0x364] = game.Platform;
                b[0x365] = game.ExecutableType;
                b[0x366] = game.DiscNumber == 0 ? (byte)1 : game.DiscNumber;
                b[0x367] = game.DiscCount == 0 ? (byte)1 : game.DiscCount;

                // How the data files hold the volume: this description's size, three settings for reading it (blocks
                // kept in memory, and the reading thread's processor and priority), the first hash, a flag for the
                // layout that starts at the descriptor's block, the data blocks (big-endian) and the volume's block
                // they start at (little-endian).
                const int volume = 0x379;
                b[volume] = 0x24;
                b[volume + 1] = 5;
                b[volume + 2] = 5;
                b[volume + 3] = 0x11;
                Buffer.BlockCopy(data.RootHash, 0, b, volume + 4, SvodWriter.HashSize);
                b[volume + 0x18] = 0x40;
                b[volume + 0x19] = (byte)(data.DataBlocks >> 16);
                b[volume + 0x1A] = (byte)(data.DataBlocks >> 8);
                b[volume + 0x1B] = (byte)data.DataBlocks;
                b[volume + 0x1C] = (byte)data.StartBlock;
                b[volume + 0x1D] = (byte)(data.StartBlock >> 8);
                b[volume + 0x1E] = (byte)(data.StartBlock >> 16);
                header.SetU32(0x39D, (uint)data.Files);
                header.SetU64(0x3A1, (ulong)data.Size);
                // The kind of description above.
                header.SetU32(0x3A9, 1);

                SetName(b, 0x411, name);
                SetName(b, 0x1691, name);
                if (picture != null && picture.Length <= MaxPicture)
                {
                    header.SetU32(0x1712, (uint)picture.Length);
                    header.SetU32(0x1716, (uint)picture.Length);
                    Buffer.BlockCopy(picture, 0, b, 0x171A, picture.Length);
                    Buffer.BlockCopy(picture, 0, b, 0x171A + MaxPicture, picture.Length);
                }
                Sha1.Hash(header, HashedFrom, HeaderSize - HashedFrom, header, HeaderHashAt);
                return header.Slice(0, HeaderSize);
            }
        }

        private static void SetName(byte[] header, int at, string name)
        {
            string text = name ?? "";
            if (text.Length > NameChars - 1)
            {
                text = text.Substring(0, NameChars - 1);
            }
            Encoding.BigEndianUnicode.GetBytes(text, 0, text.Length, header, at);
        }
    }
}

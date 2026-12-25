using System;
using System.IO;
using Silverlight360;

namespace Silverdash360.Services.Install
{
    /// <summary>
    /// Writes a game disc's volume as the data files of a content package, the form the console keeps installed
    /// games and Games on Demand in and reads back as a disc.
    ///
    /// The volume goes in blocks of 4096 bytes. The first block stored is the one with the volume's descriptor (the
    /// disc's sector 32); the rest are the blocks from the first one a file uses to the last, so the unused start of
    /// the disc isn't kept. Each block has a SHA-1 hash, checked when the game reads it:
    ///   - a hash block before each 204 data blocks holds their hashes;
    ///   - each data file holds 203 such groups after one more block with the hashes of the groups' hash blocks,
    ///     and, at 0xFDC in it, the hash of the next file's first block;
    ///   - the hash of the first file's first block goes into the package's header.
    /// A data file is 170 MB at most (41616 blocks), named Data0000 on, and a package has at most 56 of them.
    /// The data is written through once, front to back; the files' first blocks are written last, back to front,
    /// since each needs the hash of the next.
    /// </summary>
    public static class SvodWriter
    {
        public const int Block = 0x1000;
        public const int HashSize = 20;
        public const int GroupBlocks = 0xCC;
        public const int GroupsPerFile = 0xCB;
        public const int FileDataBlocks = GroupBlocks * GroupsPerFile;
        public const int MaxFiles = 0x38;
        // The block the descriptor is in, and the first block the data may start at.
        public const long DescriptorBlock = 0x10;
        public const long LowestStartBlock = 0x11;
        private const int NextFileHashAt = GroupsPerFile * HashSize;

        public sealed class Result
        {
            /// <summary>The hash of the first file's first block.</summary>
            public byte[] RootHash;
            /// <summary>The data blocks after the descriptor's.</summary>
            public uint DataBlocks;
            /// <summary>The volume's block the data blocks start at.</summary>
            public uint StartBlock;
            public int Files;
            /// <summary>The bytes of all the data files.</summary>
            public long Size;
        }

        public static string FileName(int index)
        {
            return "Data" + index.ToString("0000");
        }

        /// <summary>The data files a volume takes and their size, before anything is written; Result's hash is null.</summary>
        public static Result Plan(GdfVolume volume)
        {
            long start = volume.FirstSector * GdfVolume.Sector / Block;
            long end = (volume.EndSector * GdfVolume.Sector + Block - 1) / Block;
            if (start < LowestStartBlock || end <= start)
            {
                throw new InvalidDataException(Core.Strings.Get("Install.DamagedDisc"));
            }
            long stored = end - start + 1;
            long files = (stored + FileDataBlocks - 1) / FileDataBlocks;
            if (files > MaxFiles)
            {
                throw new InvalidDataException(Core.Strings.Get("Install.TooLarge"));
            }
            long groups = (stored + GroupBlocks - 1) / GroupBlocks;
            return new Result
            {
                DataBlocks = (uint)(end - start),
                StartBlock = (uint)start,
                Files = (int)files,
                Size = (stored + groups + files) * Block,
            };
        }

        /// <summary>
        /// Writes the data files into a folder. progress is told the bytes of the volume read so far; cancelled is
        /// asked between groups, and a yes throws OperationCanceledException.
        /// </summary>
        public static Result Write(IDiscReader disc, GdfVolume volume, IInstallFolder folder, Action<long> progress, Func<bool> cancelled)
        {
            Result result = Plan(volume);
            long stored = (long)result.DataBlocks + 1;
            using (NativeBuffer group = new NativeBuffer((GroupBlocks + 1) * Block))
            using (NativeBuffer firsts = new NativeBuffer(result.Files * Block))
            {
                long block = 0;
                long end = volume.EndSector * GdfVolume.Sector;
                for (int index = 0; index < result.Files; index++)
                {
                    using (IInstallFile file = folder.Create(FileName(index)))
                    {
                        for (int g = 0; g < GroupsPerFile && block < stored; g++)
                        {
                            if (cancelled != null && cancelled())
                            {
                                throw new OperationCanceledException();
                            }
                            int count = (int)Math.Min(GroupBlocks, stored - block);
                            Fill(disc, result.StartBlock, block, count, group, end);
                            Array.Clear(group.Bytes, 0, Block);
                            for (int i = 0; i < count; i++)
                            {
                                Sha1.Hash(group, (i + 1) * Block, Block, group, i * HashSize);
                            }
                            Sha1.Hash(group, 0, Block, firsts, index * Block + g * HashSize);
                            file.Write(group, 0, (count + 1) * Block, (1 + (long)g * (GroupBlocks + 1)) * Block);
                            block += count;
                            if (progress != null)
                            {
                                progress(block * Block);
                            }
                        }
                    }
                }
                for (int index = result.Files - 1; index >= 0; index--)
                {
                    if (index + 1 < result.Files)
                    {
                        Sha1.Hash(firsts, (index + 1) * Block, Block, firsts, index * Block + NextFileHashAt);
                    }
                    using (IInstallFile file = folder.Open(FileName(index)))
                    {
                        file.Write(firsts, index * Block, Block, 0);
                    }
                }
                using (NativeBuffer root = new NativeBuffer(HashSize))
                {
                    Sha1.Hash(firsts, 0, Block, root, 0);
                    result.RootHash = root.Slice(0, HashSize);
                }
            }
            return result;
        }

        // The stored blocks from one on, read after the group's hash block: the descriptor's block first, then
        // the volume from its start block. Past the last sector a file uses they're zeros.
        private static void Fill(IDiscReader disc, long startBlock, long block, int count, NativeBuffer group, long end)
        {
            int at = Block;
            if (block == 0)
            {
                Read(disc, group, at, Block, DescriptorBlock * Block, end);
                at += Block;
                block++;
                count--;
            }
            if (count > 0)
            {
                Read(disc, group, at, count * Block, (startBlock + block - 1) * Block, end);
            }
        }

        // Everything up to the volume's end has to be read: a disc that stops giving bytes before it isn't
        // written as zeros, which would have good hashes.
        private static void Read(IDiscReader disc, NativeBuffer buffer, int at, int count, long position, long end)
        {
            int read = disc.Read(buffer, at, count, position);
            if (read < Math.Min(count, end - position))
            {
                throw new IOException(Core.Strings.Get("Install.DamagedDisc"));
            }
            if (read < count)
            {
                Array.Clear(buffer.Bytes, at + read, count - read);
            }
        }
    }

    /// <summary>SHA-1, the console's own on the console.</summary>
    public static class Sha1
    {
        public static void Hash(NativeBuffer data, int at, int count, NativeBuffer digest, int digestAt)
        {
#if SILVERDASH_PC
            System.Security.Cryptography.SHA1.HashData(new ReadOnlySpan<byte>(data.Bytes, at, count),
                                                       new Span<byte>(digest.Bytes, digestAt, SvodWriter.HashSize));
#else
            Native.Kernel.XeCryptSha(data[at], (uint)count, 0, 0, 0, 0, digest[digestAt], SvodWriter.HashSize);
#endif
        }
    }
}

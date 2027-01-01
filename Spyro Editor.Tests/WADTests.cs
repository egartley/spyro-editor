using Spyro_Editor.Binary;
using Spyro_Editor.Constants;
using System.IO;
using System.Linq;
using Xunit;

namespace Spyro_Editor.Tests
{
    public class WADTests
    {
        // real, real, empty, zero-size, real, empty x2, real, empty x3, past the end
        private static readonly uint[] TABLE = [
            0x800, 0x100,
            0x1000, 0x200,
            0, 0,
            0x1800, 0,
            0x2000, 0x300,
            0, 0,
            0, 0,
            0x2800, 0x400,
            0, 0,
            0, 0,
            0, 0,
            0x3000, 0x500
        ];

        private static BinaryReader GetReader()
        {
            MemoryStream stream = new MemoryStream();
            BinaryWriter writer = new BinaryWriter(stream);
            foreach (uint value in TABLE)
            {
                writer.Write(value);
            }
            stream.Position = 0;
            return new BinaryReader(stream);
        }

        [Fact]
        public void Read_SkipsEmptyEntriesAndStopsAtThird()
        {
            WAD wad = new WAD(GetReader(), "test.wad", Game.Spyro1);
            Assert.Equal([1, 2, 5, 8], wad.Subfiles.Select(s => (int)s.Id));
            Assert.Equal([0x800u, 0x1000u, 0x2000u, 0x2800u], wad.Subfiles.Select(s => s.Offset));
            Assert.Equal([0x100u, 0x200u, 0x300u, 0x400u], wad.Subfiles.Select(s => s.Size));
        }

        [Fact]
        public void GetSubfileCount_MatchesRead()
        {
            Assert.Equal(4, WAD.GetSubfileCount(GetReader()));
        }
    }
}

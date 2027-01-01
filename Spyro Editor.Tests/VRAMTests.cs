using Spyro_Editor.Binary.Level;
using Spyro_Editor.Constants;
using System.IO;
using System.Linq;
using Xunit;

namespace Spyro_Editor.Tests
{
    public class VRAMTests
    {
        private static VRAM GetVRAM()
        {
            byte[] bytes = [.. Enumerable.Repeat((byte)0xFF, 512 * 512 * 2)];
            bytes[(2 * 512 + 5) * 2] = 0x34;
            bytes[(2 * 512 + 5) * 2 + 1] = 0x12;
            VRAM vram = new VRAM();
            vram.Read(new BinaryReader(new MemoryStream(bytes)), Game.Spyro1);
            return vram;
        }

        [Fact]
        public void GetWord_InRange()
        {
            VRAM vram = GetVRAM();
            Assert.Equal(0x1234, vram.GetWord(5, 2));
            Assert.Equal(0x1234, vram.GetWord(2 * 512 + 5));
            Assert.Equal(0xFFFF, vram.GetWord(511, 511));
        }

        [Theory]
        [InlineData(-1, 0)]
        [InlineData(512, 0)]
        [InlineData(0, -1)]
        [InlineData(0, 512)]
        public void GetWord_OutOfRange(int x, int y)
        {
            Assert.Equal(0, GetVRAM().GetWord(x, y));
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(512 * 512)]
        public void GetWord_IndexOutOfRange(int i)
        {
            Assert.Equal(0, GetVRAM().GetWord(i));
        }
    }
}

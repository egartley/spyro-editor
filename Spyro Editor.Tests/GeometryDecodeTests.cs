using Spyro_Editor.Constants;
using Spyro_Editor.Utils;
using System;
using Xunit;

namespace Spyro_Editor.Tests
{
    public class GeometryDecodeTests
    {
        private static byte[] PackVertex(uint x, uint y, uint z)
        {
            return BitConverter.GetBytes(z | (y << 10) | (x << 21));
        }

        [Fact]
        public void DecodeVertex_FileExample()
        {
            // Spyro 1 entry 11, see ref/41-ground.md
            Assert.Equal([1920, 192, -6016], GeometryDecode.DecodeVertex([0x00, 0x98, 0x07, 0x75], Game.Spyro1, 984, 5530, 192));
        }

        [Theory]
        [InlineData(Game.Spyro1, false, 1003)]
        [InlineData(Game.Spyro2, false, 2006)]
        [InlineData(Game.Spyro3, false, 2006)]
        [InlineData(Game.Spyro2, true, 250)]
        [InlineData(Game.Spyro3, true, 250)]
        public void DecodeVertex_ScalesZ(Game game, bool isQuarterScale, int height)
        {
            Assert.Equal([2037 - 100, height + 50, -(1029 + 200)], GeometryDecode.DecodeVertex(PackVertex(2037, 1029, 1003), game, -100, 200, 50, isQuarterScale));
        }

        [Fact]
        public void DecodeLowPoly_Spyro1()
        {
            byte[] bytes = new byte[8];
            BitConverter.GetBytes((61u << 8) | (34u << 14) | (19u << 20) | (44u << 26)).CopyTo(bytes, 0);
            BitConverter.GetBytes((5u << 8) | (58u << 14) | (37u << 20) | (22u << 26)).CopyTo(bytes, 4);
            Assert.Equal([61, 34, 19, 44, 5, 58, 37, 22], GeometryDecode.DecodeLowPoly(bytes, Game.Spyro1));
        }

        [Theory]
        [InlineData(Game.Spyro2)]
        [InlineData(Game.Spyro3)]
        public void DecodeLowPoly_Spyro2And3(Game game)
        {
            byte[] bytes = new byte[8];
            BitConverter.GetBytes((125u << 3) | (66u << 10) | (51u << 17) | (108u << 24)).CopyTo(bytes, 0);
            BitConverter.GetBytes((69u << 4) | (122u << 11) | (37u << 18) | (86u << 25)).CopyTo(bytes, 4);
            Assert.Equal([125, 66, 51, 108, 69, 122, 37, 86], GeometryDecode.DecodeLowPoly(bytes, game));
        }
    }
}

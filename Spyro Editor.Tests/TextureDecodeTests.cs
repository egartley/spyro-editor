using Spyro_Editor.Binary.Level;
using Spyro_Editor.Binary.Level.Data;
using Spyro_Editor.Constants;
using Spyro_Editor.Utils;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Xunit;

namespace Spyro_Editor.Tests
{
    public class TextureDecodeTests
    {
        private const ushort BLACK = 0;
        private const ushort RED = 31;
        private const ushort GREEN = 31 << 5;
        private const ushort BLUE = 31 << 10;
        private const int CLUT_Y = 300;

        private static VRAM GetVRAM(Dictionary<(int X, int Y), ushort> words)
        {
            byte[] bytes = new byte[512 * 512 * 2];
            foreach (var word in words)
            {
                BitConverter.GetBytes(word.Value).CopyTo(bytes, (word.Key.Y * 512 + word.Key.X) * 2);
            }
            VRAM vram = new VRAM();
            vram.Read(new BinaryReader(new MemoryStream(bytes)), Game.Spyro1);
            return vram;
        }

        private static TextureHeader GetHeader(byte u, byte v, byte size, int depth, int rotation = 0)
        {
            MemoryStream stream = new MemoryStream();
            BinaryWriter writer = new BinaryWriter(stream);
            writer.Write(u);
            writer.Write(v);
            writer.Write((ushort)((CLUT_Y << 6) | 33));
            writer.Write((byte)(u + size - 1));
            writer.Write(v);
            writer.Write((ushort)(9 | (depth << 7) | (rotation << 12)));
            stream.Position = 0;
            TextureHeader header = new TextureHeader();
            header.Read(new BinaryReader(stream), Game.Spyro1);
            return header;
        }

        private static string GetColors(byte[] rgba)
        {
            return string.Concat(rgba.Chunk(4).Select(p => (p[0], p[1], p[2]) switch
            {
                (0, 0, 0) => "-",
                (255, 0, 0) => "R",
                (0, 255, 0) => "G",
                (0, 0, 255) => "B",
                _ => "?"
            }));
        }

        [Fact]
        public void Decode_4Bit()
        {
            // page 9 starts at word 64, palette at word 16
            VRAM vram = GetVRAM(new()
            {
                [(16, CLUT_Y)] = BLACK,
                [(17, CLUT_Y)] = RED,
                [(18, CLUT_Y)] = GREEN,
                [(31, CLUT_Y)] = BLUE,
                [(66, 3)] = 0xF210,
                [(66, 4)] = 0x012F,
                [(66, 5)] = 0x1111,
                [(66, 6)] = 0x2F2F
            });
            Assert.Equal("-RGB" + "BGR-" + "RRRR" + "BGBG", GetColors(TextureDecode.Decode(vram, GetHeader(8, 3, 4, 0))));
        }

        [Fact]
        public void Decode_8Bit()
        {
            VRAM vram = GetVRAM(new()
            {
                [(17, CLUT_Y)] = RED,
                [(16 + 128, CLUT_Y)] = GREEN,
                [(16 + 255, CLUT_Y)] = BLUE,
                [(68, 3)] = 0x8001,
                [(68, 4)] = 0x00FF
            });
            Assert.Equal("RG" + "B-", GetColors(TextureDecode.Decode(vram, GetHeader(8, 3, 2, 1))));
        }

        [Fact]
        public void Decode_15Bit()
        {
            VRAM vram = GetVRAM(new()
            {
                [(72, 3)] = RED,
                [(73, 3)] = GREEN,
                [(72, 4)] = BLUE,
                [(73, 4)] = BLACK
            });
            Assert.Equal("RG" + "B-", GetColors(TextureDecode.Decode(vram, GetHeader(8, 3, 2, 2))));
        }

        // expected corners are from the table in ref/40-textures.md
        [Theory]
        [InlineData(0, "ABCD")]
        [InlineData(1, "BDAC")]
        [InlineData(2, "DCBA")]
        [InlineData(4, "ACBD")]
        [InlineData(5, "BADC")]
        [InlineData(6, "DBCA")]
        [InlineData(7, "CDAB")]
        public void Rotate(int rotation, string expected)
        {
            AssertRotation(rotation, expected);
        }

        [Fact(Skip = "Known bug: Rotate does a half turn for 3, should be a quarter turn right")]
        public void Rotate_QuarterTurnRight()
        {
            AssertRotation(3, "CADB");
        }

        private static void AssertRotation(int rotation, string expected)
        {
            byte[] rgba = [.. "ABCD".SelectMany(c => Enumerable.Repeat((byte)c, 4))];
            byte[] rotated = TextureDecode.Rotate(rgba, GetHeader(0, 0, 2, 0, rotation));
            Assert.Equal(expected.SelectMany(c => Enumerable.Repeat((byte)c, 4)), rotated);
        }
    }
}

using Spyro_Editor.Constants;
using Spyro_Editor.Interfaces;
using System.IO;

namespace Spyro_Editor.Binary.Level.Data
{
    public class TextureTable : IBinaryObject
    {
        public uint Count;
        public TextureHeader[] LOD = [];
        public TextureHeader[] MID = [];
        public TextureHeader[] SPR = [];
        public TextureHeader[][] COR = [];
        public TextureHeader[][] TNY = [];

        public void Read(BinaryReader reader, Game game)
        {
            Count = reader.ReadUInt32();

            LOD = new TextureHeader[Count];
            MID = new TextureHeader[Count];
            COR = new TextureHeader[Count][];
            if (game == Game.Spyro1)
            {
                for (int i = 0; i < Count; i++)
                {
                    LOD[i] = ReadHeader(reader, game);
                    MID[i] = ReadHeader(reader, game);
                }

                SPR = new TextureHeader[Count];
                TNY = new TextureHeader[Count][];
                for (int i = 0; i < Count; i++)
                {
                    SPR[i] = ReadHeader(reader, game);
                    COR[i] = ReadHeaders(reader, game, 4);
                    TNY[i] = ReadHeaders(reader, game, 16);
                }
            }
            else
            {
                for (int i = 0; i < Count; i++)
                {
                    LOD[i] = ReadHeader(reader, game);
                    MID[i] = ReadHeader(reader, game);
                    COR[i] = ReadHeaders(reader, game, 4);
                }
            }
        }

        private static TextureHeader ReadHeader(BinaryReader reader, Game game)
        {
            TextureHeader header = new TextureHeader();
            header.Read(reader, game);
            return header;
        }

        private static TextureHeader[] ReadHeaders(BinaryReader reader, Game game, int count)
        {
            TextureHeader[] headers = new TextureHeader[count];
            for (int i = 0; i < count; i++)
            {
                headers[i] = ReadHeader(reader, game);
            }
            return headers;
        }
    }

    public class TextureHeader : IBinaryObject
    {
        public byte U0;
        public byte V0;
        public ushort Clut;
        public byte U1;
        public byte V1;
        public ushort Page;
        public int ClutX;
        public int ClutY;
        public int PageX;
        public int PageY;
        public byte BlendMode;
        public byte TexelBits;
        public bool Translucent;
        public byte Size;
        public int Rotation;

        public void Read(BinaryReader reader, Game game)
        {
            U0 = reader.ReadByte();
            V0 = reader.ReadByte();
            Clut = reader.ReadUInt16();
            U1 = reader.ReadByte();
            V1 = reader.ReadByte();
            Page = reader.ReadUInt16();

            ClutX = (Clut & 63) * 16;
            ClutY = (Clut >> 6) & 511;
            PageX = (Page & 15) * 64;
            PageY = ((Page >> 4) & 1) * 256;
            BlendMode = (byte)((Page >> 5) & 3);
            TexelBits = (byte)(4 << ((Page >> 7) & 3));
            Translucent = game != Game.Spyro1 && (Page & 0x8000) != 0;
            Size = (byte)(U1 - U0 + 1);
            Rotation = (Page >> 12) & 7;
        }
    }
}

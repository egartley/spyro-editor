using Spyro_Editor.Constants;
using Spyro_Editor.Interfaces;
using Spyro_Editor.Utils;
using System.IO;

namespace Spyro_Editor.Binary.Level.Data
{
    public class Sky : IBinaryObject
    {
        public byte[] ClearColor = [0, 0, 0, 0];
        public SkyPart[] Parts = [];

        public void Read(BinaryReader reader, Game game)
        {
            long startPos = reader.BaseStream.Position;
            for (int i = 0; i < 4; i++)
            {
                ClearColor[i] = reader.ReadByte();
            }
            uint partCount = reader.ReadUInt32();
            Parts = new SkyPart[partCount];
            for (int i = 0; i < partCount; i++)
            {
                uint offset = reader.ReadUInt32();
                long ret = reader.BaseStream.Position;

                reader.BaseStream.Seek(startPos + offset, SeekOrigin.Begin);
                SkyPart part = new SkyPart();
                part.Read(reader, game);
                Parts[i] = part;

                reader.BaseStream.Seek(ret, SeekOrigin.Begin);
            }
        }
    }

    public class SkyPart : IBinaryObject
    {
        public short CenterX;
        public short CenterY;
        public short CenterZ;
        public short OriginX;
        public short OriginY;
        public short OriginZ;
        public short Limit;
        public ushort VertexCount;
        public ushort ColorCount;
        public ushort FaceCount;
        public int[][] Vertices = [];
        public int[][] Colors = [];
        public int[][] Faces = [];

        public void Read(BinaryReader reader, Game game)
        {
            CenterY = (short)-reader.ReadInt16();
            CenterZ = (short)-reader.ReadInt16();
            Limit = reader.ReadInt16();
            CenterX = reader.ReadInt16();
            OriginY = (short)-reader.ReadInt16();
            OriginZ = (short)-reader.ReadInt16();
            ushort countWord = reader.ReadUInt16();
            if (game == Game.Spyro1)
            {
                VertexCount = countWord;
            }
            else
            {
                VertexCount = (ushort)(countWord & 0xFF);
                ColorCount = (ushort)(countWord >> 8);
            }
            OriginX = reader.ReadInt16();

            ushort startsSize = 0;
            if (game == Game.Spyro1)
            {
                FaceCount = reader.ReadUInt16();
                ColorCount = reader.ReadUInt16();
                reader.BaseStream.Seek(4, SeekOrigin.Current); // skip runtime values
            }
            else
            {
                FaceCount = (ushort)(reader.ReadUInt16() / 2); // one item per face
                startsSize = reader.ReadUInt16();
            }

            Vertices = new int[VertexCount][];
            for (int i = 0; i < VertexCount; i++)
            {
                Vertices[i] = GeometryDecode.DecodeVertex(reader.ReadBytes(4), Game.Spyro1, OriginX, OriginY, OriginZ);
            }
            Colors = new int[ColorCount][];
            for (int i = 0; i < ColorCount; i++)
            {
                Colors[i] = [reader.ReadByte(), reader.ReadByte(), reader.ReadByte()];
                reader.BaseStream.Seek(1, SeekOrigin.Current); // skip unused alpha value
            }

            Faces = new int[FaceCount][];
            if (game == Game.Spyro1)
            {
                for (int i = 0; i < FaceCount; i++)
                {
                    uint v = reader.ReadUInt32();
                    uint c = reader.ReadUInt32();
                    Faces[i] = [
                        (int)(v >> 22), (int)((v >> 12) & 0xFF), (int)((v >> 2) & 0xFF),
                        (int)(c >> 22), (int)((c >> 12) & 0xFF), (int)((c >> 2) & 0xFF)
                    ];
                }
            }
            else
            {
                uint[] starts = new uint[startsSize / 4];
                for (int i = 0; i < (startsSize / 4); i++)
                {
                    starts[i] = reader.ReadUInt32();
                }

                int face = 0;
                foreach (uint start in starts)
                {
                    ushort item = reader.ReadUInt16();
                    int[] last = [
                        item >> 8, item & 0xFF, (int)(start >> 24),
                    (int)((start >> 17) & 127), (int)((start >> 10) & 127), (int)((start >> 3) & 127)
                    ];
                    Faces[face++] = last;

                    uint extraCount = start & 7;
                    for (int i = 0; i < extraCount; i++)
                    {
                        item = reader.ReadUInt16();
                        int vertex = item & 0xFF;
                        int color = (item >> 8) & 127;
                        last = (item & 0x8000) != 0
                            ? [last[1], last[2], vertex, last[4], last[5], color]
                            : [last[2], last[1], vertex, last[5], last[4], color];
                        Faces[face++] = last;
                    }
                }
            }
        }
    }
}

using Spyro_Editor.Constants;
using Spyro_Editor.Interfaces;
using Spyro_Editor.Utils;
using System.IO;

namespace Spyro_Editor.Binary.Level.Data
{
    public class Ground : IBinaryObject
    {
        public Part[] Parts = [];
        public MovingPart[] MovingParts = [];

        public void Read(BinaryReader reader, Game game)
        {
            long startPos = reader.BaseStream.Position;

            if (game != Game.Spyro1)
            {
                uint movingPartsSize = reader.ReadUInt32();
                uint movingPartCount = (movingPartsSize - 4) / 28;
                MovingParts = new MovingPart[movingPartCount];
                for (int i = 0; i < movingPartCount; i++)
                {
                    MovingPart part = new MovingPart();
                    part.Read(reader, game);
                    MovingParts[i] = part;
                }
            }

            uint partCount = reader.ReadUInt32();
            long[] partOffsets = new long[partCount];
            for (int i = 0; i < partCount; i++)
            {
                uint offset = reader.ReadUInt32();
                partOffsets[i] = startPos + offset;
            }

            Parts = new Part[partCount];
            for (int i = 0; i < partCount; i++)
            {
                reader.BaseStream.Seek(partOffsets[i], SeekOrigin.Begin);
                Part part = new Part();
                part.Read(reader, game);
                Parts[i] = part;
            }
        }
    }

    public class Part : IBinaryObject
    {
        public short CenterX;
        public short CenterY;
        public short CenterZ;
        public ushort RadiusFlags;
        public short OriginX;
        public short OriginY;
        public short OriginZ;
        public ushort FirstFace;
        public byte LowVertexCount;
        public byte LowColorCount;
        public byte LowPolyCount;
        public byte Options;
        public byte HighVertexCount;
        public byte HighColorCount;
        public byte HighPolyCount;
        public byte LowWords;
        public byte[] Animations = [];
        public int[][] LowVertices = [];
        public int[][] HighVertices = [];
        public byte[][] LowColors = [];
        public byte[][] HighColors = [];
        public int[][] LowPolys = [];
        public HighPolygon[] HighPolys = [];

        public void Read(BinaryReader reader, Game game)
        {
            CenterY = reader.ReadInt16();
            CenterX = reader.ReadInt16();
            RadiusFlags = reader.ReadUInt16();
            CenterZ = reader.ReadInt16();
            OriginY = reader.ReadInt16();
            OriginX = reader.ReadInt16();
            FirstFace = reader.ReadUInt16();
            OriginZ = reader.ReadInt16();
            LowVertexCount = reader.ReadByte();
            LowColorCount = reader.ReadByte();
            LowPolyCount = reader.ReadByte();
            Options = reader.ReadByte();
            HighVertexCount = reader.ReadByte();
            HighColorCount = reader.ReadByte();
            HighPolyCount = reader.ReadByte();
            LowWords = reader.ReadByte();
            Animations = reader.ReadBytes(4);

            LowVertices = new int[LowVertexCount][];
            for (int i = 0; i < LowVertexCount; i++)
            {
                byte[] bytes = reader.ReadBytes(4);
                LowVertices[i] = GeometryDecode.DecodeVertex(bytes, game, OriginX, OriginY, OriginZ);
            }

            LowColors = new byte[LowColorCount][];
            for (int i = 0; i < LowColorCount; i++)
            {
                LowColors[i] = reader.ReadBytes(4);
            }

            LowPolys = new int[LowPolyCount][];
            for (int i = 0; i < LowPolyCount; i++)
            {
                byte[] bytes = reader.ReadBytes(8);
                LowPolys[i] = GeometryDecode.DecodeLowPoly(bytes, game);
            }

            bool isQuarterScale = game != Game.Spyro1 && (RadiusFlags & 0x1000) != 0;
            HighVertices = new int[HighVertexCount][];
            for (int i = 0; i < HighVertexCount; i++)
            {
                byte[] bytes = reader.ReadBytes(4);
                HighVertices[i] = GeometryDecode.DecodeVertex(bytes, game, OriginX, OriginY, OriginZ, isQuarterScale);
            }

            HighColors = new byte[HighColorCount][];
            for (int i = 0; i < HighColorCount; i++)
            {
                HighColors[i] = reader.ReadBytes(4);
            }

            // colors used for blending between lod and fully textured (basically an approx of the texture)
            reader.BaseStream.Seek(HighColorCount * 4, SeekOrigin.Current);

            HighPolys = new HighPolygon[HighPolyCount];
            for (int i = 0; i < HighPolyCount; i++)
            {
                HighPolygon p = new HighPolygon();
                p.Read(reader, game);
                HighPolys[i] = p;
            }
        }
    }

    public class MovingPart : IBinaryObject
    {
        public short PartIndex;
        public short GroupIndex;
        public int[] Origin = [];
        public int[] Center = [];

        public void Read(BinaryReader reader, Game game)
        {
            PartIndex = reader.ReadInt16();
            GroupIndex = reader.ReadInt16();
            Origin = [reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32()];
            Center = [reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32()];
        }
    }

    public class HighPolygon : IBinaryObject
    {
        public byte[] Vertex = [];
        public byte[] Color = [];
        public byte TextureIndex;
        public byte Rotation; // triangles only
        public byte Sort;
        public bool IsFlipped;
        public bool IsDoubleSided;
        public int[] Neighbors = [0, 0, 0, 0];
        public bool IsTranslucent; // s1 only
        public bool IsUntextured; // s1 only
        public bool HasFarColorChange; // s1 only
        public bool NoSplit16; // s1 only
        public bool NoSplit; // s1 only

        public void Read(BinaryReader reader, Game game)
        {
            Vertex = reader.ReadBytes(4);
            Color = reader.ReadBytes(4);
            uint word08 = reader.ReadUInt32();
            uint word0C = reader.ReadUInt32();
            bool isTriangle = Vertex[0] == Vertex[1];

            if (game == Game.Spyro1)
            {
                TextureIndex = (byte)(word08 & 127);
                IsUntextured = (word08 & 255) == 255;
                IsTranslucent = !IsUntextured && (word08 & 128) != 0;
                HasFarColorChange = (word0C & 1) != 0;
                IsFlipped = (word0C & 2) != 0;
                IsDoubleSided = (word0C & 4) != 0;
                Sort = (byte)((word0C >> 3) & 7);
                NoSplit16 = (word0C & 64) != 0;
                NoSplit = (word0C & 128) != 0;
                Neighbors[0] = SignedNeighbor(word08 >> 20);
                Neighbors[2] = SignedNeighbor(word0C >> 20);
                if (isTriangle)
                {
                    Rotation = (byte)((word08 >> 8) & 3);
                    Neighbors[1] = SignedNeighbor(word0C >> 8);
                }
                else
                {
                    Neighbors[1] = SignedNeighbor(word08 >> 8);
                    Neighbors[3] = SignedNeighbor(word0C >> 8);
                }
            }
            else
            {
                TextureIndex = (byte)(word0C & 127);
                Sort = (byte)((word0C >> 7) & 7);
                IsFlipped = (word0C & 1024) != 0;
                IsDoubleSided = (word0C & 2048) != 0;
                Neighbors[0] = (int)(word08 >> 19);
                Neighbors[1] = (int)((word08 >> 6) & 8191);
                if (isTriangle)
                {
                    Rotation = (byte)((word0C >> 12) & 3);
                    Neighbors[2] = (int)(word08 & 63) | ((Color[0] >> 1) << 6);
                }
                else
                {
                    Neighbors[2] = (int)((word08 & 63) | (((word0C >> 12) & 127) << 6));
                    Neighbors[3] = (int)(word0C >> 19);
                }
            }
        }

        private static int SignedNeighbor(uint bits)
        {
            return (int)(bits << 20) >> 20;
        }
    }
}

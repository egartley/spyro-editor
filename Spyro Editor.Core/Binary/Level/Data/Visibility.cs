using Spyro_Editor.Constants;
using Spyro_Editor.Interfaces;
using System;
using System.IO;

namespace Spyro_Editor.Binary.Level.Data
{
    public class VisibilityS1 : IBinaryObject
    {
        public uint[] GroundOffsets = [];
        public uint[] SkyOffsets = [];

        public void Read(BinaryReader reader, Game game)
        {
            long ret = reader.BaseStream.Position;

            uint SkyPart = reader.ReadUInt32();
            uint GroundListCount = reader.ReadUInt32();
            GroundOffsets = new uint[GroundListCount];
            for (int i = 0; i < GroundListCount; i++)
            {
                GroundOffsets[i] = reader.ReadUInt32();
            }

            reader.BaseStream.Seek(ret + SkyPart, SeekOrigin.Begin);

            uint SkyListCount = reader.ReadUInt32();
            SkyOffsets = new uint[SkyListCount];
            for (int i = 0; i < SkyListCount; i++)
            {
                SkyOffsets[i] = reader.ReadUInt32();
            }
        }
    }

    public class VisibilityS2 : IBinaryObject
    {
        public void Read(BinaryReader reader, Game game)
        {
            // nodes
        }
    }
}

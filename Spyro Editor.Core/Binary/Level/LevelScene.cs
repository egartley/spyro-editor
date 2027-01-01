using Spyro_Editor.Binary.Level.Scene.Scene.Scene;
using Spyro_Editor.Constants;
using Spyro_Editor.Interfaces;
using System;
using System.IO;

namespace Spyro_Editor.Binary.Level
{
    public class LevelScene : IBinaryObject
    {
        public MobyInstance[] MobyInstances = Array.Empty<MobyInstance>();

        public void Read(BinaryReader reader, Game game)
        {
            // for now just skip to instances section
            byte[] sectionIndex = [7, 8, 12];
            byte[] startOffsets = [136, 44, 48];
            reader.BaseStream.Seek(startOffsets[(int)game], SeekOrigin.Current);
            for (int i = 0; i < sectionIndex[(int)game]; i++)
            {
                uint skip = reader.ReadUInt32();
                reader.BaseStream.Seek(skip - 4, SeekOrigin.Current);
            }

            // go over the instance section's skip
            reader.BaseStream.Seek(4, SeekOrigin.Current);
            uint instanceCount = reader.ReadUInt32();
            MobyInstances = new MobyInstance[instanceCount];
            for (int i = 0; i < instanceCount; i++)
            {
                long startPos = reader.BaseStream.Position;
                MobyInstance instance = new MobyInstance();
                instance.Read(reader, game);
                MobyInstances[i] = instance;
                reader.BaseStream.Seek(startPos + MobyInstance.SIZE, SeekOrigin.Begin);
            }
        }
    }
}

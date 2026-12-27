using Spyro_Editor.Constants;
using Spyro_Editor.Interfaces;
using System.IO;

namespace Spyro_Editor.Binary.Level
{
    public class Level : IBinaryObject
    {
        public LevelData? Data;
        public LevelScene? Scene;

        public void Read(BinaryReader reader, Game game)
        {
            // for now just the first 4
            uint[][] subfiles = new uint[4][];
            for (int i = 0; i < 4; i++)
            {
                subfiles[i] = new uint[2];
                subfiles[i][0] = reader.ReadUInt32();
                subfiles[i][1] = reader.ReadUInt32();
            }

            reader.BaseStream.Seek(subfiles[0][0], SeekOrigin.Begin);
            VRAM vram = new VRAM();
            vram.Read(reader, game);
            if (game == Game.Spyro2)
            {
                vram.ApplyFontStripFix();
            }

            reader.BaseStream.Seek(subfiles[1][0], SeekOrigin.Begin);
            Data = new LevelData(vram);
            Data.Read(reader, game);

            // moby models here

            reader.BaseStream.Seek(subfiles[3][0], SeekOrigin.Begin);
            Scene = new LevelScene();
            Scene.Read(reader, game);
        }
    }
}

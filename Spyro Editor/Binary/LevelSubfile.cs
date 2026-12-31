using Spyro_Editor.Binary.Level;
using Spyro_Editor.Constants;
using Spyro_Editor.Interfaces;
using System.IO;

namespace Spyro_Editor.Binary
{
    public class LevelSubfile : IBinaryObject
    {
        private readonly uint[] NUM_SUBFILES = { 10, 4, 18 };
        private readonly uint[] OFFSET_MODELS = { 0x50, 0x40, 0xA0 };
        private readonly uint[] OFFSET_CLASSES = { 0x150, 0x140, 0x1A0 };
        public VRAM? VRAM;
        public LevelData? Data;
        public LevelScene? Scene;

        public void Read(BinaryReader reader, Game game)
        {
            uint[][] subfiles = new uint[NUM_SUBFILES[(int)game]][];
            for (byte i = 0; i < NUM_SUBFILES[(int)game]; i++)
            {
                subfiles[i] = new uint[2];
                subfiles[i][0] = reader.ReadUInt32();
                subfiles[i][1] = reader.ReadUInt32();
            }

            reader.BaseStream.Seek(OFFSET_MODELS[(int)game], SeekOrigin.Begin);
            int[] MODEL_OFFSETS = new int[64];
            for (byte i = 0; i < 64; i++)
            {
                // compute relative offset from start of model subfile
                MODEL_OFFSETS[i] = reader.ReadInt32() - (int)subfiles[2][0];
            }
            reader.BaseStream.Seek(OFFSET_CLASSES[(int)game], SeekOrigin.Begin);
            short[] CLASS_IDS = new short[64];
            for (byte i = 0; i < 64; i++)
            {
                CLASS_IDS[i] = reader.ReadInt16();
            }

            reader.BaseStream.Seek(subfiles[0][0], SeekOrigin.Begin);
            VRAM = new VRAM();
            VRAM.Read(reader, game);
            if (game == Game.Spyro2)
            {
                VRAM.ApplyFontStripFix();
            }

            reader.BaseStream.Seek(subfiles[1][0], SeekOrigin.Begin);
            Data = new LevelData();
            Data.Read(reader, game);

            // moby models here, pass in offsets and class ids (s3 needs special handling)

            reader.BaseStream.Seek(subfiles[3][0], SeekOrigin.Begin);
            Scene = new LevelScene();
            Scene.Read(reader, game);

            if (game != Game.Spyro2)
            {
                for (byte i = 4; i < 10; i++)
                {
                    if (IsValidSubfile(subfiles, i))
                    {
                        if (game == Game.Spyro1)
                        {
                            // dragon cutscene
                        }
                        else if (game == Game.Spyro3)
                        {
                            // sublevel
                        }
                    }
                }
            }

            if (game == Game.Spyro3)
            {
                for (byte i = 12; i < 18; i++)
                {
                    if (IsValidSubfile(subfiles, i))
                    {
                        // dragon eggs ("characters")
                    }
                }
            }
        }

        private bool IsValidSubfile(uint[][] subfiles, byte index)
        {
            if (index >= subfiles.Length)
            {
                return false;
            }
            return subfiles[index][0] > 0 && subfiles[index][1] > 0;
        }
    }
}

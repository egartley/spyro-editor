using Spyro_Editor.Binary.Level.Data;
using Spyro_Editor.Constants;
using Spyro_Editor.Interfaces;
using System;
using System.IO;

namespace Spyro_Editor.Binary.Level
{
    public class LevelData(VRAM vram) : IBinaryObject
    {
        private long ret;
        private uint SectionSize;
        private VRAM VRAM = vram;
        public int[] WaterColor = [0, 0, 0];
        public byte[] LevelSounds = [];
        public Texture[] Textures = Array.Empty<Texture>();
        public Ground? Ground;
        public VisibilityS1? VisibilityS1;
        public VisibilityS2? GroundVisibilityS2;
        public VisibilityS2? SkyVisibilityS2;
        public Surface? Surface;

        public void Read(BinaryReader reader, Game game)
        {
            // texture section
            StartSection(reader);
            TextureTable textureTable = new TextureTable();
            textureTable.Read(reader, game);
            Textures = new Texture[textureTable.Count];
            for (int i = 0; i < textureTable.Count; i++)
            {
                if (game == Game.Spyro1)
                {
                    Textures[i] = new Texture(VRAM, textureTable.LOD[i], textureTable.MID[i], textureTable.COR[i], textureTable.SPR[i], textureTable.TNY[i]);
                }
                else
                {
                    Textures[i] = new Texture(VRAM, textureTable.LOD[i], textureTable.MID[i], textureTable.COR[i]);
                }
            }
            EndSection(reader);

            // ground list
            StartSection(reader);
            Ground = new Ground();
            Ground.Read(reader, game);
            EndSection(reader);

            // visibility section
            if (game == Game.Spyro1)
            {
                StartSection(reader);
                if (SectionSize > 4)
                {
                    VisibilityS1 = new VisibilityS1();
                    VisibilityS1.Read(reader, game);
                }
                EndSection(reader);
            }
            else if (game == Game.Spyro2)
            {
                StartSection(reader);
                if (SectionSize > 8)
                {
                    GroundVisibilityS2 = new VisibilityS2();
                    GroundVisibilityS2.Read(reader, game);
                }
                EndSection(reader);
                StartSection(reader);
                if (SectionSize > 8)
                {
                    SkyVisibilityS2 = new VisibilityS2();
                    SkyVisibilityS2.Read(reader, game);
                }
                EndSection(reader);
            }
            // S3 has visibility in subfile 2

            // surface types list
            StartSection(reader);
            Surface = new Surface();
            Surface.Read(reader, game);
            EndSection(reader);

            if (game != Game.Spyro1)
            {
                StartSection(reader);
                // effects (unused?)
                EndSection(reader);

                WaterColor = [reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32()];
            }

            // collision section

            // sky section

            if (game == Game.Spyro1)
            {
                // portal count
            }

            // portals

            // class data section

            if (game == Game.Spyro3)
            {
                // dragon eggs section
            }

            if (game != Game.Spyro1)
            {
                StartSection(reader);
                // camera paths section
                EndSection(reader);

                LevelSounds = new byte[8];
                for (int i = 0; i < LevelSounds.Length; i++)
                {
                    LevelSounds[i] = reader.ReadByte();
                }
            }

            // sounds section
        }

        private void StartSection(BinaryReader reader)
        {
            ret = reader.BaseStream.Position;
            SectionSize = reader.ReadUInt32();
        }

        private void EndSection(BinaryReader reader)
        {
            reader.BaseStream.Seek(ret + SectionSize, SeekOrigin.Begin);
        }
    }
}

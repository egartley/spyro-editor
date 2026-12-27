using Spyro_Editor.Binary.Level.Data;
using Spyro_Editor.Constants;
using Spyro_Editor.Interfaces;
using System;
using System.IO;

namespace Spyro_Editor.Binary.Level
{
    public class LevelData(VRAM vram) : IBinaryObject
    {
        private VRAM VRAM = vram;
        public Texture[] Textures = Array.Empty<Texture>();
        public Ground? Ground;

        public void Read(BinaryReader reader, Game game)
        {
            long textureStart = reader.BaseStream.Position;
            uint textureSize = reader.ReadUInt32();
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
            reader.BaseStream.Seek(textureStart + textureSize, SeekOrigin.Begin);

            long groundStart = reader.BaseStream.Position;
            uint groundSize = reader.ReadUInt32();
            Ground = new Ground();
            Ground.Read(reader, game);
            reader.BaseStream.Seek(groundStart + groundSize, SeekOrigin.Begin);
        }
    }
}

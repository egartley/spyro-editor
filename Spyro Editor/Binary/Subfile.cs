using Spyro_Editor.Constants;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Spyro_Editor.Binary
{
    public class Subfile
    {
        public short Id;
        public uint Offset;
        public uint Size;
        public string DisplayName;
        public Game Game;
        public LevelSubfile? Level;
        public SubfileType Type;

        public Subfile(Game game, short id, uint offset, uint size)
        {
            Id = id;
            Game = game;
            Offset = offset;
            Size = size;
            Type = GetSubfileType();
            DisplayName = $"{Id} - {GetDisplayName()}";
        }

        public async Task LoadLevel(byte[] data)
        {
            Level = await Task.Run(() =>
            {
                LevelSubfile level = new LevelSubfile();
                using (var reader = new BinaryReader(new MemoryStream(data)))
                {
                    level.Read(reader, Game);
                }
                return level;
            });
        }

        private string GetDisplayName()
        {
            string defaultName = $"0x{Offset.ToString("X")}";
            Dictionary<short, string> names;
            switch (Game)
            {
                case Game.Spyro1:
                    names = SubfileNames.Spyro1_NTSC;
                    break;
                case Game.Spyro2:
                    names = SubfileNames.Spyro2_NTSC;
                    break;
                case Game.Spyro3:
                    names = SubfileNames.Spyro3_NTSC_1_1;
                    break;
                default:
                    return defaultName;
            }
            if (names.TryGetValue(Id, out string? name))
            {
                return name;
            }
            else
            {
                return defaultName;
            }
        }

        private SubfileType GetSubfileType()
        {
            switch (Game)
            {
                case Game.Spyro1:
                    if (11 <= Id && 79 >= Id)
                    {
                        if (Id % 2 == 0)
                        {
                            return SubfileType.Overlay;
                        }
                        return SubfileType.Level;
                    }
                    else if (4 <= Id && 7 >= Id)
                    {
                        return SubfileType.Cutscene;
                    }
                    else if (83 <= Id && 102 >= Id)
                    {
                        return SubfileType.Flyover;
                    }
                    break;
                case Game.Spyro2:
                    if (16 <= Id && 72 >= Id)
                    {
                        if (Id % 2 == 0)
                        {
                            return SubfileType.Level;
                        }
                        return SubfileType.Overlay;
                    }
                    else if (74 <= Id && 96 >= Id)
                    {
                        if (Id % 2 == 0)
                        {
                            return SubfileType.Cutscene;
                        }
                        return SubfileType.Other;
                    }
                    else if (188 <= Id && 197 >= Id)
                    {
                        return SubfileType.Flyover;
                    }
                    break;
                case Game.Spyro3:
                    if (98 <= Id && 170 >= Id)
                    {
                        if (Id % 2 == 0)
                        {
                            return SubfileType.Level;
                        }
                        return SubfileType.Overlay;
                    }
                    else if (7 <= Id && 67 >= Id)
                    {
                        if ((Id - 1) % 3 == 0)
                        {
                            return SubfileType.Cutscene;
                        }
                        return SubfileType.Other;
                    }
                    else if (184 <= Id && 195 >= Id)
                    {
                        return SubfileType.Flyover;
                    }
                    break;
            }
            return SubfileType.Other;
        }
    }
}

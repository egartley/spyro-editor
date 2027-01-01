using Spyro_Editor.Constants;
using Spyro_Editor.Interfaces;
using System.Collections.Generic;
using System.IO;

namespace Spyro_Editor.Binary
{
    public class WAD : IBinaryObject
    {
        public string Path;
        public string DisplayName;
        public List<Subfile> Subfiles = [];

        public WAD(BinaryReader reader, string path, Game game)
        {
            Path = path;
            DisplayName = GameNames.All[(int)game];
            Read(reader, game);
        }

        public void Read(BinaryReader reader, Game game)
        {
            short index = 0;
            byte strikes = 0;
            while (strikes < 3)
            {
                uint offset = reader.ReadUInt32();
                uint size = reader.ReadUInt32();
                if (offset == 0 && size == 0)
                {
                    // allow two zero-zero entries, break on third (you're out!)
                    strikes++;
                }
                else
                {
                    strikes = 0;
                    if (size > 0)
                    {
                        Subfiles.Add(new Subfile(game, (short)(index + 1), offset, size));
                    }
                }
                if (index + 1 == short.MaxValue)
                {
                    // something's very wrong
                    break;
                }
                index++;
            }
        }

        public static int GetSubfileCount(BinaryReader reader)
        {
            int count = 0;
            short index = 0;
            byte strikes = 0;
            while (strikes < 3)
            {
                uint offset = reader.ReadUInt32();
                uint size = reader.ReadUInt32();
                if (offset == 0 && size == 0)
                {
                    strikes++;
                }
                else
                {
                    strikes = 0;
                    if (size > 0)
                    {
                        count++;
                    }
                }
                if (index + 1 == short.MaxValue)
                {
                    break;
                }
                index++;
            }
            return count;
        }
    }
}

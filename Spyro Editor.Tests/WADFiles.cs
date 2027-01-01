using Spyro_Editor.Binary;
using Spyro_Editor.Constants;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Xunit;
using Xunit.Sdk;

namespace Spyro_Editor.Tests
{
    // real WADs (NTSC) are read from wads/ in the repo root
    public static class WADFiles
    {
        private static readonly Dictionary<Game, string> NAMES = new Dictionary<Game, string>
        {
            [Game.Spyro1] = "s1.WAD",
            [Game.Spyro2] = "s2.WAD",
            [Game.Spyro3] = "s3.WAD"
        };

        private static readonly Dictionary<Game, Lazy<WAD>> WADS = NAMES.Keys.ToDictionary(g => g, g => new Lazy<WAD>(() => LoadWAD(g)));

        private static readonly Dictionary<Game, Lazy<Subfile[]>> LEVELS = NAMES.Keys.ToDictionary(g => g, g => new Lazy<Subfile[]>(() => LoadLevels(g)));

        public static string GetPath(Game game, [CallerFilePath] string source = "")
        {
            return Path.Combine(Path.GetDirectoryName(source)!, "..", "wads", NAMES[game]);
        }

        public static WAD GetWAD(Game game)
        {
            return WADS[game].Value;
        }

        public static Subfile[] GetLevels(Game game)
        {
            return LEVELS[game].Value;
        }

        public static byte[] ReadSubfile(Game game, Subfile subfile)
        {
            using (var reader = new BinaryReader(File.OpenRead(GetPath(game))))
            {
                reader.BaseStream.Seek(subfile.Offset, SeekOrigin.Begin);
                return reader.ReadBytes((int)subfile.Size);
            }
        }

        private static WAD LoadWAD(Game game)
        {
            using (var reader = new BinaryReader(File.OpenRead(GetPath(game))))
            {
                return new WAD(reader, GetPath(game), game);
            }
        }

        private static Subfile[] LoadLevels(Game game)
        {
            Subfile[] levels = [.. GetWAD(game).Subfiles.Where(s => s.Type == SubfileType.Level)];
            foreach (Subfile subfile in levels)
            {
                try
                {
                    LevelSubfile level = new LevelSubfile();
                    level.Read(new BinaryReader(new MemoryStream(ReadSubfile(game, subfile))), game);
                    subfile.Level = level;
                }
                catch (Exception e)
                {
                    throw new InvalidDataException($"Failed to read {subfile.DisplayName}", e);
                }
            }
            return levels;
        }
    }

    public class WADDataAttribute : DataAttribute
    {
        private readonly Game Game;

        public WADDataAttribute(Game game)
        {
            Game = game;
            if (!File.Exists(WADFiles.GetPath(game)))
            {
                Skip = $"No WAD for {game} in wads/";
            }
        }

        public override IEnumerable<object[]> GetData(MethodInfo testMethod)
        {
            return [[Game]];
        }
    }

    public class ErrorList
    {
        private readonly List<string> Errors = [];

        public void Check(bool condition, string message)
        {
            if (!condition)
            {
                Errors.Add(message);
            }
        }

        public void AssertEmpty()
        {
            Assert.True(Errors.Count == 0, $"{Errors.Count} errors:\n{string.Join("\n", Errors.Take(20))}");
        }
    }
}

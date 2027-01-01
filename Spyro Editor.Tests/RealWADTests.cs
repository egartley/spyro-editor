using Spyro_Editor.Binary;
using Spyro_Editor.Binary.Level.Data;
using Spyro_Editor.Binary.Level.Scene.Scene.Scene;
using Spyro_Editor.Constants;
using System;
using System.IO;
using System.Linq;
using Xunit;

namespace Spyro_Editor.Tests
{
    // rules are from ref/
    public class RealWADTests
    {
        [Theory]
        [WADData(Game.Spyro1)]
        [WADData(Game.Spyro2)]
        [WADData(Game.Spyro3)]
        public void Subfiles_FillFile(Game game)
        {
            ErrorList errors = new ErrorList();
            WAD wad = WADFiles.GetWAD(game);
            long next = 0x800;
            foreach (Subfile subfile in wad.Subfiles)
            {
                errors.Check(subfile.Offset == next, $"{subfile.DisplayName}: offset 0x{subfile.Offset:X}, expected 0x{next:X}");
                errors.Check(subfile.Size % 0x800 == 0, $"{subfile.DisplayName}: size 0x{subfile.Size:X}");
                next = (long)subfile.Offset + subfile.Size;
            }
            errors.Check(next == new FileInfo(WADFiles.GetPath(game)).Length, $"last subfile ends at 0x{next:X}");
            errors.AssertEmpty();
        }

        [Theory]
        [WADData(Game.Spyro1)]
        [WADData(Game.Spyro2)]
        [WADData(Game.Spyro3)]
        public void SubfileCount_MatchesSignature(Game game)
        {
            using (var reader = new BinaryReader(File.OpenRead(WADFiles.GetPath(game))))
            {
                Assert.Equal(GameSignatures.SubfileCounts[game], WAD.GetSubfileCount(reader));
            }
            Assert.Equal(GameSignatures.SubfileCounts[game], WADFiles.GetWAD(game).Subfiles.Count);
        }

        [Theory]
        [WADData(Game.Spyro1)]
        [WADData(Game.Spyro2)]
        [WADData(Game.Spyro3)]
        public void Levels_AllLoad(Game game)
        {
            int[] counts = [35, 29, 37];
            Assert.Equal(counts[(int)game], WADFiles.GetLevels(game).Length);
        }

        [Theory]
        [WADData(Game.Spyro1)]
        [WADData(Game.Spyro2)]
        [WADData(Game.Spyro3)]
        public void Textures_AreValid(Game game)
        {
            ErrorList errors = new ErrorList();
            foreach (Subfile subfile in WADFiles.GetLevels(game))
            {
                TextureTable table = subfile.Level!.Data!.TextureTable!;
                errors.Check(table.Count > 0 && table.Count <= 128, $"{subfile.DisplayName}: {table.Count} textures");
                for (int i = 0; i < table.Count; i++)
                {
                    string name = $"{subfile.DisplayName} texture {i}";
                    TextureHeader[] whole = game == Game.Spyro1 ? [table.LOD[i], table.MID[i], table.SPR[i]] : [table.LOD[i], table.MID[i]];
                    TextureHeader[] tiny = game == Game.Spyro1 ? table.TNY[i] : [];
                    errors.Check(whole.All(t => t.Rotation == 0), $"{name}: whole texture is rotated");
                    errors.Check(whole.Concat(table.COR[i]).All(t => t.Size == 32), $"{name}: size isn't 32");
                    errors.Check(tiny.All(t => t.Size == ((t.Page & 0x8000) != 0 ? 32 : 16)), $"{name}: size of a 4x4 part doesn't match its page");
                    foreach (TextureHeader header in whole.Concat(table.COR[i]).Concat(tiny))
                    {
                        errors.Check(header.TexelBits == 4 || header.TexelBits == 8 || header.TexelBits == 16, $"{name}: {header.TexelBits} bits");
                        errors.Check(header.PageX >= 512 && header.ClutX >= 512, $"{name}: outside of the VRAM image");
                        errors.Check(header.V1 == (game == Game.Spyro1 ? header.V0 : header.V0 + 31), $"{name}: V0 {header.V0}, V1 {header.V1}");
                    }
                }
            }
            errors.AssertEmpty();
        }

        [Theory]
        [WADData(Game.Spyro1)]
        [WADData(Game.Spyro2)]
        [WADData(Game.Spyro3)]
        public void Ground_IndexesAreInRange(Game game)
        {
            ErrorList errors = new ErrorList();
            foreach (Subfile subfile in WADFiles.GetLevels(game))
            {
                uint textureCount = subfile.Level!.Data!.TextureTable!.Count;
                Ground ground = subfile.Level.Data.Ground!;
                errors.Check(ground.Parts.Length > 0, $"{subfile.DisplayName}: no parts");
                errors.Check(ground.MovingParts.All(m => m.PartIndex >= 0 && m.PartIndex < ground.Parts.Length), $"{subfile.DisplayName}: moving part index");
                for (int i = 0; i < ground.Parts.Length; i++)
                {
                    GroundPart part = ground.Parts[i];
                    string name = $"{subfile.DisplayName} part {i}";
                    errors.Check(part.LowPolys.All(p => p.Take(4).All(v => v < part.LowVertexCount)), $"{name}: low vertex index");
                    errors.Check(part.LowPolys.All(p => p.Skip(4).All(c => c < part.LowColorCount)), $"{name}: low color index");
                    errors.Check(part.HighPolys.All(p => p.Vertex.All(v => v < part.HighVertexCount)), $"{name}: high vertex index");
                    // S2/3 triangles keep neighbor bits in the first color
                    errors.Check(part.HighPolys.All(p => p.Color.Skip(game != Game.Spyro1 && p.Vertex[0] == p.Vertex[1] ? 1 : 0).All(c => c < part.HighColorCount)), $"{name}: high color index");
                    errors.Check(part.HighPolys.All(p => p.IsUntextured || p.TextureIndex < textureCount), $"{name}: texture index");
                }
            }
            errors.AssertEmpty();
        }

        [Theory]
        [WADData(Game.Spyro1)]
        [WADData(Game.Spyro2)]
        [WADData(Game.Spyro3)]
        public void Ground_LowWordsMatchesCounts(Game game)
        {
            ErrorList errors = new ErrorList();
            foreach (Subfile subfile in WADFiles.GetLevels(game))
            {
                GroundPart[] parts = subfile.Level!.Data!.Ground!.Parts;
                for (int i = 0; i < parts.Length; i++)
                {
                    GroundPart part = parts[i];
                    int words = part.LowVertexCount + part.LowColorCount + part.LowPolyCount * 2;
                    bool isUnset = game != Game.Spyro1 && part.HighPolyCount == 0 && part.LowWords == 0;
                    errors.Check(isUnset || part.LowWords == words, $"{subfile.DisplayName} part {i}: {part.LowWords} words, expected {words}");
                }
            }
            errors.AssertEmpty();
        }

        [Theory]
        [WADData(Game.Spyro1)]
        [WADData(Game.Spyro2)]
        [WADData(Game.Spyro3)]
        public void Ground_FacesAndNeighborsAreNumbered(Game game)
        {
            ErrorList errors = new ErrorList();
            foreach (Subfile subfile in WADFiles.GetLevels(game))
            {
                GroundPart[] parts = subfile.Level!.Data!.Ground!.Parts;
                int total = parts.Sum(p => p.HighPolyCount);
                int next = 1;
                // faces are numbered without gaps, but not in part order
                foreach (GroundPart part in parts.OrderBy(p => p.FirstFace))
                {
                    string name = $"{subfile.DisplayName} part {Array.IndexOf(parts, part)}";
                    if (part.HighPolyCount == 0)
                    {
                        errors.Check(part.FirstFace == 0xFFFF, $"{name}: first face {part.FirstFace} without faces");
                        continue;
                    }
                    errors.Check(part.FirstFace == next, $"{name}: first face {part.FirstFace}, expected {next}");
                    next += part.HighPolyCount;
                    for (int j = 0; j < part.HighPolys.Length; j++)
                    {
                        foreach (int neighbor in part.HighPolys[j].Neighbors.Where(n => n != 0))
                        {
                            int face = game == Game.Spyro1 ? part.FirstFace + j + neighbor : neighbor;
                            errors.Check(face >= 1 && face <= total, $"{name} polygon {j}: neighbor {face} of {total}");
                        }
                    }
                }
            }
            errors.AssertEmpty();
        }

        [Theory]
        [WADData(Game.Spyro1)]
        [WADData(Game.Spyro2)]
        [WADData(Game.Spyro3)]
        public void Ground_VerticesAreInBoundingSphere(Game game)
        {
            ErrorList errors = new ErrorList();
            foreach (Subfile subfile in WADFiles.GetLevels(game))
            {
                GroundPart[] parts = subfile.Level!.Data!.Ground!.Parts;
                for (int i = 0; i < parts.Length; i++)
                {
                    GroundPart part = parts[i];
                    int radius = part.RadiusFlags & (game == Game.Spyro1 ? 0x1FFF : 0xFFF);
                    foreach (int[] v in part.LowVertices.Concat(part.HighVertices))
                    {
                        // vertices are y-up
                        double distance = Math.Sqrt(Math.Pow(v[0] - part.CenterX, 2) + Math.Pow(-v[2] - part.CenterY, 2) + Math.Pow(v[1] - part.CenterZ, 2));
                        errors.Check(distance <= radius + 3, $"{subfile.DisplayName} part {i}: distance {distance:F1}, radius {radius}");
                    }
                }
            }
            errors.AssertEmpty();
        }

        [Theory]
        [WADData(Game.Spyro1)]
        [WADData(Game.Spyro2)]
        [WADData(Game.Spyro3)]
        public void Sky_IndexesAreInRange(Game game)
        {
            ErrorList errors = new ErrorList();
            foreach (Subfile subfile in WADFiles.GetLevels(game))
            {
                SkyPart[] parts = subfile.Level!.Data!.Sky!.Parts;
                errors.Check(parts.Length > 0, $"{subfile.DisplayName}: no sky parts");
                for (int i = 0; i < parts.Length; i++)
                {
                    SkyPart part = parts[i];
                    string name = $"{subfile.DisplayName} sky part {i}";
                    errors.Check(part.Faces.Length > 0 && part.Faces.All(f => f != null), $"{name}: missing faces");
                    int[][] faces = [.. part.Faces.Where(f => f != null)];
                    errors.Check(faces.All(f => f.Take(3).All(v => v < part.VertexCount)), $"{name}: vertex index");
                    errors.Check(faces.All(f => f.Skip(3).All(c => c < part.ColorCount)), $"{name}: color index");
                    errors.Check(faces.All(f => f.Take(3).Distinct().Count() == 3), $"{name}: degenerate face");
                    errors.Check(faces.SelectMany(f => f.Take(3)).Distinct().Count() == part.VertexCount, $"{name}: unused vertex");
                }
            }
            errors.AssertEmpty();
        }

        [Theory]
        [WADData(Game.Spyro1)]
        [WADData(Game.Spyro2)]
        [WADData(Game.Spyro3)]
        public void Sky_LimitMatchesVertices(Game game)
        {
            ErrorList errors = new ErrorList();
            double margin = (game == Game.Spyro1 ? 43 : 45) * Math.PI / 180;
            foreach (Subfile subfile in WADFiles.GetLevels(game))
            {
                SkyPart[] parts = subfile.Level!.Data!.Sky!.Parts;
                for (int i = 0; i < parts.Length; i++)
                {
                    SkyPart part = parts[i];
                    double length = Math.Sqrt(Math.Pow(part.CenterX, 2) + Math.Pow(part.CenterY, 2) + Math.Pow(part.CenterZ, 2));
                    // vertices are y-up
                    double angle = part.Vertices.Max(v => Math.Acos(Math.Clamp(
                        (v[0] * part.CenterX - v[2] * part.CenterY + v[1] * part.CenterZ) / (length * Math.Sqrt(Math.Pow(v[0], 2) + Math.Pow(v[1], 2) + Math.Pow(v[2], 2))), -1, 1)));
                    double limit = length * Math.Cos(angle + margin);
                    errors.Check(Math.Abs(limit - part.Limit) <= length * 0.01 + 3, $"{subfile.DisplayName} sky part {i}: limit {part.Limit}, expected {limit:F1}");
                }
            }
            errors.AssertEmpty();
        }

        [Theory]
        [WADData(Game.Spyro1)]
        [WADData(Game.Spyro2)]
        [WADData(Game.Spyro3)]
        public void Surfaces_HaveKnownTypes(Game game)
        {
            ErrorList errors = new ErrorList();
            foreach (Subfile subfile in WADFiles.GetLevels(game))
            {
                Surface surface = subfile.Level!.Data!.Surface!;
                errors.Check(surface.SurfacesS1.All(s => Enum.IsDefined(s.Type)), $"{subfile.DisplayName}: unknown surface type");
                errors.Check(surface.SurfacesS2.All(s => Enum.IsDefined(s.Type)), $"{subfile.DisplayName}: unknown surface type");
            }
            errors.AssertEmpty();
        }

        [Theory]
        [WADData(Game.Spyro1)]
        [WADData(Game.Spyro2)]
        [WADData(Game.Spyro3)]
        public void Mobys_AreValid(Game game)
        {
            ErrorList errors = new ErrorList();
            foreach (Subfile subfile in WADFiles.GetLevels(game))
            {
                MobyInstance[] mobys = subfile.Level!.Scene!.MobyInstances;
                errors.Check(mobys.Length > 0, $"{subfile.DisplayName}: no mobys");
                for (int i = 0; i < mobys.Length; i++)
                {
                    MobyInstance moby = mobys[i];
                    errors.Check(moby.ClassID > 0, $"{subfile.DisplayName} moby {i}: class {moby.ClassID}");
                    errors.Check(new int[] { moby.X, moby.Y, moby.Z }.All(p => p >= 0 && p < 0x40000), $"{subfile.DisplayName} moby {i}: position {moby.X}, {moby.Y}, {moby.Z}");
                }
            }
            errors.AssertEmpty();
        }

        [Theory]
        [WADData(Game.Spyro1)]
        public void Artisans_KnownPart(Game game)
        {
            // example in ref/41-ground.md
            Subfile artisans = WADFiles.GetLevels(game).Single(s => s.Id == 11);
            Assert.Equal(0x800800u, artisans.Offset);
            Assert.Equal(0x383000u, artisans.Size);
            GroundPart part = artisans.Level!.Data!.Ground!.Parts.Single(p => p.FirstFace == 45);
            Assert.Equal([1597, 5879, 422], new int[] { part.CenterX, part.CenterY, part.CenterZ });
            Assert.Equal(677, part.RadiusFlags);
            Assert.Equal([984, 5530, 192], new int[] { part.OriginX, part.OriginY, part.OriginZ });
            Assert.Equal([21, 8, 8], new int[] { part.LowVertexCount, part.LowColorCount, part.LowPolyCount });
            Assert.Equal([1920, 192, -6016], part.HighVertices[0]);
            Assert.Equal([0x1A, 0xA8, 0xF2, 0x00], part.HighColors[0]);
            HighPolygon polygon = Assert.Single(part.HighPolys);
            Assert.Equal([3, 2, 1, 0], polygon.Vertex);
            Assert.Equal([2, 2, 1, 0], polygon.Color);
            Assert.Equal(27, polygon.TextureIndex);
            Assert.Equal(3, polygon.Sort);
            Assert.Equal([0, -13, 0, 0], polygon.Neighbors);
        }
    }
}

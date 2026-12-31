using Spyro_Editor.Constants;
using Spyro_Editor.Interfaces;
using System.IO;

namespace Spyro_Editor.Binary.Level.Data
{
    public class Surface : IBinaryObject
    {
        public SurfaceS1[] SurfacesS1 = [];
        public SurfaceS2[] SurfacesS2 = [];

        public void Read(BinaryReader reader, Game game)
        {
            long startPos = reader.BaseStream.Position;

            uint count = reader.ReadUInt32();
            if (game == Game.Spyro1)
            {
                SurfacesS1 = new SurfaceS1[count];
            }
            else
            {
                SurfacesS2 = new SurfaceS2[count];
            }
            for (int i = 0; i < count; i++)
            {
                long ret = reader.BaseStream.Position + 4;
                long offset = reader.ReadUInt32() + startPos;
                reader.BaseStream.Seek(offset, SeekOrigin.Begin);
                if (game == Game.Spyro1)
                {
                    CollisionSurfaceTypeS1 type = (CollisionSurfaceTypeS1)reader.ReadUInt32();
                    uint[] values = { 0, 0, 0, 0 };
                    switch (type)
                    {
                        case CollisionSurfaceTypeS1.DAMAGE:
                        case CollisionSurfaceTypeS1.PORTAL:
                            values[0] = reader.ReadUInt32();
                            values[1] = reader.ReadUInt32();
                            break;
                        case CollisionSurfaceTypeS1.UNUSED_3:
                            values[0] = reader.ReadUInt32();
                            values[1] = reader.ReadUInt32();
                            values[2] = reader.ReadUInt32();
                            values[3] = reader.ReadUInt32();
                            break;
                        case CollisionSurfaceTypeS1.ELECTRIC:
                            values[0] = reader.ReadUInt32();
                            break;
                        default:
                            break;
                    }
                    SurfacesS1[i] = new SurfaceS1(type, values);
                }
                else
                {
                    CollisionSurfaceTypeS2 type = (CollisionSurfaceTypeS2)reader.ReadUInt32();
                    uint value = 0;
                    switch (type)
                    {
                        case CollisionSurfaceTypeS2.DAMAGE:
                        case CollisionSurfaceTypeS2.DAMAGE_UNUSED:
                        case CollisionSurfaceTypeS2.UNSET_HITS:
                        case CollisionSurfaceTypeS2.PORTAL:
                        case CollisionSurfaceTypeS2.DAMAGE_THROW:
                        case CollisionSurfaceTypeS2.SPECIAL_11:
                        case CollisionSurfaceTypeS2.LADDER_DAMAGE:
                            value = reader.ReadUInt32();
                            break;
                        case CollisionSurfaceTypeS2.RAMP:
                            if (game == Game.Spyro3)
                            {
                                value = reader.ReadUInt32();
                            }
                            break;
                        default:
                            break;
                    }
                    SurfacesS2[i] = new SurfaceS2(type, value);
                }
                reader.BaseStream.Seek(ret, SeekOrigin.Begin);
            }
        }
    }

    public class SurfaceS1(CollisionSurfaceTypeS1 type, uint[] values)
    {
        public CollisionSurfaceTypeS1 Type = type;
        public uint[] Values = values;
    }

    public class SurfaceS2(CollisionSurfaceTypeS2 type, uint value)
    {
        public CollisionSurfaceTypeS2 Type = type;
        public uint Value = value;
    }
}

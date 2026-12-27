using Spyro_Editor.Constants;
using Spyro_Editor.Interfaces;
using System.IO;

namespace Spyro_Editor.Binary.Level.Scene.Scene.Scene
{
    public class MobyInstance : IBinaryObject
    {
        public const byte SIZE = 88;
        public int X;
        public int Y;
        public int Z;
        public short ClassID;
        public byte AnimationIndex;
        public byte AnimationFrame;
        public sbyte RotationX;
        public sbyte RotationY;
        public sbyte RotationZ;
        public byte ShinyFlags; // S1 only
        public byte ShinyMode; // S1 only
        public uint ShinyData; // S1 only
        public uint ShinyData2; // S2/3 only
        public byte Subclass; // S2/3 only, needs further confirmation, mainly used by gems?

        public void Read(BinaryReader reader, Game game)
        {
            reader.BaseStream.Seek(12, SeekOrigin.Current);
            X = reader.ReadInt32();
            Y = reader.ReadInt32();
            Z = reader.ReadInt32();
            // 24
            reader.BaseStream.Seek(30, SeekOrigin.Current);
            ClassID = reader.ReadInt16();
            // 56
            reader.BaseStream.Seek(4, SeekOrigin.Current);
            AnimationIndex = reader.ReadByte();
            reader.BaseStream.Seek(1, SeekOrigin.Current);
            AnimationFrame = reader.ReadByte();
            reader.BaseStream.Seek(5, SeekOrigin.Current);
            // 68
            if (game == Game.Spyro1)
            {
                RotationX = 0;
                RotationY = 0;
                reader.BaseStream.Seek(2, SeekOrigin.Current);
                // TODO: why are these skipped?
            }
            else
            {
                RotationX = reader.ReadSByte();
                RotationY = reader.ReadSByte();
            }
            RotationZ = reader.ReadSByte();
            // 71
            if (game == Game.Spyro1)
            {
                reader.BaseStream.Seek(4, SeekOrigin.Current);
                ShinyFlags = reader.ReadByte();
                // 76
                ShinyData = reader.ReadUInt32();
                // TODO: should not go back?
                reader.BaseStream.Seek(-1, SeekOrigin.Current);
                ShinyMode = reader.ReadByte();
                Subclass = 0;
                ShinyData2 = 0;
            }
            else
            {
                ShinyFlags = 0;
                ShinyData = 0;
                ShinyMode = 0;
                reader.BaseStream.Seek(9, SeekOrigin.Current);
                Subclass = reader.ReadByte();
                // 81
                reader.BaseStream.Seek(3, SeekOrigin.Current);
                ShinyData2 = reader.ReadUInt32();
            }
        }
    }
}

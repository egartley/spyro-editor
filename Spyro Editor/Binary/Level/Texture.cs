using SharpDX;
using Spyro_Editor.Binary.Level.Data;
using Spyro_Editor.Utils;

namespace Spyro_Editor.Binary.Level
{
    public class Texture
    {
        public const byte LOD_SIZE = 32;
        public const byte MID_SIZE = 32;
        public const byte SPR_SIZE = 32;
        public const byte COR_SIZE = 64;
        public const byte TNY_SIZE = 64;
        public byte[] RGBA_LOD;
        public byte[] RGBA_MID;
        public byte[] RGBA_COR;
        public byte[] RGBA_SPR = [];
        public byte[] RGBA_TNY = [];
        public Color4[] COR;
        public TextureHeader Header;

        public Texture(VRAM vram, TextureHeader lod, TextureHeader mid, TextureHeader[] cor)
        {
            Header = mid;
            RGBA_LOD = TextureDecode.Rotate(TextureDecode.Decode(vram, lod), lod);
            RGBA_MID = TextureDecode.Rotate(TextureDecode.Decode(vram, mid), mid);

            byte[][] quarterImages = new byte[4][];
            for (int i = 0; i < quarterImages.Length; i++)
            {
                quarterImages[i] = TextureDecode.Rotate(TextureDecode.Decode(vram, cor[i]), cor[i]);
            }
            RGBA_COR = ArrayHelpers.CombineCorners(quarterImages[0], quarterImages[1], quarterImages[2], quarterImages[3], 32);
            COR = new Color4[RGBA_COR.Length / 4];
            for (int i = 0; i < COR.Length; i++)
            {
                COR[i] = new Color4(RGBA_COR[i * 4] / 255.0f, RGBA_COR[(i * 4) + 1] / 255.0f, RGBA_COR[(i * 4) + 2] / 255.0f, 1.0f);
            }
        }

        public Texture(VRAM vram, TextureHeader lod, TextureHeader mid, TextureHeader[] cor, TextureHeader spr, TextureHeader[] tny) : this(vram, lod, mid, cor)
        {
            RGBA_SPR = TextureDecode.Rotate(TextureDecode.Decode(vram, spr), spr);

            byte[][] partImages = new byte[16][];
            for (int i = 0; i < partImages.Length; i++)
            {
                partImages[i] = TextureDecode.Rotate(TextureDecode.Decode(vram, tny[i]), tny[i]);
            }
            byte[] topLeft = ArrayHelpers.CombineCorners(partImages[0], partImages[1], partImages[4], partImages[5], 16);
            byte[] topRight = ArrayHelpers.CombineCorners(partImages[2], partImages[3], partImages[6], partImages[7], 16);
            byte[] bottomLeft = ArrayHelpers.CombineCorners(partImages[8], partImages[9], partImages[12], partImages[13], 16);
            byte[] bottomRight = ArrayHelpers.CombineCorners(partImages[10], partImages[11], partImages[14], partImages[15], 16);
            RGBA_TNY = ArrayHelpers.CombineCorners(topLeft, topRight, bottomLeft, bottomRight, 32);
        }
    }
}

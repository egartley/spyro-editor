using SharpDX;

namespace Spyro_Editor.Utils
{
    public class ColorHelpers
    {
        public static Color4[] ConvertRGBAToOpaqueColor4(byte[] rgba)
        {
            Color4[] output = new Color4[rgba.Length / 4];
            for (int i = 0; i < output.Length; i++)
            {
                output[i] = new Color4(rgba[i * 4] / 255.0f, rgba[(i * 4) + 1] / 255.0f, rgba[(i * 4) + 2] / 255.0f, 1.0f);
            }
            return output;
        }
    }
}

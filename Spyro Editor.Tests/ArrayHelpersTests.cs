using Spyro_Editor.Utils;
using System.Linq;
using Xunit;

namespace Spyro_Editor.Tests
{
    public class ArrayHelpersTests
    {
        private static byte[] GetImage(string pixels)
        {
            return [.. pixels.SelectMany(c => Enumerable.Repeat((byte)c, 4))];
        }

        [Fact]
        public void CombineCorners()
        {
            byte[] combined = ArrayHelpers.CombineCorners(GetImage("ABCD"), GetImage("EFGH"), GetImage("IJKL"), GetImage("MNOP"), 2);
            Assert.Equal(GetImage("ABEF" + "CDGH" + "IJMN" + "KLOP"), combined);
        }

        [Fact]
        public void ConvertRGBAToBGRA()
        {
            Assert.Equal([3, 2, 1, 4, 7, 6, 5, 8], ArrayHelpers.ConvertRGBAToBGRA([1, 2, 3, 4, 5, 6, 7, 8]));
        }
    }
}

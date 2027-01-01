using Spyro_Editor.Binary;
using Spyro_Editor.Constants;
using Xunit;

namespace Spyro_Editor.Tests
{
    public class SubfileTests
    {
        [Theory]
        [InlineData(3, SubfileType.Other)]
        [InlineData(4, SubfileType.Cutscene)]
        [InlineData(7, SubfileType.Cutscene)]
        [InlineData(8, SubfileType.Other)]
        [InlineData(10, SubfileType.Other)]
        [InlineData(11, SubfileType.Level)]
        [InlineData(12, SubfileType.Overlay)]
        [InlineData(79, SubfileType.Level)]
        [InlineData(80, SubfileType.Other)]
        [InlineData(82, SubfileType.Other)]
        [InlineData(83, SubfileType.Flyover)]
        [InlineData(102, SubfileType.Flyover)]
        [InlineData(103, SubfileType.Other)]
        public void Type_Spyro1(short id, SubfileType expected)
        {
            Assert.Equal(expected, new Subfile(Game.Spyro1, id, 0, 0).Type);
        }

        [Theory]
        [InlineData(15, SubfileType.Other)]
        [InlineData(16, SubfileType.Level)]
        [InlineData(17, SubfileType.Overlay)]
        [InlineData(72, SubfileType.Level)]
        [InlineData(73, SubfileType.Other)]
        [InlineData(74, SubfileType.Cutscene)]
        [InlineData(75, SubfileType.Other)]
        [InlineData(96, SubfileType.Cutscene)]
        [InlineData(98, SubfileType.Other)]
        [InlineData(187, SubfileType.Other)]
        [InlineData(188, SubfileType.Flyover)]
        [InlineData(197, SubfileType.Flyover)]
        [InlineData(198, SubfileType.Other)]
        public void Type_Spyro2(short id, SubfileType expected)
        {
            Assert.Equal(expected, new Subfile(Game.Spyro2, id, 0, 0).Type);
        }

        [Theory]
        [InlineData(4, SubfileType.Other)]
        [InlineData(7, SubfileType.Cutscene)]
        [InlineData(8, SubfileType.Other)]
        [InlineData(67, SubfileType.Cutscene)]
        [InlineData(70, SubfileType.Other)]
        [InlineData(97, SubfileType.Other)]
        [InlineData(98, SubfileType.Level)]
        [InlineData(99, SubfileType.Overlay)]
        [InlineData(170, SubfileType.Level)]
        [InlineData(171, SubfileType.Other)]
        [InlineData(183, SubfileType.Other)]
        [InlineData(184, SubfileType.Flyover)]
        [InlineData(195, SubfileType.Flyover)]
        [InlineData(196, SubfileType.Other)]
        public void Type_Spyro3(short id, SubfileType expected)
        {
            Assert.Equal(expected, new Subfile(Game.Spyro3, id, 0, 0).Type);
        }

        [Theory]
        [InlineData(Game.Spyro1, 11, "11 - Artisans")]
        [InlineData(Game.Spyro2, 16, "16 - Summer Forest")]
        [InlineData(Game.Spyro3, 7, "7 - Title Screen")]
        public void DisplayName_Known(Game game, short id, string expected)
        {
            Assert.Equal(expected, new Subfile(game, id, 0, 0).DisplayName);
        }

        [Fact]
        public void DisplayName_UnknownUsesOffset()
        {
            Assert.Equal("1000 - 0x1F800", new Subfile(Game.Spyro1, 1000, 0x1F800, 0).DisplayName);
        }
    }
}

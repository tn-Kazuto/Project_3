using JamesThew.Shared.Contracts.Security;
using Xunit;

namespace backend.tests
{
    public class ProfanityGuardTests
    {
        [Theory]
        [InlineData("địt mẹ web lồn")]
        [InlineData("dit me web lon")]
        [InlineData("Đ.Ị.T mẹ")]
        [InlineData("đm cái web này")]
        [InlineData("vcl luôn")]
        [InlineData("con cac")]
        [InlineData("what the f*ck")]
        [InlineData("this is SHIT")]
        public void Blocks_Offensive_Text(string text)
        {
            Assert.True(ProfanityGuard.ContainsProfanity(text));
        }

        [Theory]
        [InlineData("Cho 1 lon sữa đặc vào nồi")]
        [InlineData("Gỏi bưởi tôm thịt")]
        [InlineData("Gỏi đu đủ bò khô")]
        [InlineData("Ướp các gia vị trong 30 phút")]
        [InlineData("Nấm shiitake xào bơ tỏi")]
        [InlineData("Classic cocktail with sea bass")]
        public void Allows_Culinary_Text(string text)
        {
            Assert.False(ProfanityGuard.ContainsProfanity(text));
        }

        [Fact]
        public void Checks_Multiple_Fields_And_Ignores_Nulls()
        {
            Assert.False(ProfanityGuard.ContainsProfanity(null, "", "Phở bò"));
            Assert.True(ProfanityGuard.ContainsProfanity("Phở bò", "đéo ngon"));
        }
    }
}

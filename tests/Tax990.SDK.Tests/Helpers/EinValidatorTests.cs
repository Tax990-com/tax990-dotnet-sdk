using Tax990.SDK.Helpers;

namespace Tax990.SDK.Tests.Helpers;

public class EinValidatorTests
{
    [Theory]
    [InlineData("123456789", true)]
    [InlineData("12-3456789", true)]
    [InlineData("12345678", false)]
    [InlineData("1234567890", false)]
    [InlineData("12-345678", false)]
    [InlineData("", false)]
    [InlineData("abcdefghi", false)]
    public void Validate_ReturnsExpected(string ein, bool expected)
    {
        Assert.Equal(expected, EinValidator.Validate(ein));
    }

    [Theory]
    [InlineData("123456789", "12-3456789")]
    [InlineData("12-3456789", "12-3456789")]
    public void Format_ReturnsFormattedEin(string input, string expected)
    {
        Assert.Equal(expected, EinValidator.Format(input));
    }

    [Fact]
    public void Format_ThrowsOnEmpty()
    {
        Assert.Throws<ArgumentException>(() => EinValidator.Format(""));
    }

    [Fact]
    public void Format_ThrowsOnInvalid()
    {
        Assert.Throws<ArgumentException>(() => EinValidator.Format("abc"));
    }
}

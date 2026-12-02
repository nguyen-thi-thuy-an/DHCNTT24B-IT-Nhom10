using LabDesk.Application.Auth;
using Xunit;

namespace LabDesk.UnitTests;

public class RefreshTokenTests
{
    [Fact]
    public void ValidateToken_ValidToken_DoesNotThrow()
    {
        var handler = new RefreshCommandHandler();

        var exception = Record.Exception(() => handler.ValidateToken("valid-refresh-token-123"));

        Assert.Null(exception);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void ValidateToken_EmptyOrWhitespaceToken_ThrowsArgumentException(string invalidToken)
    {
        var handler = new RefreshCommandHandler();

        Assert.Throws<ArgumentException>(() => handler.ValidateToken(invalidToken));
    }
}
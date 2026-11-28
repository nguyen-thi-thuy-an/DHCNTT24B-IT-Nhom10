namespace LabDesk.Application.Auth;

public record RefreshTokenCommand(string RefreshToken);
public record RefreshTokenResult(string NewAccessToken, string NewRefreshToken);

public class RefreshCommandHandler
{
    public void ValidateToken(string refreshToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            throw new ArgumentException("Refresh Token không hợp lệ hoặc bị trống.");
    }
}
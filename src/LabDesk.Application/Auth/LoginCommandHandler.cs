using LabDesk.Application.Common.Interfaces;
using LabDesk.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LabDesk.Application.Auth;

public record LoginCommand(string Username, string Password);
public record LoginResult(string AccessToken, string RefreshToken, string FullName, string Role);

public class LoginCommandHandler
{
    private readonly ILabDeskDbContext _context;

    public LoginCommandHandler(ILabDeskDbContext context)
    {
        _context = context;
    }

    public async Task<User> ValidateUserAsync(LoginCommand command)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Username == command.Username);

        if (user == null || user.PasswordHash != command.Password)
            throw new UnauthorizedAccessException("Sai tên đăng nhập hoặc mật khẩu.");

        if (!user.IsActive)
            throw new InvalidOperationException("Tài khoản này đã bị khóa.");

        return user;
    }
}
using LabDesk.Application.Auth;
using LabDesk.Application.Common.Interfaces;
using LabDesk.Domain.Entities;
using LabDesk.Domain.Enums;
using LabDesk.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LabDesk.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly ILabDeskDbContext _context;
    private readonly LoginCommandHandler _loginHandler;
    private readonly RefreshCommandHandler _refreshHandler;
    private readonly IJwtTokenService _jwtService;

    public AuthController(
        ILabDeskDbContext context, 
        LoginCommandHandler loginHandler, 
        RefreshCommandHandler refreshHandler, 
        IJwtTokenService jwtService)
    {
        _context = context;
        _loginHandler = loginHandler;
        _refreshHandler = refreshHandler;
        _jwtService = jwtService;
    }

    // 1. Đăng nhập hệ thống (Cấp Access Token & Refresh Token)
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginCommand command)
    {
        try
        {
            var user = await _loginHandler.ValidateUserAsync(command);
            var accessToken = _jwtService.GenerateAccessToken(user);
            var refreshToken = _jwtService.GenerateRefreshToken();

            return Ok(new LoginResult(accessToken, refreshToken, user.FullName, user.Role.ToString()));
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // 2. Làm mới Access Token bằng Refresh Token
    [HttpPost("refresh")]
    public IActionResult Refresh([FromBody] RefreshTokenCommand command)
    {
        try
        {
            _refreshHandler.ValidateToken(command.RefreshToken);
            var newRefreshToken = _jwtService.GenerateRefreshToken();

            return Ok(new RefreshTokenResult("mock_new_access_token", newRefreshToken));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // 3. Đăng ký tài khoản mới (Dành cho Sinh viên / Giảng viên)
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var exists = await _context.Users.AnyAsync(u => u.Username == request.Username);
        if (exists)
            return BadRequest(new { message = "Tên đăng nhập đã tồn tại." });

        var user = new User
        {
            Username = request.Username,
            PasswordHash = request.Password,
            FullName = request.FullName,
            Role = request.Role,
            IsActive = true
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Đăng ký tài khoản thành công!" });
    }
}

public record RegisterRequest(string Username, string Password, string FullName, Role Role);
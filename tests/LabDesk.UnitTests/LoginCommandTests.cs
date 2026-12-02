using LabDesk.Application.Auth;
using LabDesk.Domain.Entities;
using LabDesk.Domain.Enums;
using LabDesk.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace LabDesk.UnitTests;

public class LoginCommandTests
{
    private static LabDeskDbContext CreateInMemoryDb()
    {
        var options = new DbContextOptionsBuilder<LabDeskDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new LabDeskDbContext(options);
    }

    [Fact]
    public async Task ValidateUserAsync_ValidCredentials_ReturnsUser()
    {
        // Arrange
        using var context = CreateInMemoryDb();
        context.Users.Add(new User
        {
            Username = "thuyan",
            PasswordHash = "123456",
            FullName = "Nguyễn Thị Thúy An",
            Role = Role.Admin,
            IsActive = true
        });
        await context.SaveChangesAsync();

        var handler = new LoginCommandHandler(context);

        // Act
        var user = await handler.ValidateUserAsync(new LoginCommand("thuyan", "123456"));

        // Assert
        Assert.NotNull(user);
        Assert.Equal("thuyan", user.Username);
        Assert.Equal(Role.Admin, user.Role);
    }

    [Fact]
    public async Task ValidateUserAsync_WrongPassword_ThrowsUnauthorizedAccessException()
    {
        // Arrange
        using var context = CreateInMemoryDb();
        context.Users.Add(new User
        {
            Username = "thuyan",
            PasswordHash = "123456",
            FullName = "Nguyễn Thị Thúy An",
            Role = Role.Admin,
            IsActive = true
        });
        await context.SaveChangesAsync();

        var handler = new LoginCommandHandler(context);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            handler.ValidateUserAsync(new LoginCommand("thuyan", "sai_mat_khau")));
    }

    [Fact]
    public async Task ValidateUserAsync_InactiveUser_ThrowsInvalidOperationException()
    {
        // Arrange
        using var context = CreateInMemoryDb();
        context.Users.Add(new User
        {
            Username = "locked_user",
            PasswordHash = "123456",
            FullName = "Tài khoản bị khóa",
            Role = Role.Reporter,
            IsActive = false
        });
        await context.SaveChangesAsync();

        var handler = new LoginCommandHandler(context);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            handler.ValidateUserAsync(new LoginCommand("locked_user", "123456")));
    }
}
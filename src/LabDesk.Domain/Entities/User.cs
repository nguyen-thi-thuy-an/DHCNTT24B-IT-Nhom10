using LabDesk.Domain.Enums;

namespace LabDesk.Domain.Entities;

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Username { get; set; } = default!;      // Tên đăng nhập
    public string PasswordHash { get; set; } = default!;  // Mật khẩu
    public string FullName { get; set; } = default!;      // Họ tên
    public Role Role { get; set; }                        // Vai trò (Admin, Technician, Reporter)
    public bool IsActive { get; set; } = true;
}
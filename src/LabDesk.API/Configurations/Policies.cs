using LabDesk.Domain.Enums;
using Microsoft.AspNetCore.Authorization;

namespace LabDesk.API.Configurations;

public static class Policies
{
    public const string RequireAdmin = "RequireAdmin";
    public const string RequireTechnician = "RequireTechnician";
    public const string RequireReporter = "RequireReporter";

    public static void AddAppPolicies(this AuthorizationOptions options)
    {
        // 1. Chỉ Admin mới có quyền quản lý thiết bị, in tem QR
        options.AddPolicy(RequireAdmin, policy => 
            policy.RequireRole(Role.Admin.ToString()));

        // 2. Kỹ thuật viên hoặc Admin có quyền nhận và đổi trạng thái sửa máy
        options.AddPolicy(RequireTechnician, policy => 
            policy.RequireRole(Role.Technician.ToString(), Role.Admin.ToString()));

        // 3. Người báo hỏng (Giảng viên, sinh viên)
        options.AddPolicy(RequireReporter, policy => 
            policy.RequireRole(Role.Reporter.ToString(), Role.Admin.ToString()));
    }
}
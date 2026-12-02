using System.Text;
using LabDesk.API.Configurations;
using LabDesk.Application.Auth;
using LabDesk.Application.Common.Interfaces;
using LabDesk.Application.Devices;
using LabDesk.Domain.Entities;
using LabDesk.Domain.Enums;
using LabDesk.Infrastructure.Persistence;
using LabDesk.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// 1. Kết nối Database: Dùng PostgreSQL khi chạy Docker, tự động dùng InMemory nếu chạy thử trực tiếp
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<LabDeskDbContext>(options =>
{
    if (!string.IsNullOrWhiteSpace(connectionString))
        options.UseNpgsql(connectionString);
    else
        options.UseInMemoryDatabase("LabDeskLocalDb");
});
builder.Services.AddScoped<ILabDeskDbContext>(sp => sp.GetRequiredService<LabDeskDbContext>());

// 2. Đăng ký các Services & Handlers của STT 1
builder.Services.AddScoped<IQrLinkService, QrLinkService>();
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
builder.Services.AddScoped<ITicketStatsSource, EmptyTicketStatsSource>();
builder.Services.AddScoped<IStatisticsService, StatisticsService>();
builder.Services.AddScoped<DeviceHandlers>();
builder.Services.AddScoped<LoginCommandHandler>();
builder.Services.AddScoped<RefreshCommandHandler>();

// 3. Cấu hình xác thực JWT & Phân quyền Policies
var jwtKey = builder.Configuration["Jwt:Key"] ?? "LabDesk_Secret_Key_For_Jwt_Auth_Must_Be_Long_Enough_2026!";
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "LabDeskServer",
            ValidAudience = builder.Configuration["Jwt:Audience"] ?? "LabDeskClient",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization(options => options.AddAppPolicies());

// 4. Bật Controllers & Giao diện Swagger (có nút Authorize nhập JWT)
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "LabDesk API - DT17 Bao hong phong may",
        Version = "v1"
    });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Nhap Access Token vao day (khong can chu Bearer)"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// 5. Tự động tạo bảng Database & tài khoản mẫu cho 3 vai trò khi chạy
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<LabDeskDbContext>();
    db.Database.EnsureCreated();

    if (!db.Users.Any())
    {
        db.Users.AddRange(
            new User { Username = "admin", PasswordHash = "123456", FullName = "Quan tri vien", Role = Role.Admin },
            new User { Username = "ktv01", PasswordHash = "123456", FullName = "Ky thuat vien 01", Role = Role.Technician },
            new User { Username = "gv01", PasswordHash = "123456", FullName = "Giang vien 01", Role = Role.Reporter }
        );
        db.Devices.Add(new Device { DeviceCode = "PM01-PC01", LabRoom = "Phong may 01" });
        db.SaveChanges();
    }
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
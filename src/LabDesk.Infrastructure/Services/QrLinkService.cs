using LabDesk.Domain.Entities;
using Microsoft.Extensions.Configuration;

namespace LabDesk.Infrastructure.Services;

public interface IQrLinkService
{
    string GenerateReportUrl(Device device);
}

public class QrLinkService : IQrLinkService
{
    private readonly string _clientBaseUrl;

    public QrLinkService(IConfiguration configuration)
    {
        // Đọc đường dẫn web từ cấu hình, mặc định localhost:3000
        _clientBaseUrl = configuration["App:ClientBaseUrl"] ?? "http://localhost:3000";
    }

    public string GenerateReportUrl(Device device)
    {
        // Sinh link báo hỏng chứa token QR bảo mật và mã máy tính
        return $"{_clientBaseUrl}/report?qrToken={device.QrToken}&deviceCode={device.DeviceCode}";
    }
}
using LabDesk.Application.Common.Interfaces;
using LabDesk.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LabDesk.Application.Devices;

public record CreateDeviceDto(string DeviceCode, string LabRoom);
public record DeviceResponseDto(Guid Id, string DeviceCode, string LabRoom, string QrToken, bool IsActive);

public class DeviceHandlers
{
    private readonly ILabDeskDbContext _context;

    public DeviceHandlers(ILabDeskDbContext context)
    {
        _context = context;
    }

    // 1. Thêm máy tính mới vào phòng máy
    public async Task<DeviceResponseDto> CreateDeviceAsync(CreateDeviceDto dto)
    {
        var exists = await _context.Devices.AnyAsync(d => d.DeviceCode == dto.DeviceCode);
        if (exists)
            throw new InvalidOperationException($"Mã thiết bị '{dto.DeviceCode}' đã tồn tại trong phòng máy.");

        var device = new Device
        {
            DeviceCode = dto.DeviceCode,
            LabRoom = dto.LabRoom,
            IsActive = true
        };

        _context.Devices.Add(device);
        await _context.SaveChangesAsync();

        return new DeviceResponseDto(device.Id, device.DeviceCode, device.LabRoom, device.QrToken, device.IsActive);
    }

    // 2. Quét nhanh tem QR để lấy thông tin máy
    public async Task<DeviceResponseDto?> GetByQrTokenAsync(string qrToken)
    {
        var device = await _context.Devices
            .FirstOrDefaultAsync(d => d.QrToken == qrToken && d.IsActive);

        if (device == null) return null;

        return new DeviceResponseDto(device.Id, device.DeviceCode, device.LabRoom, device.QrToken, device.IsActive);
    }

    // 3. Lấy tất cả máy tính
    public async Task<List<DeviceResponseDto>> GetAllDevicesAsync()
    {
        return await _context.Devices
            .Select(d => new DeviceResponseDto(d.Id, d.DeviceCode, d.LabRoom, d.QrToken, d.IsActive))
            .ToListAsync();
    }
}
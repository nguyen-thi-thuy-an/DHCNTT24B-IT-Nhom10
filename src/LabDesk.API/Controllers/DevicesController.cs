using LabDesk.Application.Devices;
using LabDesk.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace LabDesk.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DevicesController : ControllerBase
{
    private readonly DeviceHandlers _handlers;
    private readonly IQrLinkService _qrService;

    public DevicesController(DeviceHandlers handlers, IQrLinkService qrService)
    {
        _handlers = handlers;
        _qrService = qrService;
    }

    // Sinh viên / Giảng viên quét mã QR mở nhanh form báo hỏng
    [HttpGet("quick-scan/{qrToken}")]
    public async Task<IActionResult> QuickScan(string qrToken)
    {
        var device = await _handlers.GetByQrTokenAsync(qrToken);
        if (device == null)
            return NotFound(new { message = "Thiết bị không tồn tại hoặc đã ngừng hoạt động." });

        return Ok(new
        {
            device.Id,
            device.DeviceCode,
            device.LabRoom,
            Message = "Quét tem QR thành công!"
        });
    }

    // Admin tạo thiết bị mới và nhận đường link dán tem QR
    [HttpPost]
    public async Task<IActionResult> CreateDevice([FromBody] CreateDeviceDto dto)
    {
        try
        {
            var device = await _handlers.CreateDeviceAsync(dto);
            return Ok(new
            {
                device,
                Message = "Tạo thiết bị thành công!"
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // Xem danh sách toàn bộ thiết bị
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var list = await _handlers.GetAllDevicesAsync();
        return Ok(list);
    }
}
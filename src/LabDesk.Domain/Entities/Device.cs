namespace LabDesk.Domain.Entities;

public class Device
{
    public Guid Id { get; set; } = Guid.NewGuid();
    
    // Mã thiết bị dán trên máy (Ví dụ: PM01-PC05)
    public string DeviceCode { get; set; } = default!; 
    
    // Phòng máy (Ví dụ: Phòng thực hành 01)
    public string LabRoom { get; set; } = default!;    
    
    // Mã định danh bảo mật cho tem QR (chống quét giả lập)
    public string QrToken { get; set; } = Guid.NewGuid().ToString("N"); 
    
    // Trạng thái máy còn hoạt động hay không
    public bool IsActive { get; set; } = true;
}
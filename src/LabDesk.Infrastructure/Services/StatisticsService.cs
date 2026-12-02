using LabDesk.Application.Common.Interfaces;
using LabDesk.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LabDesk.Infrastructure.Services;

public record TicketStatsItem(Guid DeviceId, string Status);
public record StatusCountDto(string Status, int Count);
public record TopBrokenDeviceDto(Guid DeviceId, string DeviceCode, string LabRoom, int BrokenCount);

public record TicketStatisticsSummaryDto(
    int TotalDevices,
    int TotalTickets,
    List<StatusCountDto> ByStatus,
    List<TopBrokenDeviceDto> TopBrokenDevices,
    DateTime GeneratedAt);

// Áp dụng Dependency Inversion (SOLID): tách nguồn dữ liệu Ticket để không bị phụ thuộc chéo khi làm việc nhóm
public interface ITicketStatsSource
{
    Task<List<TicketStatsItem>> GetTicketStatsAsync();
}

// Nguồn mặc định tạm thời khi bạn STT 2 chưa merge Ticket.cs
public class EmptyTicketStatsSource : ITicketStatsSource
{
    public Task<List<TicketStatsItem>> GetTicketStatsAsync()
        => Task.FromResult(new List<TicketStatsItem>());
}

public interface IStatisticsService
{
    Task<TicketStatisticsSummaryDto> GetSummaryAsync();
    TicketStatisticsSummaryDto BuildSummary(IEnumerable<Device> devices, IEnumerable<TicketStatsItem> tickets);
}

public class StatisticsService : IStatisticsService
{
    private readonly ILabDeskDbContext _context;
    private readonly ITicketStatsSource _ticketSource;

    public StatisticsService(ILabDeskDbContext context, ITicketStatsSource ticketSource)
    {
        _context = context;
        _ticketSource = ticketSource;
    }

    public async Task<TicketStatisticsSummaryDto> GetSummaryAsync()
    {
        var devices = await _context.Devices.AsNoTracking().ToListAsync();
        var tickets = await _ticketSource.GetTicketStatsAsync();
        return BuildSummary(devices, tickets);
    }

    public TicketStatisticsSummaryDto BuildSummary(
        IEnumerable<Device> devices,
        IEnumerable<TicketStatsItem> tickets)
    {
        var deviceList = devices.ToList();
        var ticketList = tickets.ToList();

        // 1. Thống kê số lượng phiếu theo từng trạng thái
        var byStatus = ticketList
            .GroupBy(t => t.Status)
            .Select(g => new StatusCountDto(g.Key, g.Count()))
            .OrderByDescending(x => x.Count)
            .ToList();

        // 2. Thống kê Top 5 thiết bị bị báo hỏng nhiều nhất
        var deviceMap = deviceList.ToDictionary(d => d.Id);
        var topBroken = ticketList
            .GroupBy(t => t.DeviceId)
            .Select(g =>
            {
                deviceMap.TryGetValue(g.Key, out var device);
                return new TopBrokenDeviceDto(
                    g.Key,
                    device?.DeviceCode ?? "Unknown",
                    device?.LabRoom ?? "Unknown",
                    g.Count());
            })
            .OrderByDescending(x => x.BrokenCount)
            .Take(5)
            .ToList();

        return new TicketStatisticsSummaryDto(
            deviceList.Count,
            ticketList.Count,
            byStatus,
            topBroken,
            DateTime.UtcNow);
    }
}
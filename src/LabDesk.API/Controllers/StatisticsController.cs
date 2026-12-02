using LabDesk.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace LabDesk.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StatisticsController : ControllerBase
{
    private readonly IStatisticsService _statisticsService;

    public StatisticsController(IStatisticsService statisticsService)
    {
        _statisticsService = statisticsService;
    }

    // Lấy thống kê tổng hợp phiếu theo trạng thái và top thiết bị hỏng nhiều
    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary()
    {
        var summary = await _statisticsService.GetSummaryAsync();
        return Ok(summary);
    }
}
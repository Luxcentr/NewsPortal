using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewsPortal.Application.Interfaces;

namespace NewsPortal.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Analyst")]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpGet("interactions.csv")]
    public async Task<IActionResult> GetCsvReport(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken ct)
    {
        var csvBytes = await _reportService.GenerateCsvReportAsync(from, to, ct);
        return File(csvBytes, "text/csv; charset=utf-8", $"interactions_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
    }
}
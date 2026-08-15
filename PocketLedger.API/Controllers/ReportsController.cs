using Microsoft.AspNetCore.Mvc;
using PocketLedger.API.Models;
using PocketLedger.Business.DTOs;
using PocketLedger.Business.Services;

namespace PocketLedger.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpGet("monthly")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<MonthlyReportDto>>>> GetMonthly(
        [FromQuery] int year,
        CancellationToken cancellationToken)
    {
        if (year < 2000 || year > 2100)
        {
            return BadRequest(ApiResponse.Fail("Year must be between 2000 and 2100."));
        }

        var data = await _reportService.GetMonthlyReportAsync(year, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<MonthlyReportDto>>.Ok(data));
    }

    [HttpGet("by-category")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<CategoryReportDto>>>> GetByCategory(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken cancellationToken)
    {
        var data = await _reportService.GetByCategoryReportAsync(from, to, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<CategoryReportDto>>.Ok(data));
    }
}

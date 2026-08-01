using LibraryManagement.Application.Analytics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Api.Controllers;

[ApiController]
[Route("api/reports")]
[Authorize(Policy = "LibraryStaff")]
public class ReportsController : ControllerBase
{
    private readonly IAnalyticsService _analyticsService;

    public ReportsController(IAnalyticsService analyticsService)
    {
        _analyticsService = analyticsService;
    }

    [HttpGet]
    public async Task<ActionResult<ReportsSummaryDto>> Get(
        [FromQuery] DateTime? startAtUtc,
        [FromQuery] DateTime? endAtUtc,
        CancellationToken cancellationToken)
    {
        return Ok(await _analyticsService.GetReportsAsync(
            startAtUtc, endAtUtc, cancellationToken));
    }
}

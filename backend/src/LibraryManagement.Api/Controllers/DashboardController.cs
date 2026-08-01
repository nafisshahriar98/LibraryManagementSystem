using LibraryManagement.Application.Analytics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Api.Controllers;

[ApiController]
[Route("api/dashboard")]
[Authorize(Policy = "LibraryStaff")]
public class DashboardController : ControllerBase
{
    private readonly IAnalyticsService _analyticsService;

    public DashboardController(IAnalyticsService analyticsService)
    {
        _analyticsService = analyticsService;
    }

    [HttpGet]
    public async Task<ActionResult<DashboardSummaryDto>> Get(
        CancellationToken cancellationToken)
    {
        return Ok(await _analyticsService.GetDashboardAsync(cancellationToken));
    }
}

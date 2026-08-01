namespace LibraryManagement.Application.Analytics;

public interface IAnalyticsService
{
    Task<DashboardSummaryDto> GetDashboardAsync(
        CancellationToken cancellationToken = default);

    Task<ReportsSummaryDto> GetReportsAsync(
        DateTime? startAtUtc,
        DateTime? endAtUtc,
        CancellationToken cancellationToken = default);
}

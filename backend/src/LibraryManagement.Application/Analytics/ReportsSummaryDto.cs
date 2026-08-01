namespace LibraryManagement.Application.Analytics;

public class ReportsSummaryDto
{
    public DateTime StartAtUtc { get; set; }
    public DateTime EndAtUtc { get; set; }
    public int TotalBorrowings { get; set; }
    public int TotalReturns { get; set; }
    public int NewMembers { get; set; }
    public int CurrentOverdueBooks { get; set; }
    public List<OverdueBorrowDto> OverdueBooks { get; set; } = [];
    public List<PopularBookDto> PopularBooks { get; set; } = [];
}

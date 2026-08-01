namespace LibraryManagement.Application.Analytics;

public class DashboardSummaryDto
{
    public int ActiveBranches { get; set; }
    public int TotalBooks { get; set; }
    public int TotalCopies { get; set; }
    public int AvailableCopies { get; set; }
    public int ActiveMembers { get; set; }
    public int ActiveBorrowings { get; set; }
    public int OverdueBorrowings { get; set; }
    public int ActiveReservations { get; set; }
}

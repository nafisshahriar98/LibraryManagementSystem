namespace LibraryManagement.Application.Analytics;

public class OverdueBorrowDto
{
    public Guid BorrowRecordId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public string MemberNumber { get; set; } = string.Empty;
    public string BookTitle { get; set; } = string.Empty;
    public DateTime DueAtUtc { get; set; }
    public int DaysOverdue { get; set; }
}

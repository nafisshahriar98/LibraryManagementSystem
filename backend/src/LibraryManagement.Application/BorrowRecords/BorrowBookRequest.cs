namespace LibraryManagement.Application.BorrowRecords;

public class BorrowBookRequest
{
    public Guid MemberId { get; set; }

    public Guid BookId { get; set; }

    public DateTime DueAtUtc { get; set; }
}
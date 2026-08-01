namespace LibraryManagement.Application.Analytics;

public class PopularBookDto
{
    public Guid BookId { get; set; }
    public string Title { get; set; } = string.Empty;
    public int BorrowCount { get; set; }
}

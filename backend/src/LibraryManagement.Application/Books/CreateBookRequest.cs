namespace LibraryManagement.Application.Books;

public class CreateBookRequest
{
    public string Title { get; set; } = string.Empty;

    public string Author { get; set; } = string.Empty;

    public string Isbn { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public Guid BranchId { get; set; }

    public int TotalCopies { get; set; }
}
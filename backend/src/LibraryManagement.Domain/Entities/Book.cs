namespace LibraryManagement.Domain.Entities;

public class Book
{
    public Guid Id { get; private set; }

    public string Title { get; private set; } = string.Empty;

    public string Author { get; private set; } = string.Empty;

    public string Isbn { get; private set; } = string.Empty;

    public string Category { get; private set; } = string.Empty;

    public Guid BranchId { get; private set; }

    public int TotalCopies { get; private set; }

    public int AvailableCopies { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    private Book()
    {
    }

    public Book(
        string title,
        string author,
        string isbn,
        string category,
        Guid branchId,
        int totalCopies)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException(
                "Book title is required.",
                nameof(title));
        }

        if (string.IsNullOrWhiteSpace(author))
        {
            throw new ArgumentException(
                "Book author is required.",
                nameof(author));
        }

        if (string.IsNullOrWhiteSpace(isbn))
        {
            throw new ArgumentException(
                "ISBN is required.",
                nameof(isbn));
        }

        if (string.IsNullOrWhiteSpace(category))
        {
            throw new ArgumentException(
                "Book category is required.",
                nameof(category));
        }

        if (branchId == Guid.Empty)
        {
            throw new ArgumentException(
                "A branch is required.",
                nameof(branchId));
        }

        if (totalCopies < 1)
        {
            throw new ArgumentException(
                "Total copies must be at least one.",
                nameof(totalCopies));
        }

        Id = Guid.NewGuid();
        Title = title.Trim();
        Author = author.Trim();
        Isbn = isbn.Trim();
        Category = category.Trim();
        BranchId = branchId;
        TotalCopies = totalCopies;
        AvailableCopies = totalCopies;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void BorrowCopy()
    {
        if (AvailableCopies <= 0)
        {
            throw new InvalidOperationException(
                "No copies are currently available.");
        }

        AvailableCopies--;
    }

    public void ReturnCopy()
    {
        if (AvailableCopies >= TotalCopies)
        {
            throw new InvalidOperationException(
                "All copies are already available.");
        }

        AvailableCopies++;
    }

    public void Update(
    string title,
    string author,
    string category,
    int totalCopies)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException(
                "Book title is required.",
                nameof(title));
        }

        if (string.IsNullOrWhiteSpace(author))
        {
            throw new ArgumentException(
                "Book author is required.",
                nameof(author));
        }

        if (string.IsNullOrWhiteSpace(category))
        {
            throw new ArgumentException(
                "Book category is required.",
                nameof(category));
        }

        if (totalCopies < 1)
        {
            throw new ArgumentException(
                "Total copies must be at least one.",
                nameof(totalCopies));
        }

        int borrowedCopies = TotalCopies - AvailableCopies;

        if (totalCopies < borrowedCopies)
        {
            throw new InvalidOperationException(
                "Total copies cannot be less than the number currently borrowed.");
        }

        Title = title.Trim();
        Author = author.Trim();
        Category = category.Trim();

        AvailableCopies += totalCopies - TotalCopies;
        TotalCopies = totalCopies;
    }
}
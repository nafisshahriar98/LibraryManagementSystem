namespace LibraryManagement.Domain.Entities;

public class BorrowRecord
{
    public Guid Id { get; private set; }

    public Guid MemberId { get; private set; }

    public Guid BookId { get; private set; }

    public DateTime BorrowedAtUtc { get; private set; }

    public DateTime DueAtUtc { get; private set; }

    public DateTime? ReturnedAtUtc { get; private set; }

    public bool IsReturned
    {
        get
        {
            return ReturnedAtUtc.HasValue;
        }
    }

    private BorrowRecord()
    {
    }

    public BorrowRecord(
        Guid memberId,
        Guid bookId,
        DateTime borrowedAtUtc,
        DateTime dueAtUtc)
    {
        if (memberId == Guid.Empty)
        {
            throw new ArgumentException(
                "A member is required.",
                nameof(memberId));
        }

        if (bookId == Guid.Empty)
        {
            throw new ArgumentException(
                "A book is required.",
                nameof(bookId));
        }

        if (dueAtUtc <= borrowedAtUtc)
        {
            throw new ArgumentException(
                "The due date must be after the borrowed date.",
                nameof(dueAtUtc));
        }

        Id = Guid.NewGuid();
        MemberId = memberId;
        BookId = bookId;
        BorrowedAtUtc = borrowedAtUtc;
        DueAtUtc = dueAtUtc;
        ReturnedAtUtc = null;
    }

    public void Return(DateTime returnedAtUtc)
    {
        if (IsReturned)
        {
            throw new InvalidOperationException(
                "This book has already been returned.");
        }

        if (returnedAtUtc < BorrowedAtUtc)
        {
            throw new ArgumentException(
                "The return date cannot be before the borrowed date.",
                nameof(returnedAtUtc));
        }

        ReturnedAtUtc = returnedAtUtc;
    }

    public bool IsOverdue(DateTime currentUtc)
    {
        return !IsReturned && currentUtc > DueAtUtc;
    }
}
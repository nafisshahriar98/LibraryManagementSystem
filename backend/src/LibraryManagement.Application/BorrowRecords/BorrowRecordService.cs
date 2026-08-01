using LibraryManagement.Application.Common.Interfaces;
using LibraryManagement.Domain.Entities;

namespace LibraryManagement.Application.BorrowRecords;

public class BorrowRecordService : IBorrowRecordService
{
    private readonly IBorrowRecordRepository _borrowRecordRepository;
    private readonly IMemberRepository _memberRepository;
    private readonly IBookRepository _bookRepository;
    private readonly IBranchRepository _branchRepository;

    public BorrowRecordService(
        IBorrowRecordRepository borrowRecordRepository,
        IMemberRepository memberRepository,
        IBookRepository bookRepository,
        IBranchRepository branchRepository)
    {
        _borrowRecordRepository = borrowRecordRepository;
        _memberRepository = memberRepository;
        _bookRepository = bookRepository;
        _branchRepository = branchRepository;
    }

    public async Task<List<BorrowRecordDto>> GetAllAsync(
        string? search,
        CancellationToken cancellationToken = default)
    {
        return await _borrowRecordRepository.GetAllAsync(
            search,
            cancellationToken);
    }

    public async Task<BorrowRecordDto> BorrowAsync(
        BorrowBookRequest request,
        CancellationToken cancellationToken = default)
    {
        Member? member = await _memberRepository.GetByIdAsync(
            request.MemberId,
            cancellationToken);

        if (member is null)
        {
            throw new InvalidOperationException(
                "The selected member does not exist.");
        }

        if (!member.IsActive)
        {
            throw new InvalidOperationException(
                "An inactive member cannot borrow books.");
        }

        Book? book = await _bookRepository.GetByIdAsync(
            request.BookId,
            cancellationToken);

        if (book is null)
        {
            throw new InvalidOperationException(
                "The selected book does not exist.");
        }

        Branch? branch = await _branchRepository.GetByIdAsync(
            book.BranchId,
            cancellationToken);

        if (branch is null || !branch.IsActive)
        {
            throw new InvalidOperationException(
                "Books cannot be borrowed from an inactive branch.");
        }

        bool alreadyBorrowed =
            await _borrowRecordRepository.HasActiveBorrowingAsync(
                member.Id,
                book.Id,
                cancellationToken);

        if (alreadyBorrowed)
        {
            throw new InvalidOperationException(
                "This member has already borrowed this book.");
        }

        DateTime borrowedAtUtc = DateTime.UtcNow;

        DateTime dueAtUtc = request.DueAtUtc.Kind == DateTimeKind.Utc
            ? request.DueAtUtc
            : request.DueAtUtc.ToUniversalTime();

        var borrowRecord = new BorrowRecord(
            member.Id,
            book.Id,
            borrowedAtUtc,
            dueAtUtc);

        book.BorrowCopy();

        await _borrowRecordRepository.AddAsync(
            borrowRecord,
            cancellationToken);

        await _borrowRecordRepository.SaveChangesAsync(
            cancellationToken);

        return new BorrowRecordDto
        {
            Id = borrowRecord.Id,
            MemberId = member.Id,
            MemberNumber = member.MemberNumber,
            MemberName = member.FullName,
            BookId = book.Id,
            BookTitle = book.Title,
            Isbn = book.Isbn,
            BorrowedAtUtc = borrowRecord.BorrowedAtUtc,
            DueAtUtc = borrowRecord.DueAtUtc,
            ReturnedAtUtc = null,
            Status = "Borrowed"
        };
    }

    public async Task<bool> ReturnAsync(
        Guid borrowRecordId,
        CancellationToken cancellationToken = default)
    {
        BorrowRecord? borrowRecord =
            await _borrowRecordRepository.GetByIdAsync(
                borrowRecordId,
                cancellationToken);

        if (borrowRecord is null)
        {
            return false;
        }

        Book? book = await _bookRepository.GetByIdAsync(
            borrowRecord.BookId,
            cancellationToken);

        if (book is null)
        {
            throw new InvalidOperationException(
                "The borrowed book no longer exists.");
        }

        DateTime returnedAtUtc = DateTime.UtcNow;

        borrowRecord.Return(returnedAtUtc);
        book.ReturnCopy();

        await _borrowRecordRepository.SaveChangesAsync(
            cancellationToken);

        return true;
    }
}
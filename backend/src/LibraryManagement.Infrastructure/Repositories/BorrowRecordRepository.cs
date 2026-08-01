using LibraryManagement.Application.BorrowRecords;
using LibraryManagement.Application.Common.Interfaces;
using LibraryManagement.Domain.Entities;
using LibraryManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Infrastructure.Repositories;

public class BorrowRecordRepository : IBorrowRecordRepository
{
    private readonly LibraryDbContext _dbContext;

    public BorrowRecordRepository(LibraryDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<BorrowRecordDto>> GetAllAsync(
        string? search,
        CancellationToken cancellationToken = default)
    {
        DateTime utcNow = DateTime.UtcNow;

        var query =
            from record in _dbContext.BorrowRecords.AsNoTracking()
            join member in _dbContext.Members
                on record.MemberId equals member.Id
            join book in _dbContext.Books
                on record.BookId equals book.Id
            select new
            {
                Record = record,
                Member = member,
                Book = book
            };

        if (!string.IsNullOrWhiteSpace(search))
        {
            string pattern = $"%{search.Trim()}%";

            query = query.Where(item =>
                EF.Functions.ILike(
                    item.Member.FullName,
                    pattern) ||
                EF.Functions.ILike(
                    item.Member.MemberNumber,
                    pattern) ||
                EF.Functions.ILike(
                    item.Book.Title,
                    pattern) ||
                EF.Functions.ILike(
                    item.Book.Isbn,
                    pattern));
        }

        return await query
            .OrderByDescending(item => item.Record.BorrowedAtUtc)
            .Select(item => new BorrowRecordDto
            {
                Id = item.Record.Id,
                MemberId = item.Member.Id,
                MemberNumber = item.Member.MemberNumber,
                MemberName = item.Member.FullName,
                BookId = item.Book.Id,
                BookTitle = item.Book.Title,
                Isbn = item.Book.Isbn,
                BorrowedAtUtc = item.Record.BorrowedAtUtc,
                DueAtUtc = item.Record.DueAtUtc,
                ReturnedAtUtc = item.Record.ReturnedAtUtc,
                Status = item.Record.ReturnedAtUtc.HasValue
                    ? "Returned"
                    : item.Record.DueAtUtc < utcNow
                        ? "Overdue"
                        : "Borrowed"
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<BorrowRecord?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.BorrowRecords
            .FirstOrDefaultAsync(
                record => record.Id == id,
                cancellationToken);
    }

    public async Task<bool> HasActiveBorrowingAsync(
        Guid memberId,
        Guid bookId,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.BorrowRecords.AnyAsync(
            record =>
                record.MemberId == memberId &&
                record.BookId == bookId &&
                !record.ReturnedAtUtc.HasValue,
            cancellationToken);
    }

    public async Task AddAsync(
        BorrowRecord borrowRecord,
        CancellationToken cancellationToken = default)
    {
        await _dbContext.BorrowRecords.AddAsync(
            borrowRecord,
            cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
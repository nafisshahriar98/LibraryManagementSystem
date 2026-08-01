using LibraryManagement.Application.Analytics;
using LibraryManagement.Domain.Enums;
using LibraryManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Infrastructure.Analytics;

public class AnalyticsService : IAnalyticsService
{
    private readonly LibraryDbContext _dbContext;

    public AnalyticsService(LibraryDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<DashboardSummaryDto> GetDashboardAsync(
        CancellationToken cancellationToken = default)
    {
        DateTime utcNow = DateTime.UtcNow;

        return new DashboardSummaryDto
        {
            ActiveBranches = await _dbContext.Branches.CountAsync(
                branch => branch.IsActive, cancellationToken),
            TotalBooks = await _dbContext.Books.CountAsync(cancellationToken),
            TotalCopies = await _dbContext.Books.SumAsync(
                book => (int?)book.TotalCopies, cancellationToken) ?? 0,
            AvailableCopies = await _dbContext.Books.SumAsync(
                book => (int?)book.AvailableCopies, cancellationToken) ?? 0,
            ActiveMembers = await _dbContext.Members.CountAsync(
                member => member.IsActive, cancellationToken),
            ActiveBorrowings = await _dbContext.BorrowRecords.CountAsync(
                record => !record.ReturnedAtUtc.HasValue, cancellationToken),
            OverdueBorrowings = await _dbContext.BorrowRecords.CountAsync(
                record => !record.ReturnedAtUtc.HasValue && record.DueAtUtc < utcNow,
                cancellationToken),
            ActiveReservations = await _dbContext.Reservations.CountAsync(
                reservation =>
                    reservation.Status == ReservationStatus.Waiting ||
                    reservation.Status == ReservationStatus.Ready,
                cancellationToken)
        };
    }

    public async Task<ReportsSummaryDto> GetReportsAsync(
        DateTime? startAtUtc,
        DateTime? endAtUtc,
        CancellationToken cancellationToken = default)
    {
        DateTime utcNow = DateTime.UtcNow;
        DateTime start = NormalizeUtc(startAtUtc) ??
            new DateTime(utcNow.Year, utcNow.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        DateTime end = NormalizeUtc(endAtUtc) ?? utcNow;

        if (end < start)
        {
            throw new ArgumentException("The end date must be after the start date.");
        }

        List<OverdueBorrowDto> overdueBooks = await (
            from record in _dbContext.BorrowRecords.AsNoTracking()
            join member in _dbContext.Members on record.MemberId equals member.Id
            join book in _dbContext.Books on record.BookId equals book.Id
            where !record.ReturnedAtUtc.HasValue && record.DueAtUtc < utcNow
            orderby record.DueAtUtc
            select new OverdueBorrowDto
            {
                BorrowRecordId = record.Id,
                MemberName = member.FullName,
                MemberNumber = member.MemberNumber,
                BookTitle = book.Title,
                DueAtUtc = record.DueAtUtc
            }).ToListAsync(cancellationToken);

        // Date subtraction is calculated in C# after loading the records. This
        // keeps the database query simple and works consistently with PostgreSQL.
        foreach (OverdueBorrowDto overdueBook in overdueBooks)
        {
            overdueBook.DaysOverdue = (int)(utcNow - overdueBook.DueAtUtc).TotalDays;
        }

        List<PopularBookDto> popularBooks = await (
            from record in _dbContext.BorrowRecords.AsNoTracking()
            join book in _dbContext.Books.AsNoTracking() on record.BookId equals book.Id
            where record.BorrowedAtUtc >= start && record.BorrowedAtUtc <= end
            group record by new { book.Id, book.Title } into bookBorrowings
            orderby bookBorrowings.Count() descending
            select new PopularBookDto
            {
                BookId = bookBorrowings.Key.Id,
                Title = bookBorrowings.Key.Title,
                BorrowCount = bookBorrowings.Count()
            }).Take(5).ToListAsync(cancellationToken);

        return new ReportsSummaryDto
        {
            StartAtUtc = start,
            EndAtUtc = end,
            TotalBorrowings = await _dbContext.BorrowRecords.CountAsync(
                record => record.BorrowedAtUtc >= start && record.BorrowedAtUtc <= end,
                cancellationToken),
            TotalReturns = await _dbContext.BorrowRecords.CountAsync(
                record => record.ReturnedAtUtc.HasValue &&
                          record.ReturnedAtUtc.Value >= start &&
                          record.ReturnedAtUtc.Value <= end,
                cancellationToken),
            NewMembers = await _dbContext.Members.CountAsync(
                member => member.CreatedAtUtc >= start && member.CreatedAtUtc <= end,
                cancellationToken),
            CurrentOverdueBooks = overdueBooks.Count,
            OverdueBooks = overdueBooks,
            PopularBooks = popularBooks
        };
    }

    private static DateTime? NormalizeUtc(DateTime? value)
    {
        if (!value.HasValue)
        {
            return null;
        }

        return value.Value.Kind == DateTimeKind.Utc
            ? value.Value
            : value.Value.ToUniversalTime();
    }
}

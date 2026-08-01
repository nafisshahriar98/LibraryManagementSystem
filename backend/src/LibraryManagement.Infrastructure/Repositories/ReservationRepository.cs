using LibraryManagement.Application.Common.Interfaces;
using LibraryManagement.Application.Reservations;
using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Enums;
using LibraryManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Infrastructure.Repositories;

public class ReservationRepository : IReservationRepository
{
    private readonly LibraryDbContext _dbContext;

    public ReservationRepository(LibraryDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<ReservationDto>> GetAllAsync(
        string? search,
        CancellationToken cancellationToken = default)
    {
        var query =
            from reservation in _dbContext.Reservations.AsNoTracking()
            join member in _dbContext.Members
                on reservation.MemberId equals member.Id
            join book in _dbContext.Books
                on reservation.BookId equals book.Id
            select new
            {
                Reservation = reservation,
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
            .OrderBy(item => item.Book.Title)
            .ThenBy(item => item.Reservation.QueuePosition)
            .Select(item => new ReservationDto
            {
                Id = item.Reservation.Id,
                MemberId = item.Member.Id,
                MemberNumber = item.Member.MemberNumber,
                MemberName = item.Member.FullName,
                BookId = item.Book.Id,
                BookTitle = item.Book.Title,
                Isbn = item.Book.Isbn,
                RequestedAtUtc = item.Reservation.RequestedAtUtc,
                QueuePosition = item.Reservation.QueuePosition,
                Status =
                    item.Reservation.Status == ReservationStatus.Waiting
                        ? "Waiting"
                        : item.Reservation.Status == ReservationStatus.Ready
                            ? "Ready"
                            : item.Reservation.Status ==
                              ReservationStatus.Fulfilled
                                ? "Fulfilled"
                                : "Cancelled"
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<Reservation?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Reservations
            .FirstOrDefaultAsync(
                reservation => reservation.Id == id,
                cancellationToken);
    }

    public async Task<List<Reservation>> GetActiveForBookAsync(
        Guid bookId,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Reservations
            .Where(reservation =>
                reservation.BookId == bookId &&
                (reservation.Status == ReservationStatus.Waiting ||
                 reservation.Status == ReservationStatus.Ready))
            .OrderBy(reservation => reservation.QueuePosition)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> HasActiveReservationAsync(
        Guid memberId,
        Guid bookId,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Reservations.AnyAsync(
            reservation =>
                reservation.MemberId == memberId &&
                reservation.BookId == bookId &&
                (reservation.Status == ReservationStatus.Waiting ||
                 reservation.Status == ReservationStatus.Ready),
            cancellationToken);
    }

    public async Task AddAsync(
        Reservation reservation,
        CancellationToken cancellationToken = default)
    {
        await _dbContext.Reservations.AddAsync(
            reservation,
            cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
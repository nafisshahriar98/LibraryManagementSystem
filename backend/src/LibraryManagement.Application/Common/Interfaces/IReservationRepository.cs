using LibraryManagement.Application.Reservations;
using LibraryManagement.Domain.Entities;

namespace LibraryManagement.Application.Common.Interfaces;

public interface IReservationRepository
{
    Task<List<ReservationDto>> GetAllAsync(
        string? search,
        CancellationToken cancellationToken = default);

    Task<Reservation?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<List<Reservation>> GetActiveForBookAsync(
        Guid bookId,
        CancellationToken cancellationToken = default);

    Task<bool> HasActiveReservationAsync(
        Guid memberId,
        Guid bookId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        Reservation reservation,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
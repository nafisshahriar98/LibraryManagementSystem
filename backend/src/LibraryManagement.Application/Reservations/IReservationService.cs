namespace LibraryManagement.Application.Reservations;

public interface IReservationService
{
    Task<List<ReservationDto>> GetAllAsync(
        string? search,
        CancellationToken cancellationToken = default);

    Task<ReservationDto> CreateAsync(
        CreateReservationRequest request,
        CancellationToken cancellationToken = default);

    Task<bool> MarkReadyAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<bool> FulfillAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<bool> CancelAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}
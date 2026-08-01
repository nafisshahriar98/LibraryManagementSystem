using LibraryManagement.Application.Common.Interfaces;
using LibraryManagement.Domain.Entities;

namespace LibraryManagement.Application.Reservations;

public class ReservationService : IReservationService
{
    private readonly IReservationRepository _reservationRepository;
    private readonly IMemberRepository _memberRepository;
    private readonly IBookRepository _bookRepository;

    public ReservationService(
        IReservationRepository reservationRepository,
        IMemberRepository memberRepository,
        IBookRepository bookRepository)
    {
        _reservationRepository = reservationRepository;
        _memberRepository = memberRepository;
        _bookRepository = bookRepository;
    }

    public async Task<List<ReservationDto>> GetAllAsync(
        string? search,
        CancellationToken cancellationToken = default)
    {
        return await _reservationRepository.GetAllAsync(
            search,
            cancellationToken);
    }

    public async Task<ReservationDto> CreateAsync(
        CreateReservationRequest request,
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
                "An inactive member cannot reserve books.");
        }

        Book? book = await _bookRepository.GetByIdAsync(
            request.BookId,
            cancellationToken);

        if (book is null)
        {
            throw new InvalidOperationException(
                "The selected book does not exist.");
        }

        if (book.AvailableCopies > 0)
        {
            throw new InvalidOperationException(
                "This book is available and can be borrowed directly.");
        }

        bool alreadyReserved =
            await _reservationRepository.HasActiveReservationAsync(
                member.Id,
                book.Id,
                cancellationToken);

        if (alreadyReserved)
        {
            throw new InvalidOperationException(
                "This member already has an active reservation.");
        }

        List<Reservation> activeQueue =
            await _reservationRepository.GetActiveForBookAsync(
                book.Id,
                cancellationToken);

        int queuePosition = activeQueue.Count + 1;

        var reservation = new Reservation(
            member.Id,
            book.Id,
            DateTime.UtcNow,
            queuePosition);

        await _reservationRepository.AddAsync(
            reservation,
            cancellationToken);

        await _reservationRepository.SaveChangesAsync(
            cancellationToken);

        return new ReservationDto
        {
            Id = reservation.Id,
            MemberId = member.Id,
            MemberNumber = member.MemberNumber,
            MemberName = member.FullName,
            BookId = book.Id,
            BookTitle = book.Title,
            Isbn = book.Isbn,
            RequestedAtUtc = reservation.RequestedAtUtc,
            QueuePosition = reservation.QueuePosition,
            Status = reservation.Status.ToString()
        };
    }

    public async Task<bool> MarkReadyAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        Reservation? reservation =
            await _reservationRepository.GetByIdAsync(
                id,
                cancellationToken);

        if (reservation is null)
        {
            return false;
        }

        List<Reservation> activeQueue =
            await _reservationRepository.GetActiveForBookAsync(
                reservation.BookId,
                cancellationToken);

        Reservation? firstReservation =
            activeQueue.FirstOrDefault();

        if (firstReservation?.Id != reservation.Id)
        {
            throw new InvalidOperationException(
                "Only the first reservation in the queue can be marked ready.");
        }

        reservation.MarkReady();

        await _reservationRepository.SaveChangesAsync(
            cancellationToken);

        return true;
    }

    public async Task<bool> FulfillAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        Reservation? reservation =
            await _reservationRepository.GetByIdAsync(
                id,
                cancellationToken);

        if (reservation is null)
        {
            return false;
        }

        List<Reservation> activeQueue =
            await _reservationRepository.GetActiveForBookAsync(
                reservation.BookId,
                cancellationToken);

        reservation.Fulfill();
        RecalculateQueue(activeQueue, reservation.Id);

        await _reservationRepository.SaveChangesAsync(
            cancellationToken);

        return true;
    }

    public async Task<bool> CancelAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        Reservation? reservation =
            await _reservationRepository.GetByIdAsync(
                id,
                cancellationToken);

        if (reservation is null)
        {
            return false;
        }

        List<Reservation> activeQueue =
            await _reservationRepository.GetActiveForBookAsync(
                reservation.BookId,
                cancellationToken);

        reservation.Cancel();
        RecalculateQueue(activeQueue, reservation.Id);

        await _reservationRepository.SaveChangesAsync(
            cancellationToken);

        return true;
    }

    private static void RecalculateQueue(
        List<Reservation> activeQueue,
        Guid removedReservationId)
    {
        List<Reservation> remainingReservations = activeQueue
            .Where(reservation =>
                reservation.Id != removedReservationId)
            .OrderBy(reservation => reservation.QueuePosition)
            .ToList();

        for (int index = 0;
             index < remainingReservations.Count;
             index++)
        {
            int newPosition = index + 1;

            remainingReservations[index]
                .UpdateQueuePosition(newPosition);
        }
    }
}
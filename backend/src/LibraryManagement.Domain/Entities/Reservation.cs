using LibraryManagement.Domain.Enums;

namespace LibraryManagement.Domain.Entities;

public class Reservation
{
    public Guid Id { get; private set; }

    public Guid MemberId { get; private set; }

    public Guid BookId { get; private set; }

    public DateTime RequestedAtUtc { get; private set; }

    public int QueuePosition { get; private set; }

    public ReservationStatus Status { get; private set; }

    private Reservation()
    {
    }

    public Reservation(
        Guid memberId,
        Guid bookId,
        DateTime requestedAtUtc,
        int queuePosition)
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

        if (queuePosition < 1)
        {
            throw new ArgumentException(
                "Queue position must be at least one.",
                nameof(queuePosition));
        }

        Id = Guid.NewGuid();
        MemberId = memberId;
        BookId = bookId;
        RequestedAtUtc = requestedAtUtc;
        QueuePosition = queuePosition;
        Status = ReservationStatus.Waiting;
    }

    public void UpdateQueuePosition(int newPosition)
    {
        if (newPosition < 1)
        {
            throw new ArgumentException(
                "Queue position must be at least one.",
                nameof(newPosition));
        }

        if (Status == ReservationStatus.Cancelled ||
            Status == ReservationStatus.Fulfilled)
        {
            throw new InvalidOperationException(
                "A completed reservation cannot change position.");
        }

        QueuePosition = newPosition;
    }

    public void MarkReady()
    {
        if (Status != ReservationStatus.Waiting)
        {
            throw new InvalidOperationException(
                "Only a waiting reservation can be marked ready.");
        }

        Status = ReservationStatus.Ready;
    }

    public void Fulfill()
    {
        if (Status != ReservationStatus.Ready)
        {
            throw new InvalidOperationException(
                "Only a ready reservation can be fulfilled.");
        }

        Status = ReservationStatus.Fulfilled;
    }

    public void Cancel()
    {
        if (Status == ReservationStatus.Fulfilled)
        {
            throw new InvalidOperationException(
                "A fulfilled reservation cannot be cancelled.");
        }

        if (Status == ReservationStatus.Cancelled)
        {
            throw new InvalidOperationException(
                "This reservation is already cancelled.");
        }

        Status = ReservationStatus.Cancelled;
    }
}
namespace LibraryManagement.Application.Reservations;

public class ReservationDto
{
    public Guid Id { get; set; }

    public Guid MemberId { get; set; }

    public string MemberNumber { get; set; } = string.Empty;

    public string MemberName { get; set; } = string.Empty;

    public Guid BookId { get; set; }

    public string BookTitle { get; set; } = string.Empty;

    public string Isbn { get; set; } = string.Empty;

    public DateTime RequestedAtUtc { get; set; }

    public int QueuePosition { get; set; }

    public string Status { get; set; } = string.Empty;
}
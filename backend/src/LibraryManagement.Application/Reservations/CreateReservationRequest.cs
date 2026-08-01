namespace LibraryManagement.Application.Reservations;

public class CreateReservationRequest
{
    public Guid MemberId { get; set; }

    public Guid BookId { get; set; }
}
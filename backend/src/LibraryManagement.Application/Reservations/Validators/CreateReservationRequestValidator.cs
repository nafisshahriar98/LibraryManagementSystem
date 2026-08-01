using FluentValidation;

namespace LibraryManagement.Application.Reservations.Validators;

public class CreateReservationRequestValidator
    : AbstractValidator<CreateReservationRequest>
{
    public CreateReservationRequestValidator()
    {
        RuleFor(request => request.MemberId)
            .NotEmpty();

        RuleFor(request => request.BookId)
            .NotEmpty();
    }
}
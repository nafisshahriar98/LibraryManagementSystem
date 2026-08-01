using FluentValidation;

namespace LibraryManagement.Application.BorrowRecords.Validators;

public class BorrowBookRequestValidator
    : AbstractValidator<BorrowBookRequest>
{
    public BorrowBookRequestValidator()
    {
        RuleFor(request => request.MemberId)
            .NotEmpty();

        RuleFor(request => request.BookId)
            .NotEmpty();

        RuleFor(request => request.DueAtUtc)
            .Must(dueAtUtc => dueAtUtc > DateTime.UtcNow)
            .WithMessage("The due date must be in the future.");
    }
}
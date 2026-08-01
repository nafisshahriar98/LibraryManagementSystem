using FluentValidation;

namespace LibraryManagement.Application.Books.Validators;

public class CreateBookRequestValidator
    : AbstractValidator<CreateBookRequest>
{
    public CreateBookRequestValidator()
    {
        RuleFor(request => request.Title)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(request => request.Author)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(request => request.Isbn)
            .NotEmpty()
            .MaximumLength(20);

        RuleFor(request => request.Category)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(request => request.BranchId)
            .NotEmpty();

        RuleFor(request => request.TotalCopies)
            .GreaterThan(0);
    }
}

public class UpdateBookRequestValidator
    : AbstractValidator<UpdateBookRequest>
{
    public UpdateBookRequestValidator()
    {
        RuleFor(request => request.Title)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(request => request.Author)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(request => request.Category)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(request => request.TotalCopies)
            .GreaterThan(0);
    }
}
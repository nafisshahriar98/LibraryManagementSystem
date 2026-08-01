using FluentValidation;

namespace LibraryManagement.Application.Branches.Validators;

public class CreateBranchRequestValidator
    : AbstractValidator<CreateBranchRequest>
{
    public CreateBranchRequestValidator()
    {
        RuleFor(request => request.Name)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(request => request.Code)
            .NotEmpty()
            .MaximumLength(20);

        RuleFor(request => request.Address)
            .NotEmpty()
            .MaximumLength(300);

        RuleFor(request => request.Phone)
            .NotEmpty()
            .MaximumLength(30);
    }
}

public class UpdateBranchRequestValidator
    : AbstractValidator<UpdateBranchRequest>
{
    public UpdateBranchRequestValidator()
    {
        RuleFor(request => request.Name)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(request => request.Address)
            .NotEmpty()
            .MaximumLength(300);

        RuleFor(request => request.Phone)
            .NotEmpty()
            .MaximumLength(30);
    }
}
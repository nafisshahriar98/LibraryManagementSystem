using FluentValidation;

namespace LibraryManagement.Application.Members.Validators;

public class CreateMemberRequestValidator
    : AbstractValidator<CreateMemberRequest>
{
    public CreateMemberRequestValidator()
    {
        RuleFor(request => request.MemberNumber)
            .NotEmpty()
            .MaximumLength(30);

        RuleFor(request => request.FullName)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(request => request.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(200);

        RuleFor(request => request.Phone)
            .NotEmpty()
            .MaximumLength(30);
    }
}

public class UpdateMemberRequestValidator
    : AbstractValidator<UpdateMemberRequest>
{
    public UpdateMemberRequestValidator()
    {
        RuleFor(request => request.FullName)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(request => request.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(200);

        RuleFor(request => request.Phone)
            .NotEmpty()
            .MaximumLength(30);
    }
}
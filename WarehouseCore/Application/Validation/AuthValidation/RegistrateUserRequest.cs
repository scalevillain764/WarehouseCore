using FluentValidation;
using Application.Auth.Requests;
public class RegistrateUserValidator : AbstractValidator<RegistrateUserRequest>
{
    public RegistrateUserValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("This field is required")
            .MaximumLength(50).WithMessage("Max length is 50");

        RuleFor(x => x.SecondName)
            .NotEmpty().WithMessage("This field is required")
            .MaximumLength(50).WithMessage("Max length is 50");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("This field is required")
            .MaximumLength(50).WithMessage("Max length is 50");

        RuleFor(x => x.Type)
            .NotNull().WithMessage("This field is required")
            .IsInEnum().WithMessage("Unknown user type");
    }
}
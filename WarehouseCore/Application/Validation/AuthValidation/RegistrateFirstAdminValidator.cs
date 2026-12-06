using Application.Auth.Requests;
using FluentValidation;
namespace Application.Validation.Auth;

public class RegistrateFirstAdminValidator : AbstractValidator<RegistrateFirstAdminRequest>
{
    public RegistrateFirstAdminValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("This field can not be empty")
            .MaximumLength(50).WithMessage("Max length is 50");

        RuleFor(x => x.SecondName)
            .NotEmpty().WithMessage("This field can not be empty")
            .MaximumLength(50).WithMessage("Max length is 50");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("This field can not be empty")
            .MaximumLength(50).WithMessage("Max length is 50");
    }
}
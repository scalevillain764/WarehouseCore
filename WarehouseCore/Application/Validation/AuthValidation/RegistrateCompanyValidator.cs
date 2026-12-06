using FluentValidation;
using Application.Auth.Requests;
public class RegistrateCompanyValidator : AbstractValidator<RegistrateCompanyRequest>
{
    public RegistrateCompanyValidator()
    {
        RuleFor(x => x.CompanyName)
           .NotEmpty().WithMessage("This field can not be empty")
           .MaximumLength(50).WithMessage("Max length is 50");

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("This field can not be empty");

        RuleFor(x => x.adminRequest.FirstName)
            .NotEmpty().WithMessage("This field can not be empty")
            .MaximumLength(50).WithMessage("Max length is 50");

        RuleFor(x => x.adminRequest.SecondName)
            .NotEmpty().WithMessage("This field can not be empty")
            .MaximumLength(50).WithMessage("Max length is 50");

        RuleFor(x => x.adminRequest.Password)
            .NotEmpty().WithMessage("This field can not be empty")
            .MaximumLength(50).WithMessage("Max length is 50");
    }
}
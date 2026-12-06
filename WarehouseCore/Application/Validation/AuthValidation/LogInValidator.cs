using Application.Auth.Requests;
using FluentValidation;
public class LogInValidator : AbstractValidator<LogInUserRequest>
{
    public LogInValidator()
    {
        RuleFor(x => x.CompanyCode)
           .NotEmpty().WithMessage("This field is required");

        RuleFor(x => x.Login)
            .NotEmpty().WithMessage("This field is required")
            .MaximumLength(50).WithMessage("Max length is 50");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("This field is requeired")
            .MaximumLength(50).WithMessage("Max length is 50");
    }
}
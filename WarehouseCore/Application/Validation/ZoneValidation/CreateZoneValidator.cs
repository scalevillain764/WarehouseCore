using FluentValidation;
using Application.Zones.Requests;
namespace Application.Validation.Zones;
public class CreateZoneValidator : AbstractValidator<CreateZoneRequest>
{
    public CreateZoneValidator()
    {
        RuleFor(x => x.Name)
           .NotEmpty().WithMessage("This field can not be empty")
           .MaximumLength(40).WithMessage("Maximum length is 40");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Maximum length is 500");

        RuleFor(x => x.Type)
            .NotEmpty().WithMessage("This field can not be empty")
            .IsInEnum().WithMessage("Incorrect zone type");
    }
}
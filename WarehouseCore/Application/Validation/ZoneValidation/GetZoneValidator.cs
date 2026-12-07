using Application.Zones;
using Application.Zones.Requests;
using FluentValidation;
namespace Application.Validation.Zones;

public class GetZoneValidator : AbstractValidator<GetZonesQueryRequest>
{
    public GetZoneValidator()
    {
        RuleFor(x => x.Name)
           .MaximumLength(40).WithMessage("Maximum length is 40");

        RuleForEach(x => x.Types)
            .IsInEnum().WithMessage("Incorrect zone type");
    }
}
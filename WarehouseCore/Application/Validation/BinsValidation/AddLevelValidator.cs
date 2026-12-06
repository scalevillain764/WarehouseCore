using Application.Bins.Requests;
using FluentValidation;
namespace Application.Validation.BinBuilder;
public class AddLevelValidator : AbstractValidator<AddLevelRequest>
{
    public AddLevelValidator()
    {
        RuleFor(x => x.rowNumber)
            .GreaterThan(0).WithMessage("This field requiers at least 1 row");

        RuleFor(x => x.sectionNumber)
            .GreaterThan(0).WithMessage("This field requiers at least 1 section");

        RuleFor(x => x.levels)
           .GreaterThan(0).WithMessage("This field requiers at least 1 level")
           .LessThanOrEqualTo(5).WithMessage("This field requiers maximum 5 levels");

        RuleFor(x => x.type)
            .NotEmpty().WithMessage("This field requiers bin type")
            .IsInEnum().WithMessage("Incorrect bin type");
    }
}

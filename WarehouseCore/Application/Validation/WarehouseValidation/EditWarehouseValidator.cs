using FluentValidation;
using Application.Warehouses.Requests;
namespace Application.Validation.Warehouses;

public class EditWarehouseValidator : AbstractValidator<EditWarehouseRequest>
{
    public EditWarehouseValidator()
    {
        RuleFor(x => x.WarehouseName)
            .NotEmpty().WithMessage("This field can not be empty")
            .MaximumLength(50).WithMessage("Maximum length is 50");

        RuleFor(x => x.Country)
            .NotEmpty().WithMessage("This field can not be empty")
            .MaximumLength(50).WithMessage("Maximum length is 50");

        RuleFor(x => x.City)
            .NotEmpty().WithMessage("This field can not be empty")
            .MaximumLength(50).WithMessage("Maximum length is 50");

        RuleFor(x => x.Street)
            .NotEmpty().WithMessage("This field can not be empty")
            .MaximumLength(50).WithMessage("Maximum length is 50");

        RuleFor(x => x.NumberBuilding)
            .NotEmpty().WithMessage("This field can not be empty")
            .MaximumLength(10).WithMessage("Maximum length is 10");
    }
}
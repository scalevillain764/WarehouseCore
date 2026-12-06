using FluentValidation;
using Application.Products.Requests;
namespace Application.Validation.Products;

public class CreateProductValidator : AbstractValidator<CreateProductRequest>
{
    public CreateProductValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("This field can not be empty")
            .MaximumLength(70).WithMessage("Maximum length is 70");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Maximum length is 500");

        RuleFor(x => x.Category)
            .NotNull().WithMessage("This field can not be empty")
            .IsInEnum().WithMessage("Incorrect product category");

        RuleFor(x => x.Brand)
            .NotEmpty().WithMessage("This field can not be empty")
            .MaximumLength(70).WithMessage("Maximum length is 70");

        RuleFor(x => x.UnitOfMeasure)
            .NotNull().WithMessage("This field can not be empty")
            .IsInEnum().WithMessage("Incorrect unit of measure");

        RuleFor(x => x.WeightPerUnit)
            .NotEmpty().WithMessage("This field can not be empty")
            .GreaterThan(0).WithMessage("Weight must be greater than 0");

        RuleFor(x => x.Color)
            .MaximumLength(20).WithMessage("Maximum length is 20");
    }
}
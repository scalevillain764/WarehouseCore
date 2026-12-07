using FluentValidation;
using Application.Products.Requests;
namespace Application.Validation.Products;
public class GetProductValidator : AbstractValidator<GetProductsQueryRequest>
{
    public GetProductValidator()
    {
        RuleFor(x => x.Name)
             .MaximumLength(70).WithMessage("Maximum length is 70");

        RuleFor(x => x.Description)
             .MaximumLength(500).WithMessage("Maximum length is 500");

        RuleForEach(x => x.Categories)
            .IsInEnum().WithMessage("Incorrect product category");

        RuleForEach(x => x.UnitsOfMeasure)
            .IsInEnum().WithMessage("Incorrect product unit of measure");

        RuleFor(x => x.Brand)
            .MaximumLength(70).WithMessage("Maximum length is 70");

        RuleFor(x => x.WeightPerUnit)
            .GreaterThan(0).WithMessage("Weight must be greater than 0");

        RuleFor(x => x.SKU)
            .MaximumLength(50).WithMessage("Maximum length is 50");

        RuleFor(x => x.Color)
             .MaximumLength(20).WithMessage("Maximum length is 20");
    }
}
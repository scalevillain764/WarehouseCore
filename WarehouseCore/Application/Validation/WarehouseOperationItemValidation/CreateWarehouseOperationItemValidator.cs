using FluentValidation;
using Application.WarehouseOperationItems.Requests;
namespace Application.Validation.WarehouseOperationItems;
public class CreateWarehouseOperationItemValidator : AbstractValidator<CreateWarehouseOperationItemsRequest>
{
    public CreateWarehouseOperationItemValidator()
    {
        RuleFor(x => x.PlannedQuantity)
            .GreaterThan(0).WithMessage("Planned quantity must be greater than 0");

        RuleFor(x => x.ProcessedQuantity)
            .GreaterThan(0).WithMessage("Processed quantity must be greater than 0");
    }
}
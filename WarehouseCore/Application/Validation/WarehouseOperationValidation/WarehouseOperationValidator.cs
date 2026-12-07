using FluentValidation;
using Application.WarehouseOperations.Requests;
namespace Application.Validation.WarehouseOperations;
public class CreateWarehouseOperationValidator : AbstractValidator<CreateWarehouseOperationRequest>
{
    public CreateWarehouseOperationValidator()
    {
        RuleFor(x => x.Type)
            .NotEmpty().WithMessage("This field can not be empty")
            .IsInEnum().WithMessage("Incorrect warehouse operation type");
    }
}
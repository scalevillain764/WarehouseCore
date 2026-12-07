using Application.WarehouseOperations.Requests;
using FluentValidation;
namespace Application.Validation.WarehouseOperations;
public class GetWarehouseOperationValidator : AbstractValidator<GetWarehouseOperationsRequest>
{
    public GetWarehouseOperationValidator()
    {
        RuleFor(x => x.OperationNumber)
            .MaximumLength(30).WithMessage("Maximum length is 30");

        RuleForEach(x => x.Types)
            .IsInEnum().WithMessage("Incorrect warehouse operation type");

        RuleFor(x => x.FirstName)
              .MaximumLength(50).WithMessage("Max length is 50");

        RuleForEach(x => x.Statuses)
            .IsInEnum().WithMessage("Incorrect warehouse operation status");

        RuleFor(x => x.SecondName)
            .MaximumLength(50).WithMessage("Max length is 50");

        RuleForEach(x => x.Types)
            .IsInEnum().WithMessage("Incorrect warehouse operation type");

        RuleForEach(x => x.Statuses)
            .IsInEnum().WithMessage("Incorrect warehouse operation status");
    }
}
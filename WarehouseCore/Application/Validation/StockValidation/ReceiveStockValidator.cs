using FluentValidation;
using Application.Stocks.Requests;
namespace Application.Validation.Stocks;

public class ReceiveStockVadidator : AbstractValidator<ReceiveStockRequest>
{
    public ReceiveStockVadidator()
    {
        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("Quantity must be greater than 0");
    }
}
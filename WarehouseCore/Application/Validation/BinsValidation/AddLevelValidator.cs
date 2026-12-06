using Application.Bins.Requests;
using FluentValidation;
public class AddLevelValidator : AbstractValidator<AddLevelRequest>
{
    public AddLevelValidator()
    {
        RuleFor(x => x.rowNumber)
            .GreaterThan
   
}

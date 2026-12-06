using FluentValidation;
using Application.Companies.Requests;
namespace Application.Validation.Companies;
public class EditCompanyValidator : AbstractValidator<EditCompanyRequest>
{
    public EditCompanyValidator()
    {
        RuleFor(x => x.Name)
            .MaximumLength(100).WithMessage("Max length is 100");
    }
}
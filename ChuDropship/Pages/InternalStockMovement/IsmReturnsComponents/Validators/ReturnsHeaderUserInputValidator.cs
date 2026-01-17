using FluentValidation;
using FluentValidation.Results;
using Shared.Model.Pages.Returns;

namespace ChuDropship.Pages.InternalStockMovement.IsmReturnsComponents.Validators;

public sealed class ReturnsHeaderUserInputValidator : AbstractValidator<ReturnsHeader>
{
    public ReturnsHeaderUserInputValidator()
    {
        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Please add a description.");

        RuleFor(x => x.Reference)
            .NotEmpty().WithMessage("Please add a reference.");

        RuleFor(x => x.PostingDate)
            .NotNull().WithMessage("Please add a posting date.");
    }

    public Func<Object, String, Task<IEnumerable<String>>> ValidateValue => async (model, propertyName) =>
    {
        ValidationResult? result = await ValidateAsync(ValidationContext<ReturnsHeader>
            .CreateWithOptions((ReturnsHeader)model, x => x.IncludeProperties(propertyName)));

        if (result.IsValid)
        {
            return Array.Empty<String>();
        }

        return result.Errors.Select(e => e.ErrorMessage);
    };
}
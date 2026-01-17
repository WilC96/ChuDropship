using FluentValidation;
using FluentValidation.Results;
using Shared.Model.Pages.Returns;

namespace ChuDropship.Pages.InternalStockMovement.IsmReturnsComponents.Validators;

public sealed class ReturnsLineUserInputValidator : AbstractValidator<ReturnsLine>
{
    public ReturnsLineUserInputValidator()
    {
        RuleFor(x => x.Sku)
            .NotEmpty().WithMessage("SKU cannot be blank.")
            .Length(11).WithMessage("SKU must be 11 characters long.")
            .Matches(@"^0.*$").WithMessage("SKU must start with a '0'.");

        RuleFor(x => x.Qty)
            .NotNull().WithMessage("Quantity to Transfer cannot be blank.")
            .InclusiveBetween(-99, 99).WithMessage("Quantity to Transfer must be between 1 and 999.");

        RuleFor(x => x.LocationCode)
            .NotEmpty().WithMessage("Please add a location code.")
            .NotEqual("Select Location", StringComparer.InvariantCultureIgnoreCase).WithMessage("Please add a location code.");
    }

    public Func<Object, String, Task<IEnumerable<String>>> ValidateValue => async (model, propertyName) =>
    {
        ValidationResult? result = await ValidateAsync(ValidationContext<ReturnsLine>
            .CreateWithOptions((ReturnsLine)model, x => x.IncludeProperties(propertyName)));

        if (result.IsValid)
        {
            return Array.Empty<String>();
        }

        return result.Errors.Select(e => e.ErrorMessage);
    };
}
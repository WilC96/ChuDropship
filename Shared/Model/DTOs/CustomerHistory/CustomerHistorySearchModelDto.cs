using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace Shared.Model.DTOs.CustomerHistory;

public record CustomerHistorySearchModelDto
{
    [CustomerHistorySearchModelValidation]
    public string? PostCode { get; set; }

    [CustomerHistorySearchModelValidation]
    public string? Surname { get; set; }

    [CustomerHistorySearchModelValidation]
    public string? CustomerNumber { get; set; }

    public bool ExactMatch { get; set; }
}

public class CustomerHistorySearchModelValidation : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? stringValueOfField, ValidationContext validationContext)
    {
        var model = (CustomerHistorySearchModelDto)validationContext.ObjectInstance;
        var propertyName = validationContext.MemberName;

        if (string.IsNullOrWhiteSpace(model.PostCode) && string.IsNullOrWhiteSpace(model.Surname) && string.IsNullOrWhiteSpace(model.CustomerNumber))
        {
            return new ValidationResult("At least one field is required.");
        }

        if (!string.IsNullOrWhiteSpace(propertyName) && propertyName == nameof(model.PostCode) && !string.IsNullOrWhiteSpace(model.PostCode) && model.PostCode.Length < 4)
        {
            return new ValidationResult("Post Code should have at least 4 characters.");
        }

        if (!string.IsNullOrWhiteSpace(propertyName) && propertyName == nameof(model.Surname) && !string.IsNullOrWhiteSpace(model.Surname) && model.Surname.Length < 3)
        {
            return new ValidationResult("Surname should have at least 3 characters.");
        }

        if (!string.IsNullOrWhiteSpace(propertyName) && propertyName == nameof(model.CustomerNumber) && !string.IsNullOrWhiteSpace(model.CustomerNumber))
        {
            if (!Regex.IsMatch(model.CustomerNumber, "^[0-9]+$"))
            {
                return new ValidationResult("Customer Number should contain only numbers.");
            }
        }

        return null;
    }
}
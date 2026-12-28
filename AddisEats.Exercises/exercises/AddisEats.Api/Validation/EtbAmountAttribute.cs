using System.ComponentModel.DataAnnotations;

namespace AddisEats.Api.Validation;

public class EtbAmountAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(
        object? value, ValidationContext validationContext)
    {
        if (value is not decimal d || d <= 0m)
            return new ValidationResult("Amount must be above zero.");

        if (decimal.Round(d, 2) != d)
            return new ValidationResult("Amount must have at most two decimal places.");

        return ValidationResult.Success;
    }
}
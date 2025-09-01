using FluentValidation;
using Ambev.DeveloperEvaluation.Domain.Entities;

namespace Ambev.DeveloperEvaluation.Domain.Validation;

/// <summary>
/// Validator for the SaleItem entity using FluentValidation.
/// </summary>
public class SaleItemValidator : AbstractValidator<SaleItem>
{
    /// <summary>
    /// Initializes a new instance of the SaleItemValidator class.
    /// </summary>
    public SaleItemValidator()
    {
        RuleFor(item => item.SaleId)
            .NotEmpty().WithMessage("Sale ID is required.");

        RuleFor(item => item.ProductName)
            .NotEmpty().WithMessage("Product name is required.")
            .MaximumLength(100).WithMessage("Product name cannot exceed 100 characters.");

        RuleFor(item => item.ProductDescription)
            .MaximumLength(500).WithMessage("Product description cannot exceed 500 characters.");

        RuleFor(item => item.UnitPrice)
            .GreaterThan(0).WithMessage("Unit price must be greater than zero.");

        RuleFor(item => item.Quantity)
            .GreaterThan(0).WithMessage("Quantity must be greater than zero.");

        RuleFor(item => item.DiscountPercentage)
            .InclusiveBetween(0, 100).WithMessage("Discount percentage must be between 0 and 100.");

        RuleFor(item => item.Subtotal)
            .GreaterThanOrEqualTo(0).WithMessage("Subtotal cannot be negative.");

        RuleFor(item => item.FinalAmount)
            .GreaterThanOrEqualTo(0).WithMessage("Final amount cannot be negative.");

        // Custom validation for subtotal calculation
        RuleFor(item => item)
            .Must(item => item.Subtotal == item.UnitPrice * item.Quantity)
            .WithMessage("Subtotal must equal unit price multiplied by quantity.");

        // Custom validation for final amount calculation
        RuleFor(item => item)
            .Must(item => item.FinalAmount == item.Subtotal * (1 - item.DiscountPercentage / 100))
            .WithMessage("Final amount calculation is incorrect.");
    }
}

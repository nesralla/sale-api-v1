using Ambev.DeveloperEvaluation.Domain.Common;
using Ambev.DeveloperEvaluation.Common.Validation;

namespace Ambev.DeveloperEvaluation.Domain.Entities;

/// <summary>
/// Represents an item within a sale transaction.
/// </summary>
public class SaleItem : BaseEntity
{
    /// <summary>
    /// Gets or sets the sale that contains this item.
    /// </summary>
    public Sale Sale { get; set; } = null!;

    /// <summary>
    /// Gets or sets the ID of the sale.
    /// </summary>
    public Guid SaleId { get; set; }

    /// <summary>
    /// Gets or sets the name of the product.
    /// </summary>
    public string ProductName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the description of the product.
    /// </summary>
    public string? ProductDescription { get; set; }

    /// <summary>
    /// Gets or sets the unit price of the product.
    /// </summary>
    public decimal UnitPrice { get; set; }

    /// <summary>
    /// Gets or sets the quantity of the product sold.
    /// </summary>
    public int Quantity { get; set; }

    /// <summary>
    /// Gets or sets the discount percentage applied to this item.
    /// </summary>
    public decimal DiscountPercentage { get; set; }

    /// <summary>
    /// Gets or sets the total amount for this item before discounts.
    /// </summary>
    public decimal Subtotal { get; set; }

    /// <summary>
    /// Gets or sets the final amount for this item after discounts.
    /// </summary>
    public decimal FinalAmount { get; set; }

    /// <summary>
    /// Initializes a new instance of the SaleItem class.
    /// </summary>
    public SaleItem()
    {
        DiscountPercentage = 0;
    }

    /// <summary>
    /// Calculates the subtotal for this item.
    /// </summary>
    public void CalculateSubtotal()
    {
        Subtotal = UnitPrice * Quantity;
    }

    /// <summary>
    /// Calculates the final amount after applying discounts.
    /// </summary>
    public void CalculateFinalAmount()
    {
        CalculateSubtotal();
        var discountAmount = Subtotal * (DiscountPercentage / 100);
        FinalAmount = Subtotal - discountAmount;
        if (FinalAmount < 0)
            FinalAmount = 0;
    }

    /// <summary>
    /// Applies a discount percentage to this item.
    /// </summary>
    /// <param name="discountPercentage">The discount percentage to apply.</param>
    public void ApplyDiscount(decimal discountPercentage)
    {
        DiscountPercentage = Math.Max(0, Math.Min(100, discountPercentage));
        CalculateFinalAmount();
    }

    /// <summary>
    /// Validates the entity asynchronously.
    /// </summary>
    /// <returns>A task that represents the validation operation.</returns>
    public override async Task<IEnumerable<ValidationErrorDetail>> ValidateAsync()
    {
        var errors = new List<ValidationErrorDetail>();

        if (SaleId == Guid.Empty)
            errors.Add(new ValidationErrorDetail("SaleId", "Sale ID is required."));

        if (string.IsNullOrEmpty(ProductName))
            errors.Add(new ValidationErrorDetail("ProductName", "Product name is required."));

        if (UnitPrice < 0)
            errors.Add(new ValidationErrorDetail("UnitPrice", "Unit price cannot be negative."));

        if (Quantity <= 0)
            errors.Add(new ValidationErrorDetail("Quantity", "Quantity must be greater than zero."));

        if (DiscountPercentage < 0 || DiscountPercentage > 100)
            errors.Add(new ValidationErrorDetail("DiscountPercentage", "Discount percentage must be between 0 and 100."));

        return await Task.FromResult(errors);
    }
}

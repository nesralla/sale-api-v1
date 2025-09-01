using Ambev.DeveloperEvaluation.Domain.Common;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Common.Validation;

namespace Ambev.DeveloperEvaluation.Domain.Entities;

/// <summary>
/// Represents a sale transaction in the system.
/// </summary>
public class Sale : BaseEntity
{
    /// <summary>
    /// Gets or sets the customer who made the purchase.
    /// </summary>
    public User Customer { get; set; } = null!;

    /// <summary>
    /// Gets or sets the ID of the customer.
    /// </summary>
    public Guid CustomerId { get; set; }

    /// <summary>
    /// Gets or sets the sales representative who processed the sale.
    /// </summary>
    public User SalesRep { get; set; } = null!;

    /// <summary>
    /// Gets or sets the ID of the sales representative.
    /// </summary>
    public Guid SalesRepId { get; set; }

    /// <summary>
    /// Gets or sets the total amount of the sale.
    /// </summary>
    public decimal TotalAmount { get; set; }

    /// <summary>
    /// Gets or sets the discount amount applied to the sale.
    /// </summary>
    public decimal DiscountAmount { get; set; }

    /// <summary>
    /// Gets or sets the final amount after discounts.
    /// </summary>
    public decimal FinalAmount { get; set; }

    /// <summary>
    /// Gets or sets the status of the sale.
    /// </summary>
    public SaleStatus Status { get; set; }

    /// <summary>
    /// Gets or sets the date and time when the sale was made.
    /// </summary>
    public DateTime SaleDate { get; set; }

    /// <summary>
    /// Gets or sets the payment method used for the sale.
    /// </summary>
    public string PaymentMethod { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets additional notes about the sale.
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Gets or sets the collection of sale items.
    /// </summary>
    public ICollection<SaleItem> Items { get; set; } = new List<SaleItem>();

    /// <summary>
    /// Initializes a new instance of the Sale class.
    /// </summary>
    public Sale()
    {
        Status = SaleStatus.Pending;
        SaleDate = DateTime.UtcNow;
    }

    /// <summary>
    /// Calculates the final amount after applying discounts.
    /// </summary>
    public void CalculateFinalAmount()
    {
        FinalAmount = TotalAmount - DiscountAmount;
        if (FinalAmount < 0)
            FinalAmount = 0;
    }

    /// <summary>
    /// Approves the sale.
    /// </summary>
    public void Approve()
    {
        Status = SaleStatus.Approved;
        MarkAsUpdated(SalesRep.Username);
    }

    /// <summary>
    /// Completes the sale.
    /// </summary>
    public void Complete()
    {
        Status = SaleStatus.Completed;
        MarkAsUpdated(SalesRep.Username);
    }

    /// <summary>
    /// Cancels the sale.
    /// </summary>
    public void Cancel()
    {
        Status = SaleStatus.Cancelled;
        MarkAsUpdated(SalesRep.Username);
    }

    /// <summary>
    /// Refunds the sale.
    /// </summary>
    public void Refund()
    {
        Status = SaleStatus.Refunded;
        MarkAsUpdated(SalesRep.Username);
    }

    /// <summary>
    /// Validates the entity asynchronously.
    /// </summary>
    /// <returns>A task that represents the validation operation.</returns>
    public override async Task<IEnumerable<ValidationErrorDetail>> ValidateAsync()
    {
        var errors = new List<ValidationErrorDetail>();

        if (CustomerId == Guid.Empty)
            errors.Add(new ValidationErrorDetail("CustomerId", "Customer ID is required."));

        if (SalesRepId == Guid.Empty)
            errors.Add(new ValidationErrorDetail("SalesRepId", "Sales Representative ID is required."));

        if (TotalAmount < 0)
            errors.Add(new ValidationErrorDetail("TotalAmount", "Total amount cannot be negative."));

        if (DiscountAmount < 0)
            errors.Add(new ValidationErrorDetail("DiscountAmount", "Discount amount cannot be negative."));

        if (string.IsNullOrEmpty(PaymentMethod))
            errors.Add(new ValidationErrorDetail("PaymentMethod", "Payment method is required."));

        return await Task.FromResult(errors);
    }
}

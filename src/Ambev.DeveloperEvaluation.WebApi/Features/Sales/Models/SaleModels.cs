using System.ComponentModel.DataAnnotations;
using Ambev.DeveloperEvaluation.Domain.Enums;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Sales.Models;

/// <summary>
/// Response model for sale data
/// </summary>
public class SaleResponse
{
    /// <summary>
    /// Gets or sets the sale ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the sale number
    /// </summary>
    public string SaleNumber { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the sale date
    /// </summary>
    public DateTime SaleDate { get; set; }

    /// <summary>
    /// Gets or sets the customer ID
    /// </summary>
    public Guid CustomerId { get; set; }

    /// <summary>
    /// Gets or sets the customer name
    /// </summary>
    public string? CustomerName { get; set; }

    /// <summary>
    /// Gets or sets the sales representative ID
    /// </summary>
    public Guid SalesRepId { get; set; }

    /// <summary>
    /// Gets or sets the sales representative name
    /// </summary>
    public string? SalesRepName { get; set; }

    /// <summary>
    /// Gets or sets the total amount
    /// </summary>
    public decimal TotalAmount { get; set; }

    /// <summary>
    /// Gets or sets the discount amount
    /// </summary>
    public decimal DiscountAmount { get; set; }

    /// <summary>
    /// Gets or sets the final amount
    /// </summary>
    public decimal FinalAmount { get; set; }

    /// <summary>
    /// Gets or sets the payment method
    /// </summary>
    public string PaymentMethod { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the sale status
    /// </summary>
    public SaleStatus Status { get; set; }

    /// <summary>
    /// Gets or sets the notes
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Gets or sets the sale items
    /// </summary>
    public List<SaleItemResponse> Items { get; set; } = new();
}

/// <summary>
/// Response model for sale item data
/// </summary>
public class SaleItemResponse
{
    /// <summary>
    /// Gets or sets the item ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the product name
    /// </summary>
    public string ProductName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the product description
    /// </summary>
    public string ProductDescription { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the unit price
    /// </summary>
    public decimal UnitPrice { get; set; }

    /// <summary>
    /// Gets or sets the quantity
    /// </summary>
    public int Quantity { get; set; }

    /// <summary>
    /// Gets or sets the discount percentage
    /// </summary>
    public decimal DiscountPercentage { get; set; }

    /// <summary>
    /// Gets or sets the subtotal
    /// </summary>
    public decimal Subtotal { get; set; }

    /// <summary>
    /// Gets or sets the final amount
    /// </summary>
    public decimal FinalAmount { get; set; }
}

/// <summary>
/// Request model for creating a sale
/// </summary>
public class CreateSaleRequest
{
    /// <summary>
    /// Gets or sets the customer ID
    /// </summary>
    [Required]
    public Guid CustomerId { get; set; }

    /// <summary>
    /// Gets or sets the sales representative ID
    /// </summary>
    [Required]
    public Guid SalesRepId { get; set; }

    /// <summary>
    /// Gets or sets the payment method
    /// </summary>
    [Required]
    [StringLength(50)]
    public string PaymentMethod { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the notes
    /// </summary>
    [StringLength(500)]
    public string? Notes { get; set; }

    /// <summary>
    /// Gets or sets the sale items
    /// </summary>
    [Required]
    [MinLength(1)]
    public List<CreateSaleItemRequest> Items { get; set; } = new();
}

/// <summary>
/// Request model for creating a sale item
/// </summary>
public class CreateSaleItemRequest
{
    /// <summary>
    /// Gets or sets the product name
    /// </summary>
    [Required]
    [StringLength(100)]
    public string ProductName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the product description
    /// </summary>
    [StringLength(500)]
    public string ProductDescription { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the unit price
    /// </summary>
    [Required]
    [Range(0.01, double.MaxValue)]
    public decimal UnitPrice { get; set; }

    /// <summary>
    /// Gets or sets the quantity
    /// </summary>
    [Required]
    [Range(1, 20)]
    public int Quantity { get; set; }
}

/// <summary>
/// Request model for updating a sale
/// </summary>
public class UpdateSaleRequest
{
    /// <summary>
    /// Gets or sets the payment method
    /// </summary>
    [Required]
    [StringLength(50)]
    public string PaymentMethod { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the notes
    /// </summary>
    [StringLength(500)]
    public string? Notes { get; set; }

    /// <summary>
    /// Gets or sets the sale items
    /// </summary>
    public List<CreateSaleItemRequest>? Items { get; set; }
}

/// <summary>
/// Request model for cancelling a sale
/// </summary>
public class CancelSaleRequest
{
    /// <summary>
    /// Gets or sets the cancellation reason
    /// </summary>
    [Required]
    [StringLength(500)]
    public string Reason { get; set; } = string.Empty;
}

/// <summary>
/// Response model for sales summary
/// </summary>
public class SalesSummaryResponse
{
    /// <summary>
    /// Gets or sets the total number of sales
    /// </summary>
    public int TotalSales { get; set; }

    /// <summary>
    /// Gets or sets the total amount
    /// </summary>
    public decimal TotalAmount { get; set; }

    /// <summary>
    /// Gets or sets the average amount
    /// </summary>
    public decimal AverageAmount { get; set; }

    /// <summary>
    /// Gets or sets the number of pending sales
    /// </summary>
    public int PendingSales { get; set; }

    /// <summary>
    /// Gets or sets the number of approved sales
    /// </summary>
    public int ApprovedSales { get; set; }

    /// <summary>
    /// Gets or sets the number of completed sales
    /// </summary>
    public int CompletedSales { get; set; }

    /// <summary>
    /// Gets or sets the number of cancelled sales
    /// </summary>
    public int CancelledSales { get; set; }
}

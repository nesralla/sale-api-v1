using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;

namespace Ambev.DeveloperEvaluation.Domain.Services;

/// <summary>
/// Service interface for managing sales operations
/// </summary>
public interface ISaleService
{
    /// <summary>
    /// Creates a new sale with automatic discount calculation
    /// </summary>
    /// <param name="sale">The sale to create</param>
    /// <returns>The created sale with calculated discounts</returns>
    Task<Sale> CreateSaleAsync(Sale sale);

    /// <summary>
    /// Updates an existing sale
    /// </summary>
    /// <param name="sale">The sale to update</param>
    /// <returns>The updated sale</returns>
    Task<Sale> UpdateSaleAsync(Sale sale);

    /// <summary>
    /// Cancels a sale
    /// </summary>
    /// <param name="saleId">The ID of the sale to cancel</param>
    /// <param name="reason">The reason for cancellation</param>
    /// <returns>The cancelled sale</returns>
    Task<Sale> CancelSaleAsync(Guid saleId, string reason);

    /// <summary>
    /// Approves a sale
    /// </summary>
    /// <param name="saleId">The ID of the sale to approve</param>
    /// <returns>The approved sale</returns>
    Task<Sale> ApproveSaleAsync(Guid saleId);

    /// <summary>
    /// Completes a sale
    /// </summary>
    /// <param name="saleId">The ID of the sale to complete</param>
    /// <returns>The completed sale</returns>
    Task<Sale> CompleteSaleAsync(Guid saleId);

    /// <summary>
    /// Gets sales summary statistics
    /// </summary>
    /// <param name="startDate">Start date for the period</param>
    /// <param name="endDate">End date for the period</param>
    /// <returns>Sales summary statistics</returns>
    Task<SalesSummary> GetSalesSummaryAsync(DateTime startDate, DateTime endDate);
}

/// <summary>
/// Summary statistics for sales
/// </summary>
public class SalesSummary
{
    public int TotalSales { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal TotalDiscounts { get; set; }
    public int CancelledSales { get; set; }
    public int CompletedSales { get; set; }
    public int PendingSales { get; set; }
}

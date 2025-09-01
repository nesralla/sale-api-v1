using Ambev.DeveloperEvaluation.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Ambev.DeveloperEvaluation.ORM.Repositories;

/// <summary>
/// Repository for SaleItem entity operations
/// </summary>
public class SaleItemRepository
{
    private readonly DefaultContext _context;

    /// <summary>
    /// Initializes a new instance of SaleItemRepository
    /// </summary>
    /// <param name="context">The database context</param>
    public SaleItemRepository(DefaultContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Gets all items for a specific sale
    /// </summary>
    /// <param name="saleId">The sale ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Collection of sale items</returns>
    public async Task<IEnumerable<SaleItem>> GetBySaleIdAsync(Guid saleId, CancellationToken cancellationToken = default)
    {
        return await _context.SaleItems
            .Where(si => si.SaleId == saleId)
            .OrderBy(si => si.ProductName)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Gets items by product name across all sales
    /// </summary>
    /// <param name="productName">The product name to search for</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Collection of sale items</returns>
    public async Task<IEnumerable<SaleItem>> GetByProductNameAsync(string productName, CancellationToken cancellationToken = default)
    {
        return await _context.SaleItems
            .Include(si => si.Sale)
            .Where(si => si.ProductName.Contains(productName))
            .OrderByDescending(si => si.Sale.SaleDate)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Gets items with discounts above a certain percentage
    /// </summary>
    /// <param name="minDiscountPercentage">Minimum discount percentage</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Collection of sale items with high discounts</returns>
    public async Task<IEnumerable<SaleItem>> GetByDiscountPercentageAsync(decimal minDiscountPercentage, CancellationToken cancellationToken = default)
    {
        return await _context.SaleItems
            .Include(si => si.Sale)
            .Where(si => si.DiscountPercentage >= minDiscountPercentage)
            .OrderByDescending(si => si.DiscountPercentage)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Gets the total quantity sold for a specific product
    /// </summary>
    /// <param name="productName">The product name</param>
    /// <param name="startDate">Start date for the period</param>
    /// <param name="endDate">End date for the period</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Total quantity sold</returns>
    public async Task<int> GetTotalQuantitySoldAsync(string productName, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
    {
        return await _context.SaleItems
            .Where(si => si.ProductName == productName &&
                        si.Sale.SaleDate >= startDate &&
                        si.Sale.SaleDate <= endDate &&
                        si.Sale.Status != Domain.Enums.SaleStatus.Cancelled)
            .SumAsync(si => si.Quantity, cancellationToken);
    }

    /// <summary>
    /// Gets the total revenue for a specific product
    /// </summary>
    /// <param name="productName">The product name</param>
    /// <param name="startDate">Start date for the period</param>
    /// <param name="endDate">End date for the period</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Total revenue for the product</returns>
    public async Task<decimal> GetTotalRevenueAsync(string productName, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
    {
        return await _context.SaleItems
            .Where(si => si.ProductName == productName &&
                        si.Sale.SaleDate >= startDate &&
                        si.Sale.SaleDate <= endDate &&
                        si.Sale.Status != Domain.Enums.SaleStatus.Cancelled)
            .SumAsync(si => si.FinalAmount, cancellationToken);
    }

    /// <summary>
    /// Updates a sale item
    /// </summary>
    /// <param name="saleItem">The sale item to update</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated sale item</returns>
    public async Task<SaleItem> UpdateAsync(SaleItem saleItem, CancellationToken cancellationToken = default)
    {
        _context.SaleItems.Update(saleItem);
        await _context.SaveChangesAsync(cancellationToken);
        return saleItem;
    }

    /// <summary>
    /// Deletes a sale item
    /// </summary>
    /// <param name="id">The sale item ID to delete</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if deleted, false otherwise</returns>
    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var saleItem = await _context.SaleItems.FirstOrDefaultAsync(si => si.Id == id, cancellationToken);
        if (saleItem == null)
            return false;

        _context.SaleItems.Remove(saleItem);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}

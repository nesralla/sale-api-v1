using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Domain.Specifications;
using Microsoft.EntityFrameworkCore;

namespace Ambev.DeveloperEvaluation.ORM.Repositories;

/// <summary>
/// Implementation of ISaleRepository using Entity Framework Core
/// </summary>
public class SaleRepository : ISaleRepository
{
    private readonly DefaultContext _context;

    /// <summary>
    /// Initializes a new instance of SaleRepository
    /// </summary>
    /// <param name="context">The database context</param>
    public SaleRepository(DefaultContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Gets a sale by its unique identifier with related entities
    /// </summary>
    /// <param name="id">The sale's unique identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The sale if found, null otherwise</returns>
    public async Task<Sale?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Sales
            .Include(s => s.Customer)
            .Include(s => s.SalesRep)
            .Include(s => s.Items)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    /// <summary>
    /// Gets all sales that match the specified specification
    /// </summary>
    /// <param name="specification">The specification to filter sales</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A collection of sales matching the specification</returns>
    public async Task<IEnumerable<Sale>> GetAsync(ISpecification<Sale> specification, CancellationToken cancellationToken = default)
    {
        var query = _context.Sales
            .Include(s => s.Customer)
            .Include(s => s.SalesRep)
            .Include(s => s.Items)
            .AsQueryable();

        // Aplicar especificações se existirem
        if (specification.Criteria != null)
            query = query.Where(specification.Criteria);

        if (specification.IsPagingEnabled)
            query = query.Skip(specification.Skip).Take(specification.Take);

        return await query.ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Gets all sales for a specific customer
    /// </summary>
    /// <param name="customerId">The customer's unique identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A collection of sales for the customer</returns>
    public async Task<IEnumerable<Sale>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        return await _context.Sales
            .Include(s => s.Customer)
            .Include(s => s.SalesRep)
            .Include(s => s.Items)
            .Where(s => s.CustomerId == customerId)
            .OrderByDescending(s => s.SaleDate)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Gets all sales processed by a specific sales representative
    /// </summary>
    /// <param name="salesRepId">The sales representative's unique identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A collection of sales processed by the sales representative</returns>
    public async Task<IEnumerable<Sale>> GetBySalesRepIdAsync(Guid salesRepId, CancellationToken cancellationToken = default)
    {
        return await _context.Sales
            .Include(s => s.Customer)
            .Include(s => s.SalesRep)
            .Include(s => s.Items)
            .Where(s => s.SalesRepId == salesRepId)
            .OrderByDescending(s => s.SaleDate)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Gets all sales with a specific status
    /// </summary>
    /// <param name="status">The status to filter by</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A collection of sales with the specified status</returns>
    public async Task<IEnumerable<Sale>> GetByStatusAsync(SaleStatus status, CancellationToken cancellationToken = default)
    {
        return await _context.Sales
            .Include(s => s.Customer)
            .Include(s => s.SalesRep)
            .Include(s => s.Items)
            .Where(s => s.Status == status)
            .OrderByDescending(s => s.SaleDate)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Gets all sales within a date range
    /// </summary>
    /// <param name="startDate">The start date of the range</param>
    /// <param name="endDate">The end date of the range</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A collection of sales within the date range</returns>
    public async Task<IEnumerable<Sale>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
    {
        return await _context.Sales
            .Include(s => s.Customer)
            .Include(s => s.SalesRep)
            .Include(s => s.Items)
            .Where(s => s.SaleDate >= startDate && s.SaleDate <= endDate)
            .OrderByDescending(s => s.SaleDate)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Gets all active sales (not cancelled or refunded)
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A collection of active sales</returns>
    public async Task<IEnumerable<Sale>> GetAllActiveAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Sales
            .Include(s => s.Customer)
            .Include(s => s.SalesRep)
            .Include(s => s.Items)
            .Where(s => s.Status != SaleStatus.Cancelled && s.Status != SaleStatus.Refunded)
            .OrderByDescending(s => s.SaleDate)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Adds a new sale to the repository
    /// </summary>
    /// <param name="sale">The sale to add</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The added sale</returns>
    public async Task<Sale> AddAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        await _context.Sales.AddAsync(sale, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return sale;
    }

    /// <summary>
    /// Updates an existing sale in the repository
    /// </summary>
    /// <param name="sale">The sale to update</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated sale</returns>
    public async Task<Sale> UpdateAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        _context.Sales.Update(sale);
        await _context.SaveChangesAsync(cancellationToken);
        return sale;
    }

    /// <summary>
    /// Deletes a sale from the repository
    /// </summary>
    /// <param name="id">The ID of the sale to delete</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if the sale was deleted, false otherwise</returns>
    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var sale = await GetByIdAsync(id, cancellationToken);
        if (sale == null)
            return false;

        _context.Sales.Remove(sale);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    /// <summary>
    /// Gets the total sales amount for a specific period
    /// </summary>
    /// <param name="startDate">The start date of the period</param>
    /// <param name="endDate">The end date of the period</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The total sales amount for the period</returns>
    public async Task<decimal> GetTotalSalesAmountAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
    {
        return await _context.Sales
            .Where(s => s.SaleDate >= startDate && s.SaleDate <= endDate && s.Status != SaleStatus.Cancelled)
            .SumAsync(s => s.FinalAmount, cancellationToken);
    }

    /// <summary>
    /// Gets the total number of sales for a specific period
    /// </summary>
    /// <param name="startDate">The start date of the period</param>
    /// <param name="endDate">The end date of the period</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The total number of sales for the period</returns>
    public async Task<int> GetTotalSalesCountAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
    {
        return await _context.Sales
            .Where(s => s.SaleDate >= startDate && s.SaleDate <= endDate && s.Status != SaleStatus.Cancelled)
            .CountAsync(cancellationToken);
    }
}

using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Domain.Specifications;

namespace Ambev.DeveloperEvaluation.Domain.Repositories;

/// <summary>
/// Repository interface for Sale entity operations.
/// </summary>
public interface ISaleRepository
{
    /// <summary>
    /// Gets a sale by its unique identifier.
    /// </summary>
    /// <param name="id">The sale's unique identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The sale if found, null otherwise.</returns>
    Task<Sale?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all sales that match the specified specification.
    /// </summary>
    /// <param name="specification">The specification to filter sales.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A collection of sales matching the specification.</returns>
    Task<IEnumerable<Sale>> GetAsync(ISpecification<Sale> specification, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all sales for a specific customer.
    /// </summary>
    /// <param name="customerId">The customer's unique identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A collection of sales for the customer.</returns>
    Task<IEnumerable<Sale>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all sales processed by a specific sales representative.
    /// </summary>
    /// <param name="salesRepId">The sales representative's unique identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A collection of sales processed by the sales representative.</returns>
    Task<IEnumerable<Sale>> GetBySalesRepIdAsync(Guid salesRepId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all sales with a specific status.
    /// </summary>
    /// <param name="status">The status to filter by.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A collection of sales with the specified status.</returns>
    Task<IEnumerable<Sale>> GetByStatusAsync(SaleStatus status, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all sales within a date range.
    /// </summary>
    /// <param name="startDate">The start date of the range.</param>
    /// <param name="endDate">The end date of the range.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A collection of sales within the date range.</returns>
    Task<IEnumerable<Sale>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all active sales.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A collection of active sales.</returns>
    Task<IEnumerable<Sale>> GetAllActiveAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a new sale to the repository.
    /// </summary>
    /// <param name="sale">The sale to add.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The added sale.</returns>
    Task<Sale> AddAsync(Sale sale, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing sale in the repository.
    /// </summary>
    /// <param name="sale">The sale to update.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The updated sale.</returns>
    Task<Sale> UpdateAsync(Sale sale, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a sale from the repository.
    /// </summary>
    /// <param name="id">The ID of the sale to delete.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if the sale was deleted, false otherwise.</returns>
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the total sales amount for a specific period.
    /// </summary>
    /// <param name="startDate">The start date of the period.</param>
    /// <param name="endDate">The end date of the period.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The total sales amount for the period.</returns>
    Task<decimal> GetTotalSalesAmountAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the total number of sales for a specific period.
    /// </summary>
    /// <param name="startDate">The start date of the period.</param>
    /// <param name="endDate">The end date of the period.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The total number of sales for the period.</returns>
    Task<int> GetTotalSalesCountAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
}

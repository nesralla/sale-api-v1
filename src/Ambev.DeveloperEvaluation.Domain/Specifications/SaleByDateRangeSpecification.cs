using Ambev.DeveloperEvaluation.Domain.Entities;

namespace Ambev.DeveloperEvaluation.Domain.Specifications;

/// <summary>
/// Specification for retrieving sales within a date range.
/// </summary>
public class SaleByDateRangeSpecification : BaseSpecification<Sale>
{
    /// <summary>
    /// Initializes a new instance of the SaleByDateRangeSpecification class.
    /// </summary>
    /// <param name="startDate">The start date of the range.</param>
    /// <param name="endDate">The end date of the range.</param>
    public SaleByDateRangeSpecification(DateTime startDate, DateTime endDate)
    {
        AddCriteria(sale => sale.SaleDate >= startDate && sale.SaleDate <= endDate && sale.IsActive);
        AddOrderByDescending(sale => sale.SaleDate);
        AddInclude(sale => sale.Customer);
        AddInclude(sale => sale.SalesRep);
        AddInclude(sale => sale.Items);
    }
}

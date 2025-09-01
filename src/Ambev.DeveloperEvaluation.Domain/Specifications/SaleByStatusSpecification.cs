using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;

namespace Ambev.DeveloperEvaluation.Domain.Specifications;

/// <summary>
/// Specification for retrieving sales by status.
/// </summary>
public class SaleByStatusSpecification : BaseSpecification<Sale>
{
    /// <summary>
    /// Initializes a new instance of the SaleByStatusSpecification class.
    /// </summary>
    /// <param name="status">The status to filter by.</param>
    public SaleByStatusSpecification(SaleStatus status)
    {
        AddCriteria(sale => sale.Status == status && sale.IsActive);
        AddOrderBy(sale => sale.SaleDate);
        AddInclude(sale => sale.Customer);
        AddInclude(sale => sale.SalesRep);
        AddInclude(sale => sale.Items);
    }
}

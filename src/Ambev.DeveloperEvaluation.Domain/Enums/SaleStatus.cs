namespace Ambev.DeveloperEvaluation.Domain.Enums;

/// <summary>
/// Represents the status of a sale transaction.
/// </summary>
public enum SaleStatus
{
    /// <summary>
    /// Sale is pending approval or processing.
    /// </summary>
    Pending = 0,

    /// <summary>
    /// Sale has been approved and is being processed.
    /// </summary>
    Approved,

    /// <summary>
    /// Sale has been completed successfully.
    /// </summary>
    Completed,

    /// <summary>
    /// Sale has been cancelled.
    /// </summary>
    Cancelled,

    /// <summary>
    /// Sale has been refunded.
    /// </summary>
    Refunded
}

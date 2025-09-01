using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;

namespace Ambev.DeveloperEvaluation.Domain.Services;

/// <summary>
/// Service interface for handling sale events
/// </summary>
public interface ISaleEventService
{
    /// <summary>
    /// Records a sale created event
    /// </summary>
    /// <param name="sale">The sale that was created</param>
    /// <returns>A task that represents the event recording operation</returns>
    Task RecordSaleCreatedAsync(Sale sale);

    /// <summary>
    /// Records a sale updated event
    /// </summary>
    /// <param name="sale">The sale that was updated</param>
    /// <returns>A task that represents the event recording operation</returns>
    Task RecordSaleUpdatedAsync(Sale sale);

    /// <summary>
    /// Records a sale cancelled event
    /// </summary>
    /// <param name="sale">The sale that was cancelled</param>
    /// <param name="reason">The reason for cancellation</param>
    /// <returns>A task that represents the event recording operation</returns>
    Task RecordSaleCancelledAsync(Sale sale, string reason);

    /// <summary>
    /// Records an item cancelled event
    /// </summary>
    /// <param name="saleItem">The sale item that was cancelled</param>
    /// <param name="reason">The reason for cancellation</param>
    /// <returns>A task that represents the event recording operation</returns>
    Task RecordItemCancelledAsync(SaleItem saleItem, string reason);

    /// <summary>
    /// Records a sale status change event
    /// </summary>
    /// <param name="sale">The sale that had its status changed</param>
    /// <param name="oldStatus">The previous status</param>
    /// <param name="newStatus">The new status</param>
    /// <returns>A task that represents the event recording operation</returns>
    Task RecordStatusChangedAsync(Sale sale, SaleStatus oldStatus, SaleStatus newStatus);
}

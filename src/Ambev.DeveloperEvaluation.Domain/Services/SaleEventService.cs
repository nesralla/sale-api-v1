using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;

namespace Ambev.DeveloperEvaluation.Domain.Services;

/// <summary>
/// Service for handling sale events using console logging
/// </summary>
public class SaleEventService : ISaleEventService
{
    /// <summary>
    /// Initializes a new instance of SaleEventService
    /// </summary>
    public SaleEventService()
    {
    }

    /// <summary>
    /// Records a sale created event
    /// </summary>
    /// <param name="sale">The sale that was created</param>
    /// <returns>A task that represents the event recording operation</returns>
    public async Task RecordSaleCreatedAsync(Sale sale)
    {
        if (sale == null)
            return;

        var message = $"CompraCriada: Sale ID {sale.Id} created for customer {sale.Customer?.FullName} by sales rep {sale.SalesRep?.FullName} with total amount {sale.TotalAmount:C}";
        Console.WriteLine(message);

        await Task.CompletedTask;
    }

    /// <summary>
    /// Records a sale updated event
    /// </summary>
    /// <param name="sale">The sale that was updated</param>
    /// <returns>A task that represents the event recording operation</returns>
    public async Task RecordSaleUpdatedAsync(Sale sale)
    {
        if (sale == null)
            return;

        var message = $"CompraAlterada: Sale ID {sale.Id} updated for customer {sale.Customer?.FullName}. New total amount: {sale.TotalAmount:C}, Discount: {sale.DiscountAmount:C}";
        Console.WriteLine(message);

        await Task.CompletedTask;
    }

    /// <summary>
    /// Records a sale cancelled event
    /// </summary>
    /// <param name="sale">The sale that was cancelled</param>
    /// <param name="reason">The reason for cancellation</param>
    /// <returns>A task that represents the event recording operation</returns>
    public async Task RecordSaleCancelledAsync(Sale sale, string reason)
    {
        if (sale == null)
            return;

        var message = $"CompraCancelada: Sale ID {sale.Id} cancelled for customer {sale.Customer?.FullName}. Reason: {reason}. Total amount: {sale.TotalAmount:C}";
        Console.WriteLine(message);

        await Task.CompletedTask;
    }

    /// <summary>
    /// Records an item cancelled event
    /// </summary>
    /// <param name="saleItem">The sale item that was cancelled</param>
    /// <param name="reason">The reason for cancellation</param>
    /// <returns>A task that represents the event recording operation</returns>
    public async Task RecordItemCancelledAsync(SaleItem saleItem, string reason)
    {
        if (saleItem == null)
            return;

        var message = $"ItemCancelado: Item ID {saleItem.Id} cancelled from sale {saleItem.SaleId}. Product: {saleItem.ProductName}, Quantity: {saleItem.Quantity}, Reason: {reason}";
        Console.WriteLine(message);

        await Task.CompletedTask;
    }

    /// <summary>
    /// Records a sale status change event
    /// </summary>
    /// <param name="sale">The sale that had its status changed</param>
    /// <param name="oldStatus">The previous status</param>
    /// <param name="newStatus">The new status</param>
    /// <returns>A task that represents the event recording operation</returns>
    public async Task RecordStatusChangedAsync(Sale sale, SaleStatus oldStatus, SaleStatus newStatus)
    {
        if (sale == null)
            return;

        var message = $"StatusChanged: Sale ID {sale.Id} status changed from {oldStatus} to {newStatus} for customer {sale.Customer?.FullName}";
        Console.WriteLine(message);

        await Task.CompletedTask;
    }
}

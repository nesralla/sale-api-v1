using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Domain.Exceptions;

namespace Ambev.DeveloperEvaluation.Domain.Services;

/// <summary>
/// Service for managing sales operations with business logic
/// </summary>
public class SaleService : ISaleService
{
    private readonly ISaleRepository _saleRepository;
    private readonly ISaleDiscountService _discountService;

    /// <summary>
    /// Initializes a new instance of SaleService
    /// </summary>
    /// <param name="saleRepository">The sale repository</param>
    /// <param name="discountService">The discount service</param>
    public SaleService(ISaleRepository saleRepository, ISaleDiscountService discountService)
    {
        _saleRepository = saleRepository ?? throw new ArgumentNullException(nameof(saleRepository));
        _discountService = discountService ?? throw new ArgumentNullException(nameof(discountService));
    }

    /// <summary>
    /// Creates a new sale with automatic discount calculation
    /// </summary>
    /// <param name="sale">The sale to create</param>
    /// <returns>The created sale with calculated discounts</returns>
    public async Task<Sale> CreateSaleAsync(Sale sale)
    {
        if (sale == null)
            throw new ArgumentNullException(nameof(sale));

        // Validar a venda
        var validationErrors = await sale.ValidateAsync();
        if (validationErrors.Any())
        {
            var errorMessages = string.Join("; ", validationErrors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}"));
            throw new DomainException($"Sale validation failed: {errorMessages}");
        }

        // Aplicar descontos baseados na quantidade
        sale = _discountService.ApplyQuantityDiscounts(sale);

        // Definir status inicial
        sale.Status = SaleStatus.Pending;
        sale.SaleDate = DateTime.UtcNow;

        // Salvar no repositório
        return await _saleRepository.AddAsync(sale);
    }

    /// <summary>
    /// Updates an existing sale
    /// </summary>
    /// <param name="sale">The sale to update</param>
    /// <returns>The updated sale</returns>
    public async Task<Sale> UpdateSaleAsync(Sale sale)
    {
        if (sale == null)
            throw new ArgumentNullException(nameof(sale));

        // Verificar se a venda existe
        var existingSale = await _saleRepository.GetByIdAsync(sale.Id);
        if (existingSale == null)
            throw new DomainException($"Sale with ID {sale.Id} not found.");

        // Não permitir alteração de vendas canceladas ou finalizadas
        if (existingSale.Status == SaleStatus.Cancelled || existingSale.Status == SaleStatus.Completed)
            throw new DomainException($"Cannot update sale with status {existingSale.Status}.");

        // Validar a venda atualizada
        var validationErrors = await sale.ValidateAsync();
        if (validationErrors.Any())
        {
            var errorMessages = string.Join("; ", validationErrors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}"));
            throw new DomainException($"Sale validation failed: {errorMessages}");
        }

        // Aplicar descontos baseados na quantidade
        sale = _discountService.ApplyQuantityDiscounts(sale);

        // Manter o status original se não foi alterado
        if (sale.Status == SaleStatus.Pending)
            sale.Status = existingSale.Status;

        // Atualizar no repositório
        return await _saleRepository.UpdateAsync(sale);
    }

    /// <summary>
    /// Cancels a sale
    /// </summary>
    /// <param name="saleId">The ID of the sale to cancel</param>
    /// <param name="reason">The reason for cancellation</param>
    /// <returns>The cancelled sale</returns>
    public async Task<Sale> CancelSaleAsync(Guid saleId, string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
            throw new DomainException("Cancellation reason is required.");

        var sale = await _saleRepository.GetByIdAsync(saleId);
        if (sale == null)
            throw new DomainException($"Sale with ID {saleId} not found.");

        if (sale.Status == SaleStatus.Cancelled)
            throw new DomainException("Sale is already cancelled.");

        if (sale.Status == SaleStatus.Completed)
            throw new DomainException("Cannot cancel a completed sale.");

        // Cancelar a venda
        sale.Cancel();
        sale.Notes = $"{sale.Notes}\nCancelled: {reason}".Trim();

        return await _saleRepository.UpdateAsync(sale);
    }

    /// <summary>
    /// Approves a sale
    /// </summary>
    /// <param name="saleId">The ID of the sale to approve</param>
    /// <returns>The approved sale</returns>
    public async Task<Sale> ApproveSaleAsync(Guid saleId)
    {
        var sale = await _saleRepository.GetByIdAsync(saleId);
        if (sale == null)
            throw new DomainException($"Sale with ID {saleId} not found.");

        if (sale.Status != SaleStatus.Pending)
            throw new DomainException($"Cannot approve sale with status {sale.Status}.");

        // Aprovar a venda
        sale.Approve();

        return await _saleRepository.UpdateAsync(sale);
    }

    /// <summary>
    /// Completes a sale
    /// </summary>
    /// <param name="saleId">The ID of the sale to complete</param>
    /// <returns>The completed sale</returns>
    public async Task<Sale> CompleteSaleAsync(Guid saleId)
    {
        var sale = await _saleRepository.GetByIdAsync(saleId);
        if (sale == null)
            throw new DomainException($"Sale with ID {saleId} not found.");

        if (sale.Status != SaleStatus.Approved)
            throw new DomainException($"Cannot complete sale with status {sale.Status}.");

        // Completar a venda
        sale.Complete();

        return await _saleRepository.UpdateAsync(sale);
    }

    /// <summary>
    /// Gets sales summary statistics
    /// </summary>
    /// <param name="startDate">Start date for the period</param>
    /// <param name="endDate">End date for the period</param>
    /// <returns>Sales summary statistics</returns>
    public async Task<SalesSummary> GetSalesSummaryAsync(DateTime startDate, DateTime endDate)
    {
        if (startDate > endDate)
            throw new DomainException("Start date cannot be after end date.");

        var sales = await _saleRepository.GetByDateRangeAsync(startDate, endDate);

        var summary = new SalesSummary
        {
            TotalSales = sales.Count(),
            TotalRevenue = sales.Where(s => s.Status != SaleStatus.Cancelled).Sum(s => s.FinalAmount),
            TotalDiscounts = sales.Where(s => s.Status != SaleStatus.Cancelled).Sum(s => s.DiscountAmount),
            CancelledSales = sales.Count(s => s.Status == SaleStatus.Cancelled),
            CompletedSales = sales.Count(s => s.Status == SaleStatus.Completed),
            PendingSales = sales.Count(s => s.Status == SaleStatus.Pending)
        };

        return summary;
    }
}

using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Exceptions;

namespace Ambev.DeveloperEvaluation.Domain.Services;

/// <summary>
/// Service for applying quantity-based discounts to sales according to business rules
/// </summary>
public class SaleDiscountService : ISaleDiscountService
{
    /// <summary>
    /// Applies quantity-based discounts to sale items according to business rules
    /// </summary>
    /// <param name="sale">The sale to apply discounts to</param>
    /// <returns>The sale with applied discounts</returns>
    public Sale ApplyQuantityDiscounts(Sale sale)
    {
        if (sale == null)
            throw new ArgumentNullException(nameof(sale));

        // Validar quantidades antes de aplicar descontos
        if (!ValidateSaleQuantities(sale))
            throw new DomainException("Sale contains items with quantities that exceed the maximum allowed limit (20 items per product).");

        foreach (var item in sale.Items)
        {
            // Aplicar desconto baseado na quantidade
            var discountPercentage = GetDiscountPercentage(item.Quantity);
            item.ApplyDiscount(discountPercentage);
        }

        // Recalcular totais da venda
        sale.TotalAmount = sale.Items.Sum(i => i.Subtotal);
        sale.DiscountAmount = sale.Items.Sum(i => i.Subtotal - i.FinalAmount);
        sale.CalculateFinalAmount();

        return sale;
    }

    /// <summary>
    /// Validates if a sale can be processed based on quantity rules
    /// </summary>
    /// <param name="sale">The sale to validate</param>
    /// <returns>True if the sale is valid, false otherwise</returns>
    public bool ValidateSaleQuantities(Sale sale)
    {
        if (sale?.Items == null)
            return false;

        // Verificar se algum item tem mais de 20 unidades (não permitido)
        return !sale.Items.Any(item => item.Quantity > 20);
    }

    /// <summary>
    /// Gets the discount percentage for a given quantity according to business rules
    /// </summary>
    /// <param name="quantity">The quantity to calculate discount for</param>
    /// <returns>The discount percentage (0-100)</returns>
    public decimal GetDiscountPercentage(int quantity)
    {
        if (quantity <= 0)
            return 0;

        // Regras de negócio conforme especificado:
        // +4 itens iguais → 10% desconto
        // 10 a 20 itens iguais → 20% desconto
        // >20 itens iguais → não permitir venda (validado em ValidateSaleQuantities)
        // <4 itens iguais → sem desconto

        if (quantity >= 10 && quantity <= 20)
            return 20;
        else if (quantity >= 4 && quantity < 10)
            return 10;
        else
            return 0;
    }
}

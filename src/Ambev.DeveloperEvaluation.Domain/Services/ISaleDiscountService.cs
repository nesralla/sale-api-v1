using Ambev.DeveloperEvaluation.Domain.Entities;

namespace Ambev.DeveloperEvaluation.Domain.Services;

/// <summary>
/// Service interface for applying discount rules to sales
/// </summary>
public interface ISaleDiscountService
{
    /// <summary>
    /// Applies quantity-based discounts to sale items according to business rules
    /// </summary>
    /// <param name="sale">The sale to apply discounts to</param>
    /// <returns>The sale with applied discounts</returns>
    Sale ApplyQuantityDiscounts(Sale sale);

    /// <summary>
    /// Validates if a sale can be processed based on quantity rules
    /// </summary>
    /// <param name="sale">The sale to validate</param>
    /// <returns>True if the sale is valid, false otherwise</returns>
    bool ValidateSaleQuantities(Sale sale);

    /// <summary>
    /// Gets the discount percentage for a given quantity
    /// </summary>
    /// <param name="quantity">The quantity to calculate discount for</param>
    /// <returns>The discount percentage (0-100)</returns>
    decimal GetDiscountPercentage(int quantity);
}

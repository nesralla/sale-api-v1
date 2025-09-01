using Ambev.DeveloperEvaluation.Domain.Repositories;
using Microsoft.EntityFrameworkCore.Storage;

namespace Ambev.DeveloperEvaluation.ORM.Repositories;

/// <summary>
/// Unit of Work pattern interface for managing transactions and repositories
/// </summary>
public interface IUnitOfWork : IDisposable
{
    /// <summary>
    /// Gets the user repository
    /// </summary>
    IUserRepository Users { get; }

    /// <summary>
    /// Gets the sale repository
    /// </summary>
    ISaleRepository Sales { get; }

    /// <summary>
    /// Gets the sale item repository
    /// </summary>
    SaleItemRepository SaleItems { get; }

    /// <summary>
    /// Begins a new transaction
    /// </summary>
    /// <returns>The transaction</returns>
    Task<IDbContextTransaction> BeginTransactionAsync();

    /// <summary>
    /// Commits all changes to the database
    /// </summary>
    /// <returns>The number of affected entries</returns>
    Task<int> SaveChangesAsync();

    /// <summary>
    /// Commits the current transaction
    /// </summary>
    Task CommitTransactionAsync();

    /// <summary>
    /// Rolls back the current transaction
    /// </summary>
    Task RollbackTransactionAsync();
}

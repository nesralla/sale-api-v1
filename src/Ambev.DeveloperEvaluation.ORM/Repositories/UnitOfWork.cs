using Ambev.DeveloperEvaluation.Domain.Repositories;
using Microsoft.EntityFrameworkCore.Storage;

namespace Ambev.DeveloperEvaluation.ORM.Repositories;

/// <summary>
/// Unit of Work implementation for managing transactions and repositories
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly DefaultContext _context;
    private IDbContextTransaction? _currentTransaction;
    private IUserRepository? _userRepository;
    private ISaleRepository? _saleRepository;
    private SaleItemRepository? _saleItemRepository;
    private bool _disposed;

    /// <summary>
    /// Initializes a new instance of UnitOfWork
    /// </summary>
    /// <param name="context">The database context</param>
    public UnitOfWork(DefaultContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Gets the user repository
    /// </summary>
    public IUserRepository Users => _userRepository ??= new UserRepository(_context);

    /// <summary>
    /// Gets the sale repository
    /// </summary>
    public ISaleRepository Sales => _saleRepository ??= new SaleRepository(_context);

    /// <summary>
    /// Gets the sale item repository
    /// </summary>
    public SaleItemRepository SaleItems => _saleItemRepository ??= new SaleItemRepository(_context);

    /// <summary>
    /// Begins a new transaction
    /// </summary>
    /// <returns>The transaction</returns>
    public async Task<IDbContextTransaction> BeginTransactionAsync()
    {
        if (_currentTransaction != null)
            return _currentTransaction;

        _currentTransaction = await _context.Database.BeginTransactionAsync();
        return _currentTransaction;
    }

    /// <summary>
    /// Commits all changes to the database
    /// </summary>
    /// <returns>The number of affected entries</returns>
    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Commits the current transaction
    /// </summary>
    public async Task CommitTransactionAsync()
    {
        try
        {
            if (_currentTransaction != null)
            {
                await _currentTransaction.CommitAsync();
                await _currentTransaction.DisposeAsync();
                _currentTransaction = null;
            }
        }
        catch
        {
            await RollbackTransactionAsync();
            throw;
        }
    }

    /// <summary>
    /// Rolls back the current transaction
    /// </summary>
    public async Task RollbackTransactionAsync()
    {
        try
        {
            if (_currentTransaction != null)
            {
                await _currentTransaction.RollbackAsync();
                await _currentTransaction.DisposeAsync();
                _currentTransaction = null;
            }
        }
        catch
        {
            // Log error if needed
            throw;
        }
    }

    /// <summary>
    /// Disposes the unit of work
    /// </summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Disposes the unit of work
    /// </summary>
    /// <param name="disposing">True if disposing</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed && disposing)
        {
            _currentTransaction?.Dispose();
            _context?.Dispose();
            _disposed = true;
        }
    }
}

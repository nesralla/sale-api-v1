using System.Linq.Expressions;

namespace Ambev.DeveloperEvaluation.Domain.Specifications;

/// <summary>
/// Base interface for specifications that define query criteria.
/// </summary>
/// <typeparam name="T">The type of entity the specification applies to.</typeparam>
public interface ISpecification<T>
{
    /// <summary>
    /// Gets the criteria expression for filtering entities.
    /// </summary>
    Expression<Func<T, bool>>? Criteria { get; }

    /// <summary>
    /// Gets the collection of include expressions for eager loading related entities.
    /// </summary>
    List<Expression<Func<T, object>>> Includes { get; }

    /// <summary>
    /// Gets the collection of include string expressions for eager loading related entities.
    /// </summary>
    List<string> IncludeStrings { get; }

    /// <summary>
    /// Gets the expression for ordering entities.
    /// </summary>
    Expression<Func<T, object>>? OrderBy { get; }

    /// <summary>
    /// Gets the expression for ordering entities in descending order.
    /// </summary>
    Expression<Func<T, object>>? OrderByDescending { get; }

    /// <summary>
    /// Gets the number of entities to take.
    /// </summary>
    int Take { get; }

    /// <summary>
    /// Gets the number of entities to skip.
    /// </summary>
    int Skip { get; }

    /// <summary>
    /// Gets a value indicating whether paging is enabled.
    /// </summary>
    bool IsPagingEnabled { get; }

    /// <summary>
    /// Gets a value indicating whether the query should track changes.
    /// </summary>
    bool IsTrackingEnabled { get; }
}

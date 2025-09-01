using System.Linq.Expressions;

namespace Ambev.DeveloperEvaluation.Domain.Specifications;

/// <summary>
/// Base class for specifications that provides common functionality.
/// </summary>
/// <typeparam name="T">The type of entity the specification applies to.</typeparam>
public abstract class BaseSpecification<T> : ISpecification<T>
{
    /// <summary>
    /// Gets or sets the criteria expression for filtering entities.
    /// </summary>
    public Expression<Func<T, bool>>? Criteria { get; private set; }

    /// <summary>
    /// Gets the collection of include expressions for eager loading related entities.
    /// </summary>
    public List<Expression<Func<T, object>>> Includes { get; } = new();

    /// <summary>
    /// Gets the collection of include string expressions for eager loading related entities.
    /// </summary>
    public List<string> IncludeStrings { get; } = new();

    /// <summary>
    /// Gets or sets the expression for ordering entities.
    /// </summary>
    public Expression<Func<T, object>>? OrderBy { get; private set; }

    /// <summary>
    /// Gets or sets the expression for ordering entities in descending order.
    /// </summary>
    public Expression<Func<T, object>>? OrderByDescending { get; private set; }

    /// <summary>
    /// Gets or sets the number of entities to take.
    /// </summary>
    public int Take { get; private set; }

    /// <summary>
    /// Gets or sets the number of entities to skip.
    /// </summary>
    public int Skip { get; private set; }

    /// <summary>
    /// Gets a value indicating whether paging is enabled.
    /// </summary>
    public bool IsPagingEnabled { get; private set; }

    /// <summary>
    /// Gets or sets a value indicating whether the query should track changes.
    /// </summary>
    public bool IsTrackingEnabled { get; set; } = true;

    /// <summary>
    /// Adds a criteria expression to the specification.
    /// </summary>
    /// <param name="criteria">The criteria expression to add.</param>
    protected void AddCriteria(Expression<Func<T, bool>> criteria)
    {
        Criteria = criteria;
    }

    /// <summary>
    /// Adds an include expression for eager loading related entities.
    /// </summary>
    /// <param name="includeExpression">The include expression to add.</param>
    protected void AddInclude(Expression<Func<T, object>> includeExpression)
    {
        Includes.Add(includeExpression);
    }

    /// <summary>
    /// Adds an include string for eager loading related entities.
    /// </summary>
    /// <param name="includeString">The include string to add.</param>
    protected void AddInclude(string includeString)
    {
        IncludeStrings.Add(includeString);
    }

    /// <summary>
    /// Sets the ordering expression for the specification.
    /// </summary>
    /// <param name="orderByExpression">The ordering expression.</param>
    protected void AddOrderBy(Expression<Func<T, object>> orderByExpression)
    {
        OrderBy = orderByExpression;
    }

    /// <summary>
    /// Sets the descending ordering expression for the specification.
    /// </summary>
    /// <param name="orderByDescExpression">The descending ordering expression.</param>
    protected void AddOrderByDescending(Expression<Func<T, object>> orderByDescExpression)
    {
        OrderByDescending = orderByDescExpression;
    }

    /// <summary>
    /// Enables paging for the specification.
    /// </summary>
    /// <param name="skip">The number of entities to skip.</param>
    /// <param name="take">The number of entities to take.</param>
    protected void ApplyPaging(int skip, int take)
    {
        Skip = skip;
        Take = take;
        IsPagingEnabled = true;
    }
}

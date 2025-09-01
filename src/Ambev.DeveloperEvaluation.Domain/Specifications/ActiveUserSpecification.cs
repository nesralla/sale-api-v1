using Ambev.DeveloperEvaluation.Domain.Entities;

namespace Ambev.DeveloperEvaluation.Domain.Specifications;

/// <summary>
/// Specification for retrieving active users.
/// </summary>
public class ActiveUserSpecification : BaseSpecification<User>
{
    /// <summary>
    /// Initializes a new instance of the ActiveUserSpecification class.
    /// </summary>
    public ActiveUserSpecification()
    {
        AddCriteria(user => user.IsActive && user.Status == Domain.Enums.UserStatus.Active);
        AddOrderBy(user => user.CreatedAt);
    }
}

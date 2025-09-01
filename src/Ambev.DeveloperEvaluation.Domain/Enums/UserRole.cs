namespace Ambev.DeveloperEvaluation.Domain.Enums;

/// <summary>
/// Represents the role of a user in the system.
/// </summary>
public enum UserRole
{
    /// <summary>
    /// No role assigned.
    /// </summary>
    None = 0,

    /// <summary>
    /// Customer role with limited access.
    /// </summary>
    Customer,

    /// <summary>
    /// Manager role with moderate access.
    /// </summary>
    Manager,

    /// <summary>
    /// Administrator role with full access.
    /// </summary>
    Admin,

    /// <summary>
    /// Sales representative role.
    /// </summary>
    SalesRep
}

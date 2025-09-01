namespace Ambev.DeveloperEvaluation.Domain.Enums;

/// <summary>
/// Represents the status of a user account.
/// </summary>
public enum UserStatus
{
    /// <summary>
    /// Unknown status.
    /// </summary>
    Unknown = 0,

    /// <summary>
    /// User account is active and can access the system.
    /// </summary>
    Active,

    /// <summary>
    /// User account is inactive and cannot access the system.
    /// </summary>
    Inactive,

    /// <summary>
    /// User account is suspended due to policy violations.
    /// </summary>
    Suspended,

    /// <summary>
    /// User account is pending activation.
    /// </summary>
    Pending
}

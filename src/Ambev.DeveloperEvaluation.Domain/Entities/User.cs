using Ambev.DeveloperEvaluation.Common.Security;
using Ambev.DeveloperEvaluation.Common.Validation;
using Ambev.DeveloperEvaluation.Domain.Common;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Domain.Validation;

namespace Ambev.DeveloperEvaluation.Domain.Entities;

/// <summary>
/// Represents a user in the system with authentication and profile information.
/// This entity follows domain-driven design principles and includes business rules validation.
/// </summary>
public class User : BaseEntity, IUser
{
    /// <summary>
    /// Gets or sets the user's username.
    /// Must not be null or empty and should be unique.
    /// </summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the user's full name.
    /// Must not be null or empty and should contain both first and last names.
    /// </summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the user's email address.
    /// Must be a valid email format and is used as a unique identifier for authentication.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the user's phone number.
    /// Must be a valid phone number format following the pattern (XX) XXXXX-XXXX.
    /// </summary>
    public string Phone { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the hashed password for authentication.
    /// Password must meet security requirements: minimum 8 characters, at least one uppercase letter,
    /// one lowercase letter, one number, and one special character.
    /// </summary>
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the user's role in the system.
    /// Determines the user's permissions and access levels.
    /// </summary>
    public UserRole Role { get; set; }

    /// <summary>
    /// Gets or sets the user's current status.
    /// Indicates whether the user is active, inactive, or blocked in the system.
    /// </summary>
    public UserStatus Status { get; set; }

    /// <summary>
    /// Gets the unique identifier of the user.
    /// </summary>
    /// <returns>The user's ID as a string.</returns>
    string IUser.Id => Id.ToString();

    /// <summary>
    /// Gets the username.
    /// </summary>
    /// <returns>The username.</returns>
    string IUser.Username => Username;

    /// <summary>
    /// Gets the user's role in the system.
    /// </summary>
    /// <returns>The user's role as a string.</returns>
    string IUser.Role => Role.ToString();

    /// <summary>
    /// Initializes a new instance of the User class.
    /// </summary>
    public User()
    {
        Status = UserStatus.Pending;
        Role = UserRole.Customer;
    }

    /// <summary>
    /// Performs validation of the user entity using the UserValidator rules.
    /// </summary>
    /// <returns>
    /// A <see cref="ValidationResultDetail"/> containing:
    /// - IsValid: Indicates whether all validation rules passed
    /// - Errors: Collection of validation errors if any rules failed
    /// </returns>
    public ValidationResultDetail Validate()
    {
        var validator = new UserValidator();
        var result = validator.Validate(this);
        return new ValidationResultDetail
        {
            IsValid = result.IsValid,
            Errors = result.Errors.Select(o => (ValidationErrorDetail)o)
        };
    }

    /// <summary>
    /// Validates the entity asynchronously.
    /// </summary>
    /// <returns>A task that represents the validation operation.</returns>
    public override async Task<IEnumerable<ValidationErrorDetail>> ValidateAsync()
    {
        var validationResult = Validate();
        return validationResult.Errors;
    }

    /// <summary>
    /// Activates the user account.
    /// Changes the user's status to Active.
    /// </summary>
    public override void Activate()
    {
        Status = UserStatus.Active;
        MarkAsUpdated(Username);
    }

    /// <summary>
    /// Deactivates the user account.
    /// Changes the user's status to Inactive.
    /// </summary>
    public override void Deactivate()
    {
        Status = UserStatus.Inactive;
        MarkAsUpdated(Username);
    }

    /// <summary>
    /// Suspends the user account.
    /// Changes the user's status to Suspended.
    /// </summary>
    public void Suspend()
    {
        Status = UserStatus.Suspended;
        MarkAsUpdated(Username);
    }

    /// <summary>
    /// Changes the user's password.
    /// </summary>
    /// <param name="newPassword">The new password to set.</param>
    public void ChangePassword(string newPassword)
    {
        Password = newPassword;
        MarkAsUpdated(Username);
    }

    /// <summary>
    /// Updates the user's profile information.
    /// </summary>
    /// <param name="fullName">The new full name.</param>
    /// <param name="phone">The new phone number.</param>
    public void UpdateProfile(string fullName, string phone)
    {
        FullName = fullName;
        Phone = phone;
        MarkAsUpdated(Username);
    }
}

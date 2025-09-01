using FluentValidation;
using Ambev.DeveloperEvaluation.Domain.Entities;

namespace Ambev.DeveloperEvaluation.Domain.Validation;

/// <summary>
/// Validator for the User entity using FluentValidation.
/// </summary>
public class UserValidator : AbstractValidator<User>
{
    /// <summary>
    /// Initializes a new instance of the UserValidator class.
    /// </summary>
    public UserValidator()
    {
        RuleFor(user => user.Username)
            .NotEmpty().WithMessage("Username is required.")
            .Length(3, 50).WithMessage("Username must be between 3 and 50 characters.")
            .Matches(@"^[a-zA-Z0-9_]+$").WithMessage("Username can only contain letters, numbers, and underscores.");

        RuleFor(user => user.FullName)
            .NotEmpty().WithMessage("Full name is required.")
            .Length(2, 100).WithMessage("Full name must be between 2 and 100 characters.")
            .Matches(@"^[a-zA-ZÀ-ÿ\s]+$").WithMessage("Full name can only contain letters and spaces.");

        RuleFor(user => user.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Email must be a valid email address.")
            .MaximumLength(100).WithMessage("Email cannot exceed 100 characters.");

        RuleFor(user => user.Phone)
            .NotEmpty().WithMessage("Phone number is required.")
            .Matches(@"^\(\d{2}\)\s\d{5}-\d{4}$").WithMessage("Phone number must follow the format (XX) XXXXX-XXXX.");

        RuleFor(user => user.Password)
            .NotEmpty().WithMessage("Password is required.")
            .MinimumLength(8).WithMessage("Password must be at least 8 characters long.")
            .Matches(@"[A-Z]").WithMessage("Password must contain at least one uppercase letter.")
            .Matches(@"[a-z]").WithMessage("Password must contain at least one lowercase letter.")
            .Matches(@"[0-9]").WithMessage("Password must contain at least one number.")
            .Matches(@"[^a-zA-Z0-9]").WithMessage("Password must contain at least one special character.");

        RuleFor(user => user.Role)
            .IsInEnum().WithMessage("Role must be a valid user role.")
            .NotEqual(Domain.Enums.UserRole.None).WithMessage("Role cannot be None.");

        RuleFor(user => user.Status)
            .IsInEnum().WithMessage("Status must be a valid user status.")
            .NotEqual(Domain.Enums.UserStatus.Unknown).WithMessage("Status cannot be Unknown.");
    }
}

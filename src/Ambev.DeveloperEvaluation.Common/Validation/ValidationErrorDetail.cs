using FluentValidation.Results;

namespace Ambev.DeveloperEvaluation.Common.Validation;

public class ValidationErrorDetail
{
    public string PropertyName { get; init; } = string.Empty;
    public string ErrorMessage { get; init; } = string.Empty;
    public object? AttemptedValue { get; init; }
    public string ErrorCode { get; init; } = string.Empty;

    public ValidationErrorDetail()
    {
    }

    public ValidationErrorDetail(string propertyName, string errorMessage)
    {
        PropertyName = propertyName;
        ErrorMessage = errorMessage;
    }

    public ValidationErrorDetail(string propertyName, string errorMessage, object? attemptedValue, string errorCode = "")
    {
        PropertyName = propertyName;
        ErrorMessage = errorMessage;
        AttemptedValue = attemptedValue;
        ErrorCode = errorCode;
    }

    public static explicit operator ValidationErrorDetail(ValidationFailure validationFailure)
    {
        return new ValidationErrorDetail
        {
            PropertyName = validationFailure.PropertyName,
            ErrorMessage = validationFailure.ErrorMessage,
            AttemptedValue = validationFailure.AttemptedValue,
            ErrorCode = validationFailure.ErrorCode ?? string.Empty
        };
    }
}

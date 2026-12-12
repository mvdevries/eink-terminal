using EinkTerminal.Domain.Common;
using FluentValidation.Results;

namespace EinkTerminal.Application.Common;

public static class ValidationResultExtensions
{
    public static Error ToError(this ValidationResult result)
    {
        var failure = result.Errors[0];
        return Error.Invalid(failure.ErrorCode ?? "validation.invalid", failure.ErrorMessage);
    }
}

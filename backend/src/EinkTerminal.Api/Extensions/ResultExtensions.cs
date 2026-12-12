using EinkTerminal.Domain.Common;

namespace EinkTerminal.Api.Extensions;

public static class ResultExtensions
{
    public static IResult ToProblem(this Error error)
    {
        var statusCode = error.Type switch
        {
            ErrorType.Invalid => StatusCodes.Status400BadRequest,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            ErrorType.None => throw new InvalidOperationException("A successful result has no error to show."),
            _ => StatusCodes.Status500InternalServerError,
        };

        var type = error.Type is ErrorType.Invalid or ErrorType.Conflict
            ? "business-rule-validation"
            : null;

        return Results.Problem(title: error.Code, detail: error.Message, statusCode: statusCode, type: type);
    }
}

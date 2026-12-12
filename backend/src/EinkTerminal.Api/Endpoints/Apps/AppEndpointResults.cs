using EinkTerminal.Domain.Common;

namespace EinkTerminal.Api.Endpoints.Apps;

public static class AppEndpointResults
{
    public static IResult Problem(Error error) =>
        Results.Problem(title: error.Code, detail: error.Message, statusCode: StatusFor(error.Type));

    private static int StatusFor(ErrorType type) => type switch
    {
        ErrorType.NotFound => StatusCodes.Status404NotFound,
        ErrorType.Forbidden => StatusCodes.Status403Forbidden,
        ErrorType.Conflict => StatusCodes.Status409Conflict,
        _ => StatusCodes.Status400BadRequest,
    };
}

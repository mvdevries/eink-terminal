namespace EinkTerminal.Api.Endpoints;

public static class EndpointResults
{
    public static IResult NotImplementedYet() =>
        Results.Problem(
            title: "not_implemented",
            detail: "This endpoint is built in a later track.",
            statusCode: StatusCodes.Status501NotImplemented);
}

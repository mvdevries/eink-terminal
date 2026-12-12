using EinkTerminal.Api.Extensions;
using EinkTerminal.Application.Features.Devices;
using EinkTerminal.Domain.Common;

namespace EinkTerminal.Api.Endpoints.Device;

public static class DeviceProblems
{
    public static IResult ToDeviceProblem(this Error error) =>
        error.Code == DeviceErrors.Unauthorized.Code
            ? Results.Problem(title: error.Code, detail: error.Message, statusCode: StatusCodes.Status401Unauthorized)
            : error.ToProblem();

    public static IResult PayloadTooLarge() =>
        Results.Problem(
            title: "device_log.payload_too_large",
            detail: "The request body is too large.",
            statusCode: StatusCodes.Status413PayloadTooLarge);

    public static IResult InvalidBody() =>
        Results.Problem(
            title: "device_log.body_invalid",
            detail: "The request body is not valid.",
            statusCode: StatusCodes.Status400BadRequest);
}

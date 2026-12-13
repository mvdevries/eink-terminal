using EinkTerminal.DeviceSimulator.Imaging;
using EinkTerminal.DeviceSimulator.Persistence;

namespace EinkTerminal.DeviceSimulator.Endpoints;

public static class SimulatorEndpoints
{
    public static IEndpointRouteBuilder MapSimulatorEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/sim");
        group.MapGet("status", (SimulatorControl control) => Results.Ok(control.Status()));
        group.MapPut("settings", UpdateSettings);
        group.MapPost("button", (SimulatorControl control) => Execute(control.PressButton));
        group.MapPost("restart", (SimulatorControl control) => Execute(control.Restart));
        group.MapPost("wake", (SimulatorControl control) => Execute(control.Wake));
        group.MapDelete("registration", (SimulatorControl control) => Execute(control.ForgetRegistration));
        group.MapGet("image", ImageAsync);
        return app;
    }

    private static IResult UpdateSettings(SettingsUpdate update, SimulatorControl control)
    {
        var errors = control.UpdateSettings(update);
        return errors.Count == 0 ? Results.Ok(control.Status()) : Results.ValidationProblem(errors);
    }

    private static async Task<IResult> ImageAsync(ImageStore images, DeviceStateHolder state, CancellationToken cancellationToken)
    {
        var content = await images.ReadAsync(cancellationToken);
        var contentType = state.Current.Screen.ImageContentType ?? ImageInspector.PngContentType;
        return content is null
            ? Results.NotFound()
            : Results.File(content, ImageInspector.DecoderContentType(contentType));
    }

    private static IResult Execute(Action command)
    {
        command();
        return Results.NoContent();
    }
}

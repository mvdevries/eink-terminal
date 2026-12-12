using System.Text.Json;
using EinkTerminal.Api.Contracts.Device;
using EinkTerminal.Application.Features.Devices;
using EinkTerminal.Application.Ports;

namespace EinkTerminal.Api.Endpoints.Device;

public sealed class DeviceProtocolEndpoints : IEndpoint
{
    private const string PendingMessage = "Device registered, waiting to be claimed.";

    private const string ImageContentType = "image/png";
    private const string ImageExtension = ".png";

    private static readonly JsonSerializerOptions BodyOptions = new(JsonSerializerDefaults.Web);

    public void Configure(IEndpointRouteBuilder app)
    {
        var group = app.MapDevice();
        group.MapGet("setup", SetupAsync)
            .WithName("DeviceSetup").Produces<SetupResponse>();
        group.MapGet("display", DisplayAsync)
            .WithName("DeviceDisplay").Produces<DisplayResponse>();
        group.MapGet("display/current", DisplayAsync)
            .WithName("DeviceDisplayCurrent").Produces<DisplayResponse>();
        group.MapPost("log", LogAsync)
            .WithName("DeviceLog").Accepts<LogRequest>("application/json").Produces(StatusCodes.Status204NoContent);
        group.MapGet("images/{filename}", ImageAsync)
            .WithName("DeviceImage").Produces(StatusCodes.Status200OK, contentType: "image/png")
            .Produces(StatusCodes.Status404NotFound);
    }

    private static async Task<IResult> SetupAsync(HttpRequest request, SetupDevice setup, CancellationToken cancellationToken)
    {
        var result = await setup.ExecuteAsync(DeviceRequestReader.ReadHeaders(request), cancellationToken);
        return result.IsSuccess
            ? Results.Ok(new SetupResponse(
                StatusCodes.Status200OK,
                result.Value.ApiKey,
                result.Value.Device.Pairing.FriendlyId,
                result.Value.ImageUrl,
                PendingMessage))
            : result.Error.ToDeviceProblem();
    }

    private static async Task<IResult> DisplayAsync(HttpRequest request, GetDeviceDisplay display, CancellationToken cancellationToken)
    {
        var result = await display.ExecuteAsync(DeviceRequestReader.ReadRequest(request, ReadOnlyMemory<byte>.Empty), cancellationToken);
        return result.IsSuccess ? Results.Ok(ToResponse(result.Value)) : result.Error.ToDeviceProblem();
    }

    private static async Task<IResult> ImageAsync(string filename, IImageStore images, CancellationToken cancellationToken)
    {
        var storedName = ToStoredImageName(filename);
        if (storedName is null)
        {
            return Results.NotFound();
        }

        var stream = await images.OpenReadAsync(storedName, cancellationToken);
        return stream is null ? Results.NotFound() : Results.File(stream, ImageContentType);
    }

    private static string? ToStoredImageName(string filename)
    {
        if (string.IsNullOrWhiteSpace(filename) || !string.Equals(Path.GetFileName(filename), filename, StringComparison.Ordinal))
        {
            return null;
        }

        return filename.EndsWith(ImageExtension, StringComparison.OrdinalIgnoreCase) ? filename : filename + ImageExtension;
    }

    private static async Task<IResult> LogAsync(HttpRequest request, RecordDeviceLogs logs, CancellationToken cancellationToken)
    {
        var body = await DeviceRequestReader.ReadBodyAsync(request, cancellationToken);
        if (body is null)
        {
            return DeviceProblems.PayloadTooLarge();
        }

        var entries = ParseEntries(body);
        if (entries is null)
        {
            return DeviceProblems.InvalidBody();
        }

        var result = await logs.ExecuteAsync(DeviceRequestReader.ReadRequest(request, body), entries, cancellationToken);
        return result.IsSuccess ? Results.NoContent() : result.Error.ToDeviceProblem();
    }

    private static IReadOnlyList<DeviceLogInput>? ParseEntries(byte[] body)
    {
        try
        {
            var parsed = JsonSerializer.Deserialize<LogRequest>(body, BodyOptions);
            return (parsed?.Logs ?? []).Select(ToInput).ToList();
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static DeviceLogInput ToInput(LogEntry entry) => new(
        entry.Message,
        entry.Level,
        entry.CreatedAt,
        entry.BatteryVoltage,
        entry.WifiSignal,
        entry.FirmwareVersion,
        entry.RefreshRate,
        entry.WakeReason);

    private static DisplayResponse ToResponse(DeviceDisplay display) => new(
        Status: 0,
        ImageUrl: display.ImageUrl,
        Filename: display.Filename,
        RefreshRate: display.RefreshRateSeconds,
        ResetFirmware: false,
        UpdateFirmware: false,
        FirmwareUrl: null,
        SpecialFunction: "none");
}

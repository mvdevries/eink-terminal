using EinkTerminal.Application.Features.QuickCycles;
using EinkTerminal.Application.Ports;
using EinkTerminal.Domain.Common;
using EinkTerminal.Domain.Devices;
using EinkTerminal.Infrastructure.Database;
using Microsoft.Extensions.Logging;

namespace EinkTerminal.Application.Features.Devices;

public sealed partial class GetDeviceDisplay(
    DatabaseContext database,
    DeviceAuthenticator authenticator,
    IDeviceDisplayResolver displayResolver,
    QuickCycleDisplay quickCycleDisplay,
    TimeProvider timeProvider,
    ILogger<GetDeviceDisplay> logger)
{
    public async Task<Result<DeviceDisplay>> ExecuteAsync(DeviceRequest request, CancellationToken cancellationToken)
    {
        var authenticated = await authenticator.AuthenticateAsync(request, cancellationToken);
        if (authenticated.IsFailure)
        {
            return authenticated.Error;
        }

        var device = authenticated.Value;
        var now = timeProvider.GetUtcNow();
        device.RecordContact(DeviceTelemetry.FromHeaders(request.Headers), now);
        await database.SaveChangesAsync(cancellationToken);

        var updateSource = request.Headers.UpdateSource;
        LogDisplayRequest(logger, device.Id.Value, WakeSource.ForLog(updateSource));

        var cycled = await QuickCycleDisplayAsync(device, updateSource, now, cancellationToken);
        if (cycled is not null)
        {
            return cycled;
        }

        return await displayResolver.ResolveAsync(device, cancellationToken);
    }

    private async Task<DeviceDisplay?> QuickCycleDisplayAsync(
        Device device,
        string? updateSource,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        return WakeSource.IsButtonPress(updateSource)
            ? await quickCycleDisplay.PressAsync(device, now, cancellationToken)
            : null;
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Display request from device {DeviceId} with Update-Source {UpdateSource}.")]
    private static partial void LogDisplayRequest(ILogger logger, Guid deviceId, string updateSource);
}

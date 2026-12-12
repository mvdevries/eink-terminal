using EinkTerminal.Application.Ports;
using EinkTerminal.Domain.Common;
using EinkTerminal.Infrastructure.Database;

namespace EinkTerminal.Application.Features.Devices;

public sealed class GetDeviceDisplay(
    DatabaseContext database,
    DeviceAuthenticator authenticator,
    IDeviceDisplayResolver displayResolver,
    TimeProvider timeProvider)
{
    public async Task<Result<DeviceDisplay>> ExecuteAsync(DeviceRequest request, CancellationToken cancellationToken)
    {
        var authenticated = await authenticator.AuthenticateAsync(request, cancellationToken);
        if (authenticated.IsFailure)
        {
            return authenticated.Error;
        }

        var device = authenticated.Value;
        device.RecordContact(DeviceTelemetry.FromHeaders(request.Headers), timeProvider.GetUtcNow());
        await database.SaveChangesAsync(cancellationToken);

        return await displayResolver.ResolveAsync(device, cancellationToken);
    }
}

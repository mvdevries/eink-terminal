using EinkTerminal.Application.Ports;
using EinkTerminal.Domain.Common;
using EinkTerminal.Domain.Devices;
using EinkTerminal.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Application.Features.Devices;

public sealed record SetupResult(Device Device, string ApiKey, string ImageUrl);

public sealed class SetupDevice(
    DatabaseContext database,
    ISecretProtector secretProtector,
    IDeviceDisplayResolver displayResolver,
    TimeProvider timeProvider)
{
    public const int MaxPendingDevices = 20;

    public async Task<Result<SetupResult>> ExecuteAsync(DeviceHeaders headers, CancellationToken cancellationToken)
    {
        var mac = Device.NormalizeMacAddress(headers.MacAddress);
        if (mac.IsFailure)
        {
            return mac.Error;
        }

        var device = await FindAsync(mac.Value, cancellationToken);
        var provisioned = device is null
            ? await ProvisionAsync(headers, cancellationToken)
            : ReuseIfPending(device);
        if (provisioned.IsFailure)
        {
            return provisioned.Error;
        }

        return await ToSetupResultAsync(provisioned.Value, headers, cancellationToken);
    }

    private async Task<Result<SetupResult>> ToSetupResultAsync(
        Device device,
        DeviceHeaders headers,
        CancellationToken cancellationToken)
    {
        device.RecordContact(DeviceTelemetry.FromHeaders(headers), timeProvider.GetUtcNow());
        await database.SaveChangesAsync(cancellationToken);

        var display = await displayResolver.ResolveAsync(device, cancellationToken);
        if (display.IsFailure)
        {
            return display.Error;
        }

        var apiKey = secretProtector.Unprotect(device.Pairing.AccessToken);
        return new SetupResult(device, apiKey, display.Value.ImageUrl);
    }

    private static Result<Device> ReuseIfPending(Device device) =>
        device.Pairing.Status == PairingStatus.Pending ? device : DeviceErrors.AlreadyClaimed;

    private async Task<Result<Device>> ProvisionAsync(DeviceHeaders headers, CancellationToken cancellationToken)
    {
        var pending = await database.Devices.CountAsync(
            candidate => candidate.Pairing.Status == PairingStatus.Pending,
            cancellationToken);
        if (pending >= MaxPendingDevices)
        {
            return DeviceErrors.TooManyPending;
        }

        var provisioned = Device.Provision(
            headers.MacAddress,
            headers.Model,
            secretProtector.Protect(DeviceCredentials.NewAccessToken()),
            await NewUniqueFriendlyIdAsync(cancellationToken),
            timeProvider.GetUtcNow());
        if (provisioned.IsFailure)
        {
            return provisioned.Error;
        }

        database.Devices.Add(provisioned.Value);
        return provisioned;
    }

    private async Task<string> NewUniqueFriendlyIdAsync(CancellationToken cancellationToken)
    {
        while (true)
        {
            var friendlyId = DeviceCredentials.NewFriendlyId();
            var taken = await database.Devices.AnyAsync(
                candidate => candidate.Pairing.FriendlyId == friendlyId,
                cancellationToken);
            if (!taken)
            {
                return friendlyId;
            }
        }
    }

    private Task<Device?> FindAsync(string macAddress, CancellationToken cancellationToken) =>
        database.Devices.FirstOrDefaultAsync(candidate => candidate.MacAddress == macAddress, cancellationToken);
}

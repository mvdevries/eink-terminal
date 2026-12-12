using EinkTerminal.Application.Ports;
using EinkTerminal.Domain.Common;
using EinkTerminal.Domain.Devices;

namespace EinkTerminal.Testing;

public sealed class FakeDeviceDisplayResolver : IDeviceDisplayResolver
{
    public const int RefreshRateSeconds = 900;
    public const string PendingPrefix = "pending-";
    public const string ContentPrefix = "screen-";

    public Task<Result<DeviceDisplay>> ResolveAsync(Device device, CancellationToken cancellationToken)
    {
        var pending = device.Pairing.Status == PairingStatus.Pending;
        var prefix = pending ? PendingPrefix : ContentPrefix;
        var filename = $"{prefix}{device.Pairing.FriendlyId.ToLowerInvariant()}-1781785364";
        var display = new DeviceDisplay(
            pending ? DisplayKind.Pending : DisplayKind.Content,
            $"http://eink.test/api/images/{filename}",
            filename,
            RefreshRateSeconds,
            null,
            null);

        return Task.FromResult(Result<DeviceDisplay>.Success(display));
    }
}

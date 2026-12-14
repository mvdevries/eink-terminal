using EinkTerminal.Domain.Common;
using EinkTerminal.Domain.Devices;

namespace EinkTerminal.Application.Ports;

public enum DisplayKind
{
    Content,
    Pending,
    Sleeping,
    NothingScheduled,
    Error,
}

public sealed record DeviceDisplay(
    DisplayKind Kind,
    string ImageUrl,
    string Filename,
    int RefreshRateSeconds,
    Guid? RenderId,
    DateTimeOffset? RenderedAt,
    DateTimeOffset? SleepUntil = null);

public interface IDeviceDisplayResolver
{
    Task<Result<DeviceDisplay>> ResolveAsync(Device device, CancellationToken cancellationToken);
}

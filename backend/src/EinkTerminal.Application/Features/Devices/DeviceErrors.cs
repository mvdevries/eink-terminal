using EinkTerminal.Domain.Common;

namespace EinkTerminal.Application.Features.Devices;

public static class DeviceErrors
{
    public static readonly Error Unauthorized =
        Error.Forbidden("device.unauthorized", "The device credentials are not valid.");

    public static readonly Error NotFound =
        Error.NotFound("device.not_found", "The device was not found.");

    public static readonly Error AlreadyClaimed =
        Error.Conflict("device.already_claimed", "The device is already claimed.");

    public static readonly Error TooManyPending =
        Error.Conflict("device.too_many_pending", "Too many devices are waiting to be claimed.");

    public static readonly Error TooManyLogEntries =
        Error.Invalid("device_log.too_many_entries", "Too many log entries in one request.");
}

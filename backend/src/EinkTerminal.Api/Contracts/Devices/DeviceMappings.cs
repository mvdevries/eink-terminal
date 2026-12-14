using EinkTerminal.Application.Features.Devices;
using EinkTerminal.Application.Ports;
using EinkTerminal.Domain.Devices;
using DeviceEntity = EinkTerminal.Domain.Devices.Device;

namespace EinkTerminal.Api.Contracts.Devices;

public static class DeviceMappings
{
    public static DeviceResponse ToResponse(this DeviceEntity device) => new(
        device.Id.Value,
        device.MacAddress,
        device.Name,
        device.Model,
        device.Pairing.FriendlyId,
        device.Pairing.Status,
        device.Status.BatteryPercent,
        device.Status.WifiRssi,
        device.Status.FirmwareVersion,
        device.Status.RefreshRateSeconds,
        device.LastSeenAt,
        device.Status.SleepUntil,
        device.ScheduleId?.Value);

    public static DeviceLogResponse ToResponse(this DeviceLog log) =>
        new(log.Id.Value, log.Timestamp, log.Level, log.Message);

    public static CurrentDisplayResponse ToCurrentResponse(this DeviceDisplay display) => new(
        display.RenderId,
        display.Filename,
        display.RenderedAt,
        display.RefreshRateSeconds,
        DeviceDisplayFactory.KindName(display.Kind),
        display.SleepUntil);
}

using System.Text.Json;
using EinkTerminal.Domain.Common;
using EinkTerminal.Domain.Devices;
using EinkTerminal.Infrastructure.Database;

namespace EinkTerminal.Application.Features.Devices;

public sealed record DeviceLogInput(
    string? Message,
    string? Level,
    long? CreatedAt,
    double? BatteryVoltage,
    int? WifiSignal,
    string? FirmwareVersion,
    int? RefreshRate,
    string? WakeReason);

public sealed class RecordDeviceLogs(
    DatabaseContext database,
    DeviceAuthenticator authenticator,
    TimeProvider timeProvider)
{
    public const int MaxEntriesPerRequest = 100;
    public const int MaxTextLength = 64;
    public static readonly TimeSpan MaxClockSkew = TimeSpan.FromDays(1);

    public async Task<Result<int>> ExecuteAsync(
        DeviceRequest request,
        IReadOnlyList<DeviceLogInput> entries,
        CancellationToken cancellationToken)
    {
        if (entries.Count > MaxEntriesPerRequest)
        {
            return DeviceErrors.TooManyLogEntries;
        }

        var authenticated = await authenticator.AuthenticateAsync(request, cancellationToken);
        if (authenticated.IsFailure)
        {
            return authenticated.Error;
        }

        var device = authenticated.Value;
        var now = timeProvider.GetUtcNow();
        var logs = entries
            .Select(entry => ToLog(device.Id, entry, now))
            .Where(result => result.IsSuccess)
            .Select(result => result.Value)
            .ToList();

        device.RecordContact(DeviceStatus.Unknown, now);
        database.DeviceLogs.AddRange(logs);
        await database.SaveChangesAsync(cancellationToken);
        return logs.Count;
    }

    public static DateTimeOffset ResolveTimestamp(long? createdAt, DateTimeOffset now)
    {
        if (createdAt is not { } seconds || seconds < DateTimeOffset.MinValue.ToUnixTimeSeconds() || seconds > DateTimeOffset.MaxValue.ToUnixTimeSeconds())
        {
            return now;
        }

        var timestamp = DateTimeOffset.FromUnixTimeSeconds(seconds);
        return timestamp > now + MaxClockSkew ? now : timestamp;
    }

    private static Result<DeviceLog> ToLog(DeviceId deviceId, DeviceLogInput entry, DateTimeOffset now) =>
        DeviceLog.Record(deviceId, ResolveTimestamp(entry.CreatedAt, now), entry.Level, entry.Message, ToPayload(entry));

    private static JsonDocument ToPayload(DeviceLogInput entry)
    {
        var fields = new Dictionary<string, object?>
        {
            ["batteryVoltage"] = FiniteOrNull(entry.BatteryVoltage),
            ["wifiSignal"] = entry.WifiSignal,
            ["firmwareVersion"] = Limit(entry.FirmwareVersion),
            ["refreshRate"] = entry.RefreshRate,
            ["wakeReason"] = Limit(entry.WakeReason),
        };

        return JsonSerializer.SerializeToDocument(fields.Where(pair => pair.Value is not null).ToDictionary());
    }

    private static double? FiniteOrNull(double? value) => value is { } number && double.IsFinite(number) ? number : null;

    private static string? Limit(string? value) =>
        value is null ? null : value.Length > MaxTextLength ? value[..MaxTextLength] : value;
}

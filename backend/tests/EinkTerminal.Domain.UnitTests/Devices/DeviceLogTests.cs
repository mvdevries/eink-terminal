using EinkTerminal.Domain.Devices;

namespace EinkTerminal.Domain.UnitTests.Devices;

public sealed class DeviceLogTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 14, 9, 0, 0, TimeSpan.Zero);

    [Test]
    public async Task Given_a_message_when_recorded_then_the_log_carries_device_time_level_and_message()
    {
        var deviceId = DeviceId.New();

        var result = DeviceLog.Record(deviceId, Now, "error", "  image download failed  ", null);

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(result.Value.DeviceId).IsEqualTo(deviceId);
        await Assert.That(result.Value.Timestamp).IsEqualTo(Now);
        await Assert.That(result.Value.Level).IsEqualTo("error");
        await Assert.That(result.Value.Message).IsEqualTo("image download failed");
    }

    [Test]
    [Arguments(null)]
    [Arguments("")]
    [Arguments("   ")]
    public async Task Given_no_message_when_recorded_then_it_fails(string? message)
    {
        var result = DeviceLog.Record(DeviceId.New(), Now, "info", message, null);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("device_log.message_required");
    }

    [Test]
    [Arguments("INFO", "info")]
    [Arguments("Warning", "warn")]
    [Arguments("warn", "warn")]
    [Arguments("ERR", "error")]
    [Arguments("fatal", "error")]
    [Arguments("debug", "debug")]
    [Arguments(null, "info")]
    [Arguments("shouting", "info")]
    public async Task Given_a_level_when_normalized_then_it_maps_to_a_known_level(string? level, string expected)
    {
        var normalized = DeviceLog.NormalizeLevel(level);

        await Assert.That(normalized).IsEqualTo(expected);
    }

    [Test]
    public async Task Given_a_very_long_message_when_recorded_then_it_is_truncated()
    {
        var message = new string('x', DeviceLog.MaxMessageLength + 500);

        var result = DeviceLog.Record(DeviceId.New(), Now, "info", message, null);

        await Assert.That(result.Value.Message.Length).IsEqualTo(DeviceLog.MaxMessageLength);
    }
}

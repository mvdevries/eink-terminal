using EinkTerminal.Domain.Devices;

namespace EinkTerminal.Domain.UnitTests.Devices;

public sealed class DeviceLogTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 14, 9, 0, 0, TimeSpan.Zero);

    [Test]
    [DisplayName("given a message when recorded then the log carries device time level and message")]
    public async Task GivenAMessageWhenRecordedThenTheLogCarriesDeviceTimeLevelAndMessage()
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
    [DisplayName("given no message when recorded then it fails")]
    [Arguments(null)]
    [Arguments("")]
    [Arguments("   ")]
    public async Task GivenNoMessageWhenRecordedThenItFails(string? message)
    {
        var result = DeviceLog.Record(DeviceId.New(), Now, "info", message, null);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("device_log.message_required");
    }

    [Test]
    [DisplayName("given a level when normalized then it maps to a known level")]
    [Arguments("INFO", "info")]
    [Arguments("Warning", "warn")]
    [Arguments("warn", "warn")]
    [Arguments("ERR", "error")]
    [Arguments("fatal", "error")]
    [Arguments("debug", "debug")]
    [Arguments(null, "info")]
    [Arguments("shouting", "info")]
    public async Task GivenALevelWhenNormalizedThenItMapsToAKnownLevel(string? level, string expected)
    {
        var normalized = DeviceLog.NormalizeLevel(level);

        await Assert.That(normalized).IsEqualTo(expected);
    }

    [Test]
    [DisplayName("given a very long message when recorded then it is truncated")]
    public async Task GivenAVeryLongMessageWhenRecordedThenItIsTruncated()
    {
        var message = new string('x', DeviceLog.MaxMessageLength + 500);

        var result = DeviceLog.Record(DeviceId.New(), Now, "info", message, null);

        await Assert.That(result.Value.Message.Length).IsEqualTo(DeviceLog.MaxMessageLength);
    }
}

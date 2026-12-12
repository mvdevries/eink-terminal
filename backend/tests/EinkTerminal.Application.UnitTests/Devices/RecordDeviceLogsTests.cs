using EinkTerminal.Application.Features.Devices;

namespace EinkTerminal.Application.UnitTests.Devices;

public sealed class RecordDeviceLogsTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 14, 9, 0, 0, TimeSpan.Zero);

    [Test]
    public async Task Given_a_device_timestamp_when_resolved_then_the_device_time_is_used()
    {
        var created = Now.AddMinutes(-5);

        var timestamp = RecordDeviceLogs.ResolveTimestamp(created.ToUnixTimeSeconds(), Now);

        await Assert.That(timestamp).IsEqualTo(created);
    }

    [Test]
    public async Task Given_no_device_timestamp_when_resolved_then_the_server_time_is_used()
    {
        var timestamp = RecordDeviceLogs.ResolveTimestamp(null, Now);

        await Assert.That(timestamp).IsEqualTo(Now);
    }

    [Test]
    public async Task Given_a_timestamp_far_in_the_future_when_resolved_then_the_server_time_is_used()
    {
        var future = Now.AddDays(30).ToUnixTimeSeconds();

        var timestamp = RecordDeviceLogs.ResolveTimestamp(future, Now);

        await Assert.That(timestamp).IsEqualTo(Now);
    }

    [Test]
    [Arguments(long.MaxValue)]
    [Arguments(long.MinValue)]
    public async Task Given_a_timestamp_outside_the_supported_range_when_resolved_then_the_server_time_is_used(long seconds)
    {
        var timestamp = RecordDeviceLogs.ResolveTimestamp(seconds, Now);

        await Assert.That(timestamp).IsEqualTo(Now);
    }
}

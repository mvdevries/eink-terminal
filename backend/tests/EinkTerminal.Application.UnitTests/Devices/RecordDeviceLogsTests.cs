using EinkTerminal.Application.Features.Devices;

namespace EinkTerminal.Application.UnitTests.Devices;

public sealed class RecordDeviceLogsTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 14, 9, 0, 0, TimeSpan.Zero);

    [Test]
    [DisplayName("given a device timestamp when resolved then the device time is used")]
    public async Task GivenADeviceTimestampWhenResolvedThenTheDeviceTimeIsUsed()
    {
        var created = Now.AddMinutes(-5);

        var timestamp = RecordDeviceLogs.ResolveTimestamp(created.ToUnixTimeSeconds(), Now);

        await Assert.That(timestamp).IsEqualTo(created);
    }

    [Test]
    [DisplayName("given no device timestamp when resolved then the server time is used")]
    public async Task GivenNoDeviceTimestampWhenResolvedThenTheServerTimeIsUsed()
    {
        var timestamp = RecordDeviceLogs.ResolveTimestamp(null, Now);

        await Assert.That(timestamp).IsEqualTo(Now);
    }

    [Test]
    [DisplayName("given a timestamp far in the future when resolved then the server time is used")]
    public async Task GivenATimestampFarInTheFutureWhenResolvedThenTheServerTimeIsUsed()
    {
        var future = Now.AddDays(30).ToUnixTimeSeconds();

        var timestamp = RecordDeviceLogs.ResolveTimestamp(future, Now);

        await Assert.That(timestamp).IsEqualTo(Now);
    }

    [Test]
    [DisplayName("given a timestamp outside the supported range when resolved then the server time is used")]
    [Arguments(long.MaxValue)]
    [Arguments(long.MinValue)]
    public async Task GivenATimestampOutsideTheSupportedRangeWhenResolvedThenTheServerTimeIsUsed(long seconds)
    {
        var timestamp = RecordDeviceLogs.ResolveTimestamp(seconds, Now);

        await Assert.That(timestamp).IsEqualTo(Now);
    }
}

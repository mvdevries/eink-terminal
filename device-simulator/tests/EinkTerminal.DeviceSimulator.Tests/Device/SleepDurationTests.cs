using EinkTerminal.DeviceSimulator.Device;

namespace EinkTerminal.DeviceSimulator.Tests.Device;

public sealed class SleepDurationTests
{
    [Test]
    public async Task given_speed_factor_one_when_computing_sleep_then_it_equals_the_refresh_rate()
    {
        var sleep = SleepDuration.From(900, 1);

        await Assert.That(sleep).IsEqualTo(TimeSpan.FromSeconds(900));
    }

    [Test]
    public async Task given_speed_factor_ten_when_computing_sleep_then_the_refresh_rate_is_divided_by_ten()
    {
        var sleep = SleepDuration.From(900, 10);

        await Assert.That(sleep).IsEqualTo(TimeSpan.FromSeconds(90));
    }

    [Test]
    public async Task given_a_very_high_speed_factor_when_computing_sleep_then_it_is_at_least_one_second()
    {
        var sleep = SleepDuration.From(60, 1000);

        await Assert.That(sleep).IsEqualTo(SleepDuration.MinimumSleep);
    }

    [Test]
    public async Task given_a_speed_factor_below_one_when_computing_sleep_then_the_device_does_not_sleep_longer()
    {
        var sleep = SleepDuration.From(900, 0.1);

        await Assert.That(sleep).IsEqualTo(TimeSpan.FromSeconds(900));
    }
}

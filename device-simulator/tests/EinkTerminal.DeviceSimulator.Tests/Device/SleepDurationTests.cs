using EinkTerminal.DeviceSimulator.Device;

namespace EinkTerminal.DeviceSimulator.Tests.Device;

public sealed class SleepDurationTests
{
    [Test]
    [DisplayName("given speed factor one when computing sleep then it equals the refresh rate")]
    public async Task GivenSpeedFactorOneWhenComputingSleepThenItEqualsTheRefreshRate()
    {
        var sleep = SleepDuration.From(900, 1);

        await Assert.That(sleep).IsEqualTo(TimeSpan.FromSeconds(900));
    }

    [Test]
    [DisplayName("given speed factor ten when computing sleep then the refresh rate is divided by ten")]
    public async Task GivenSpeedFactorTenWhenComputingSleepThenTheRefreshRateIsDividedByTen()
    {
        var sleep = SleepDuration.From(900, 10);

        await Assert.That(sleep).IsEqualTo(TimeSpan.FromSeconds(90));
    }

    [Test]
    [DisplayName("given a very high speed factor when computing sleep then it is at least one second")]
    public async Task GivenAVeryHighSpeedFactorWhenComputingSleepThenItIsAtLeastOneSecond()
    {
        var sleep = SleepDuration.From(60, 1000);

        await Assert.That(sleep).IsEqualTo(SleepDuration.MinimumSleep);
    }

    [Test]
    [DisplayName("given a speed factor below one when computing sleep then the device does not sleep longer")]
    public async Task GivenASpeedFactorBelowOneWhenComputingSleepThenTheDeviceDoesNotSleepLonger()
    {
        var sleep = SleepDuration.From(900, 0.1);

        await Assert.That(sleep).IsEqualTo(TimeSpan.FromSeconds(900));
    }
}

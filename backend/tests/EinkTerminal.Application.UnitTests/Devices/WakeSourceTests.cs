using EinkTerminal.Application.Features.Devices;

namespace EinkTerminal.Application.UnitTests.Devices;

public sealed class WakeSourceTests
{
    [Test]
    [DisplayName("given the ext1 wake reason when checked then it is a button press")]
    [Arguments("EXT1")]
    [Arguments("ext1")]
    [Arguments(" EXT1 ")]
    public async Task GivenTheExt1WakeReasonWhenCheckedThenItIsAButtonPress(string updateSource)
    {
        var pressed = WakeSource.IsButtonPress(updateSource);

        await Assert.That(pressed).IsTrue();
    }

    [Test]
    [DisplayName("given another wake reason when checked then it is not a button press")]
    [Arguments("timer")]
    [Arguments("button")]
    [Arguments("powercycle")]
    [Arguments("EXT0")]
    [Arguments("")]
    [Arguments(null)]
    public async Task GivenAnotherWakeReasonWhenCheckedThenItIsNotAButtonPress(string? updateSource)
    {
        var pressed = WakeSource.IsButtonPress(updateSource);

        await Assert.That(pressed).IsFalse();
    }

    [Test]
    [DisplayName("given no wake reason when formatted for the log then it says none")]
    public async Task GivenNoWakeReasonWhenFormattedForTheLogThenItSaysNone()
    {
        var logged = WakeSource.ForLog(null);

        await Assert.That(logged).IsEqualTo(WakeSource.Missing);
    }

    [Test]
    [DisplayName("given a raw wake reason when formatted for the log then it is kept as is")]
    public async Task GivenARawWakeReasonWhenFormattedForTheLogThenItIsKeptAsIs()
    {
        var logged = WakeSource.ForLog("EXT1");

        await Assert.That(logged).IsEqualTo("EXT1");
    }

    [Test]
    [DisplayName("given a long value with control characters when formatted for the log then it is shortened and cleaned")]
    public async Task GivenALongValueWithControlCharactersWhenFormattedForTheLogThenItIsShortenedAndCleaned()
    {
        var logged = WakeSource.ForLog("timer\r\n" + new string('x', 100));

        await Assert.That(logged.Length).IsEqualTo(32);
        await Assert.That(logged).StartsWith("timer??");
    }
}

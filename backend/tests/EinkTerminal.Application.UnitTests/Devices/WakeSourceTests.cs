using EinkTerminal.Application.Features.Devices;

namespace EinkTerminal.Application.UnitTests.Devices;

public sealed class WakeSourceTests
{
    [Test]
    [Arguments("EXT1")]
    [Arguments("ext1")]
    [Arguments(" EXT1 ")]
    public async Task given_the_ext1_wake_reason_when_checked_then_it_is_a_button_press(string updateSource)
    {
        var pressed = WakeSource.IsButtonPress(updateSource);

        await Assert.That(pressed).IsTrue();
    }

    [Test]
    [Arguments("timer")]
    [Arguments("button")]
    [Arguments("powercycle")]
    [Arguments("EXT0")]
    [Arguments("")]
    [Arguments(null)]
    public async Task given_another_wake_reason_when_checked_then_it_is_not_a_button_press(string? updateSource)
    {
        var pressed = WakeSource.IsButtonPress(updateSource);

        await Assert.That(pressed).IsFalse();
    }

    [Test]
    public async Task given_no_wake_reason_when_formatted_for_the_log_then_it_says_none()
    {
        var logged = WakeSource.ForLog(null);

        await Assert.That(logged).IsEqualTo(WakeSource.Missing);
    }

    [Test]
    public async Task given_a_raw_wake_reason_when_formatted_for_the_log_then_it_is_kept_as_is()
    {
        var logged = WakeSource.ForLog("EXT1");

        await Assert.That(logged).IsEqualTo("EXT1");
    }

    [Test]
    public async Task given_a_long_value_with_control_characters_when_formatted_for_the_log_then_it_is_shortened_and_cleaned()
    {
        var logged = WakeSource.ForLog("timer\r\n" + new string('x', 100));

        await Assert.That(logged.Length).IsEqualTo(32);
        await Assert.That(logged).StartsWith("timer??");
    }
}

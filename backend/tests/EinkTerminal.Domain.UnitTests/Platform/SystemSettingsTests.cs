using EinkTerminal.Domain.Common;
using EinkTerminal.Domain.Platform;

namespace EinkTerminal.Domain.UnitTests.Platform;

public sealed class SystemSettingsTests
{
    [Test]
    public async Task Given_the_defaults_when_creating_then_the_documented_values_are_used()
    {
        var settings = SystemSettings.CreateDefault();

        await Assert.That(settings.RefreshMinSeconds).IsEqualTo(60);
        await Assert.That(settings.RefreshMaxSeconds).IsEqualTo(3600);
        await Assert.That(settings.RetentionDays).IsEqualTo(7);
        await Assert.That(settings.IdleMessage).IsEqualTo("No slide scheduled");
        await Assert.That(settings.TimeZone).IsEqualTo("Europe/Amsterdam");
        await Assert.That(settings.Id.Value).IsNotEqualTo(Guid.Empty);
    }

    [Test]
    public async Task Given_padded_text_when_creating_then_it_is_trimmed()
    {
        var result = SystemSettings.Create(60, 3600, 7, "  Away  ", "  UTC  ");

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(result.Value.IdleMessage).IsEqualTo("Away");
        await Assert.That(result.Value.TimeZone).IsEqualTo("UTC");
    }

    [Test]
    public async Task Given_a_maximum_below_the_minimum_when_creating_then_it_fails()
    {
        var result = SystemSettings.Create(600, 300, 7, "Away", "UTC");

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Type).IsEqualTo(ErrorType.Invalid);
        await Assert.That(result.Error.Code).IsEqualTo("system_settings.refresh_range_invalid");
    }

    [Test]
    public async Task Given_a_non_positive_minimum_when_creating_then_it_fails()
    {
        var result = SystemSettings.Create(0, 3600, 7, "Away", "UTC");

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("system_settings.refresh_min_invalid");
    }

    [Test]
    public async Task Given_a_non_positive_retention_when_creating_then_it_fails()
    {
        var result = SystemSettings.Create(60, 3600, 0, "Away", "UTC");

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("system_settings.retention_invalid");
    }

    [Test]
    public async Task Given_an_empty_idle_message_when_creating_then_it_fails()
    {
        var result = SystemSettings.Create(60, 3600, 7, "   ", "UTC");

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("system_settings.idle_message_invalid");
    }

    [Test]
    public async Task Given_an_empty_time_zone_when_creating_then_it_fails()
    {
        var result = SystemSettings.Create(60, 3600, 7, "Away", "   ");

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("system_settings.time_zone_invalid");
    }
}

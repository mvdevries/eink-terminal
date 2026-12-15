using EinkTerminal.Application.Features.Platform;
using EinkTerminal.Application.Options;

namespace EinkTerminal.Application.UnitTests.Platform;

public sealed class ServerTimeZoneTests
{
    [Test]
    [DisplayName("given a configured time zone when resolving then that zone is used")]
    public async Task GivenAConfiguredTimeZoneWhenResolvingThenThatZoneIsUsed()
    {
        var zone = new ServerTimeZone(Microsoft.Extensions.Options.Options.Create(new EinkTerminalOptions { TimeZone = "Europe/Amsterdam" }));

        await Assert.That(zone.Id).IsEqualTo("Europe/Amsterdam");
    }

    [Test]
    [DisplayName("given no configured time zone when resolving then the time zone of the process is used")]
    public async Task GivenNoConfiguredTimeZoneWhenResolvingThenTheTimeZoneOfTheProcessIsUsed()
    {
        var zone = new ServerTimeZone(Microsoft.Extensions.Options.Options.Create(new EinkTerminalOptions { TimeZone = "" }));

        await Assert.That(zone.Id).IsEqualTo(TimeZoneInfo.Local.Id);
    }

    [Test]
    [DisplayName("given a moment in utc when converting then it becomes the local time of the server zone")]
    public async Task GivenAMomentInUtcWhenConvertingThenItBecomesTheLocalTimeOfTheServerZone()
    {
        var zone = new ServerTimeZone(Microsoft.Extensions.Options.Options.Create(new EinkTerminalOptions { TimeZone = "Europe/Amsterdam" }));

        var local = zone.ToLocal(new DateTimeOffset(2026, 12, 15, 12, 0, 0, TimeSpan.Zero));

        await Assert.That(local.Hour).IsEqualTo(13);
    }
}

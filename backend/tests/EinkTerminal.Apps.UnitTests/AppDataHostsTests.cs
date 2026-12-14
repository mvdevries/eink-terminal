using System.Text.Json;
using EinkTerminal.Application.Features.Apps;

namespace EinkTerminal.Apps.UnitTests;

public sealed class AppDataHostsTests
{
    [Test]
    [DisplayName("given a host setting value when reading the host then only the host remains")]
    [Arguments("192.0.2.10", "192.0.2.10")]
    [Arguments("http://192.0.2.10", "192.0.2.10")]
    [Arguments("http://hub.example.com:8080/api", "hub.example.com")]
    [Arguments("hub.example.com/path", "hub.example.com")]
    public async Task GivenAHostSettingValueWhenReadingTheHostThenOnlyTheHostRemains(string value, string expected)
    {
        var host = AppDataHosts.HostFrom(value);

        await Assert.That(host).IsEqualTo(expected);
    }

    [Test]
    [DisplayName("given an empty host setting when reading the host then there is none")]
    [Arguments("")]
    [Arguments("   ")]
    public async Task GivenAnEmptyHostSettingWhenReadingTheHostThenThereIsNone(string value)
    {
        var host = AppDataHosts.HostFrom(value);

        await Assert.That(host).IsNull();
    }

    [Test]
    [DisplayName("given manifest hosts and a host setting when combined then both are allowed")]
    public async Task GivenManifestHostsAndAHostSettingWhenCombinedThenBothAreAllowed()
    {
        using var settings = JsonDocument.Parse("{\"hub\":\"192.0.2.10\"}");

        var hosts = AppDataHosts.Combine(["api.example.com"], ["hub"], settings);

        await Assert.That(hosts).IsEquivalentTo(["api.example.com", "192.0.2.10"]);
    }

    [Test]
    [DisplayName("given an unset host setting when combined then only manifest hosts remain")]
    public async Task GivenAnUnsetHostSettingWhenCombinedThenOnlyManifestHostsRemain()
    {
        using var settings = JsonDocument.Parse("{}");

        var hosts = AppDataHosts.Combine(["api.example.com"], ["hub"], settings);

        await Assert.That(hosts).IsEquivalentTo(["api.example.com"]);
    }
}

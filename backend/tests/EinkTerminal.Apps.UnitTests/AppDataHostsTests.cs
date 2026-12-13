using System.Text.Json;
using EinkTerminal.Application.Features.Apps;

namespace EinkTerminal.Apps.UnitTests;

public sealed class AppDataHostsTests
{
    [Test]
    [Arguments("192.0.2.10", "192.0.2.10")]
    [Arguments("http://192.0.2.10", "192.0.2.10")]
    [Arguments("http://hub.example.com:8080/api", "hub.example.com")]
    [Arguments("hub.example.com/path", "hub.example.com")]
    public async Task given_a_host_setting_value_when_reading_the_host_then_only_the_host_remains(string value, string expected)
    {
        var host = AppDataHosts.HostFrom(value);

        await Assert.That(host).IsEqualTo(expected);
    }

    [Test]
    [Arguments("")]
    [Arguments("   ")]
    public async Task given_an_empty_host_setting_when_reading_the_host_then_there_is_none(string value)
    {
        var host = AppDataHosts.HostFrom(value);

        await Assert.That(host).IsNull();
    }

    [Test]
    public async Task given_manifest_hosts_and_a_host_setting_when_combined_then_both_are_allowed()
    {
        using var settings = JsonDocument.Parse("{\"hub\":\"192.0.2.10\"}");

        var hosts = AppDataHosts.Combine(["api.example.com"], ["hub"], settings);

        await Assert.That(hosts).IsEquivalentTo(["api.example.com", "192.0.2.10"]);
    }

    [Test]
    public async Task given_an_unset_host_setting_when_combined_then_only_manifest_hosts_remain()
    {
        using var settings = JsonDocument.Parse("{}");

        var hosts = AppDataHosts.Combine(["api.example.com"], ["hub"], settings);

        await Assert.That(hosts).IsEquivalentTo(["api.example.com"]);
    }
}

using EinkTerminal.Application.Features.Devices;

namespace EinkTerminal.Application.UnitTests.Devices;

public sealed class DeviceHeadersTests
{
    [Test]
    [DisplayName("given a firmware header in any casing when read then the value is found")]
    [Arguments("FW-Version")]
    [Arguments("FW_Version")]
    [Arguments("fw-version")]
    [Arguments("fw_version")]
    [Arguments("Fw_VERSION")]
    public async Task GivenAFirmwareHeaderInAnyCasingWhenReadThenTheValueIsFound(string name)
    {
        var headers = DeviceHeaders.From([Header(name, "1.6.0")]);

        await Assert.That(headers.FirmwareVersion).IsEqualTo("1.6.0");
    }

    [Test]
    [DisplayName("given an access token header in any casing when read then the token is found")]
    [Arguments("Access-Token")]
    [Arguments("Access_Token")]
    [Arguments("ACCESS-TOKEN")]
    [Arguments("access_token")]
    public async Task GivenAnAccessTokenHeaderInAnyCasingWhenReadThenTheTokenIsFound(string name)
    {
        var headers = DeviceHeaders.From([Header(name, "token-123")]);

        await Assert.That(headers.AccessToken).IsEqualTo("token-123");
    }

    [Test]
    [DisplayName("given an update source header in any casing when read then the wake reason is found")]
    [Arguments("Update-Source")]
    [Arguments("Update_Source")]
    [Arguments("update-source")]
    [Arguments("UPDATE_SOURCE")]
    public async Task GivenAnUpdateSourceHeaderInAnyCasingWhenReadThenTheWakeReasonIsFound(string name)
    {
        var headers = DeviceHeaders.From([Header(name, "EXT1")]);

        await Assert.That(headers.UpdateSource).IsEqualTo("EXT1");
    }

    [Test]
    [DisplayName("given an id header in any casing when read then the mac is found")]
    [Arguments("ID")]
    [Arguments("Id")]
    [Arguments("id")]
    public async Task GivenAnIdHeaderInAnyCasingWhenReadThenTheMacIsFound(string name)
    {
        var headers = DeviceHeaders.From([Header(name, "AA:BB:CC:00:11:22")]);

        await Assert.That(headers.MacAddress).IsEqualTo("AA:BB:CC:00:11:22");
    }

    [Test]
    [DisplayName("given signature headers in any casing when read then all three are found")]
    [Arguments("X-Timestamp", "X-Nonce", "X-Signature")]
    [Arguments("X_Timestamp", "X_Nonce", "X_Signature")]
    [Arguments("x-timestamp", "x_nonce", "X-SIGNATURE")]
    public async Task GivenSignatureHeadersInAnyCasingWhenReadThenAllThreeAreFound(string timestamp, string nonce, string signature)
    {
        var headers = DeviceHeaders.From([Header(timestamp, "1781785364"), Header(nonce, "n-1"), Header(signature, "abcd")]);

        await Assert.That(headers.Timestamp).IsEqualTo("1781785364");
        await Assert.That(headers.Nonce).IsEqualTo("n-1");
        await Assert.That(headers.Signature).IsEqualTo("abcd");
    }

    [Test]
    [DisplayName("given a percent charged header in any casing when read then the value is found")]
    [Arguments("Percent-Charged")]
    [Arguments("PERCENT_CHARGED")]
    public async Task GivenAPercentChargedHeaderInAnyCasingWhenReadThenTheValueIsFound(string name)
    {
        var headers = DeviceHeaders.From([Header(name, "87.5")]);

        await Assert.That(headers.PercentCharged).IsEqualTo("87.5");
    }

    [Test]
    [DisplayName("given a missing or blank header when read then it is null")]
    public async Task GivenAMissingOrBlankHeaderWhenReadThenItIsNull()
    {
        var headers = DeviceHeaders.From([Header("Model", "   "), Header("RSSI", null)]);

        await Assert.That(headers.Model).IsNull();
        await Assert.That(headers.Rssi).IsNull();
        await Assert.That(headers.AccessToken).IsNull();
    }

    [Test]
    [DisplayName("given both header spellings when read then the first one wins")]
    public async Task GivenBothHeaderSpellingsWhenReadThenTheFirstOneWins()
    {
        var headers = DeviceHeaders.From([Header("FW-Version", "1.0.0"), Header("FW_Version", "2.0.0")]);

        await Assert.That(headers.FirmwareVersion).IsEqualTo("1.0.0");
    }

    [Test]
    [DisplayName("given a header with padding when read then the value is trimmed")]
    public async Task GivenAHeaderWithPaddingWhenReadThenTheValueIsTrimmed()
    {
        var headers = DeviceHeaders.From([Header("Model", "  og ")]);

        await Assert.That(headers.Model).IsEqualTo("og");
    }

    private static KeyValuePair<string, string?> Header(string name, string? value) => new(name, value);
}

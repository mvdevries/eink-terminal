using EinkTerminal.Application.Features.Devices;

namespace EinkTerminal.Application.UnitTests.Devices;

public sealed class DeviceHeadersTests
{
    [Test]
    [Arguments("FW-Version")]
    [Arguments("FW_Version")]
    [Arguments("fw-version")]
    [Arguments("fw_version")]
    [Arguments("Fw_VERSION")]
    public async Task Given_a_firmware_header_in_any_casing_when_read_then_the_value_is_found(string name)
    {
        var headers = DeviceHeaders.From([Header(name, "1.6.0")]);

        await Assert.That(headers.FirmwareVersion).IsEqualTo("1.6.0");
    }

    [Test]
    [Arguments("Access-Token")]
    [Arguments("Access_Token")]
    [Arguments("ACCESS-TOKEN")]
    [Arguments("access_token")]
    public async Task Given_an_access_token_header_in_any_casing_when_read_then_the_token_is_found(string name)
    {
        var headers = DeviceHeaders.From([Header(name, "token-123")]);

        await Assert.That(headers.AccessToken).IsEqualTo("token-123");
    }

    [Test]
    [Arguments("Update-Source")]
    [Arguments("Update_Source")]
    [Arguments("update-source")]
    [Arguments("UPDATE_SOURCE")]
    public async Task Given_an_update_source_header_in_any_casing_when_read_then_the_wake_reason_is_found(string name)
    {
        var headers = DeviceHeaders.From([Header(name, "EXT1")]);

        await Assert.That(headers.UpdateSource).IsEqualTo("EXT1");
    }

    [Test]
    [Arguments("ID")]
    [Arguments("Id")]
    [Arguments("id")]
    public async Task Given_an_id_header_in_any_casing_when_read_then_the_mac_is_found(string name)
    {
        var headers = DeviceHeaders.From([Header(name, "AA:BB:CC:00:11:22")]);

        await Assert.That(headers.MacAddress).IsEqualTo("AA:BB:CC:00:11:22");
    }

    [Test]
    [Arguments("X-Timestamp", "X-Nonce", "X-Signature")]
    [Arguments("X_Timestamp", "X_Nonce", "X_Signature")]
    [Arguments("x-timestamp", "x_nonce", "X-SIGNATURE")]
    public async Task Given_signature_headers_in_any_casing_when_read_then_all_three_are_found(string timestamp, string nonce, string signature)
    {
        var headers = DeviceHeaders.From([Header(timestamp, "1781785364"), Header(nonce, "n-1"), Header(signature, "abcd")]);

        await Assert.That(headers.Timestamp).IsEqualTo("1781785364");
        await Assert.That(headers.Nonce).IsEqualTo("n-1");
        await Assert.That(headers.Signature).IsEqualTo("abcd");
    }

    [Test]
    [Arguments("Percent-Charged")]
    [Arguments("PERCENT_CHARGED")]
    public async Task Given_a_percent_charged_header_in_any_casing_when_read_then_the_value_is_found(string name)
    {
        var headers = DeviceHeaders.From([Header(name, "87.5")]);

        await Assert.That(headers.PercentCharged).IsEqualTo("87.5");
    }

    [Test]
    public async Task Given_a_missing_or_blank_header_when_read_then_it_is_null()
    {
        var headers = DeviceHeaders.From([Header("Model", "   "), Header("RSSI", null)]);

        await Assert.That(headers.Model).IsNull();
        await Assert.That(headers.Rssi).IsNull();
        await Assert.That(headers.AccessToken).IsNull();
    }

    [Test]
    public async Task Given_both_header_spellings_when_read_then_the_first_one_wins()
    {
        var headers = DeviceHeaders.From([Header("FW-Version", "1.0.0"), Header("FW_Version", "2.0.0")]);

        await Assert.That(headers.FirmwareVersion).IsEqualTo("1.0.0");
    }

    [Test]
    public async Task Given_a_header_with_padding_when_read_then_the_value_is_trimmed()
    {
        var headers = DeviceHeaders.From([Header("Model", "  og ")]);

        await Assert.That(headers.Model).IsEqualTo("og");
    }

    private static KeyValuePair<string, string?> Header(string name, string? value) => new(name, value);
}

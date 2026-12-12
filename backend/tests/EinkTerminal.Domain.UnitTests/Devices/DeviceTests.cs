using EinkTerminal.Domain.Common;
using EinkTerminal.Domain.Devices;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Domain.UnitTests.Devices;

public sealed class DeviceTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 14, 9, 0, 0, TimeSpan.Zero);

    private const string MacAddress = "AA:BB:CC:00:11:22";

    [Test]
    public async Task Given_an_unknown_mac_when_provisioned_then_the_device_is_pending()
    {
        var result = Device.Provision(MacAddress, "og", "protected-token", "ABC234", Now);

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(result.Value.Pairing.Status).IsEqualTo(PairingStatus.Pending);
        await Assert.That(result.Value.Pairing.FriendlyId).IsEqualTo("ABC234");
        await Assert.That(result.Value.Pairing.AccessToken).IsEqualTo("protected-token");
        await Assert.That(result.Value.Name).IsNull();
        await Assert.That(result.Value.LastSeenAt).IsEqualTo(Now);
    }

    [Test]
    [Arguments("aa-bb-cc-00-11-22")]
    [Arguments("  aa:bb:cc:00:11:22  ")]
    [Arguments("AA:BB:CC:00:11:22")]
    public async Task Given_a_mac_in_another_notation_when_provisioned_then_it_is_normalized(string mac)
    {
        var result = Device.Provision(mac, "og", "protected-token", "ABC234", Now);

        await Assert.That(result.Value.MacAddress).IsEqualTo(MacAddress);
    }

    [Test]
    [Arguments(null)]
    [Arguments("")]
    [Arguments("not-a-mac")]
    [Arguments("AA:BB:CC:00:11")]
    [Arguments("GG:BB:CC:00:11:22")]
    public async Task Given_an_invalid_mac_when_provisioned_then_it_fails(string? mac)
    {
        var result = Device.Provision(mac, "og", "protected-token", "ABC234", Now);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("device.mac_address_invalid");
    }

    [Test]
    [Arguments(null, "og")]
    [Arguments("", "og")]
    [Arguments("OG", "og")]
    [Arguments("x1 <script>", "og")]
    public async Task Given_a_model_header_when_provisioned_then_an_unusable_model_falls_back_to_the_default(string? model, string expected)
    {
        var result = Device.Provision(MacAddress, model, "protected-token", "ABC234", Now);

        await Assert.That(result.Value.Model).IsEqualTo(expected);
    }

    [Test]
    public async Task Given_a_pending_device_when_claimed_then_it_is_claimed_and_named()
    {
        var device = PendingDevice();

        var result = device.Claim("  Kitchen  ");

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(device.Pairing.Status).IsEqualTo(PairingStatus.Claimed);
        await Assert.That(device.Name).IsEqualTo("Kitchen");
    }

    [Test]
    public async Task Given_a_claimed_device_when_claimed_again_then_it_conflicts()
    {
        var device = PendingDevice();
        device.Claim("Kitchen");

        var result = device.Claim("Other");

        await Assert.That(result.Error.Type).IsEqualTo(ErrorType.Conflict);
        await Assert.That(result.Error.Code).IsEqualTo("device.already_claimed");
        await Assert.That(device.Name).IsEqualTo("Kitchen");
    }

    [Test]
    [Arguments(null)]
    [Arguments("")]
    [Arguments("   ")]
    public async Task Given_a_pending_device_when_claimed_without_a_name_then_it_stays_pending(string? name)
    {
        var device = PendingDevice();

        var result = device.Claim(name);

        await Assert.That(result.Error.Code).IsEqualTo("device.name_required");
        await Assert.That(device.Pairing.Status).IsEqualTo(PairingStatus.Pending);
    }

    [Test]
    public async Task Given_a_too_long_name_when_renamed_then_it_fails()
    {
        var device = PendingDevice();

        var result = device.Rename(new string('a', Device.MaxNameLength + 1));

        await Assert.That(result.Error.Code).IsEqualTo("device.name_too_long");
    }

    [Test]
    public async Task Given_a_claimed_device_when_renamed_then_the_name_changes_and_the_pairing_stays()
    {
        var device = PendingDevice();
        device.Claim("Kitchen");

        var result = device.Rename("Hallway");

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(device.Name).IsEqualTo("Hallway");
        await Assert.That(device.Pairing.Status).IsEqualTo(PairingStatus.Claimed);
    }

    [Test]
    public async Task Given_a_device_when_telemetry_is_recorded_then_the_status_and_last_seen_update()
    {
        var device = PendingDevice();
        var reported = new DeviceStatus(80, -60, "1.6.0", 900, null);
        var later = Now.AddMinutes(15);

        device.RecordContact(reported, later);

        await Assert.That(device.Status).IsEqualTo(reported);
        await Assert.That(device.LastSeenAt).IsEqualTo(later);
    }

    [Test]
    public async Task Given_known_telemetry_when_a_contact_reports_only_some_fields_then_the_other_fields_are_kept()
    {
        var device = PendingDevice();
        device.RecordContact(new DeviceStatus(80, -60, "1.6.0", 900, null), Now);

        device.RecordContact(new DeviceStatus(75, null, null, null, null), Now.AddMinutes(15));

        await Assert.That(device.Status).IsEqualTo(new DeviceStatus(75, -60, "1.6.0", 900, null));
    }

    [Test]
    public async Task Given_a_device_when_a_schedule_is_attached_then_the_schedule_id_is_set()
    {
        var device = PendingDevice();
        var scheduleId = new ScheduleId(Guid.CreateVersion7());

        device.AttachSchedule(scheduleId);

        await Assert.That(device.ScheduleId).IsEqualTo(scheduleId);
    }

    private static Device PendingDevice() =>
        Device.Provision(MacAddress, "og", "protected-token", "ABC234", Now).Value;
}

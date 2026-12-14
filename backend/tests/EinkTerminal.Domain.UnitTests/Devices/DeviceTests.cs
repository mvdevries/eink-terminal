using EinkTerminal.Domain.Common;
using EinkTerminal.Domain.Devices;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Domain.UnitTests.Devices;

public sealed class DeviceTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 14, 9, 0, 0, TimeSpan.Zero);

    private const string MacAddress = "AA:BB:CC:00:11:22";

    [Test]
    [DisplayName("given an unknown mac when provisioned then the device is pending")]
    public async Task GivenAnUnknownMacWhenProvisionedThenTheDeviceIsPending()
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
    [DisplayName("given a mac in another notation when provisioned then it is normalized")]
    [Arguments("aa-bb-cc-00-11-22")]
    [Arguments("  aa:bb:cc:00:11:22  ")]
    [Arguments("AA:BB:CC:00:11:22")]
    public async Task GivenAMacInAnotherNotationWhenProvisionedThenItIsNormalized(string mac)
    {
        var result = Device.Provision(mac, "og", "protected-token", "ABC234", Now);

        await Assert.That(result.Value.MacAddress).IsEqualTo(MacAddress);
    }

    [Test]
    [DisplayName("given an invalid mac when provisioned then it fails")]
    [Arguments(null)]
    [Arguments("")]
    [Arguments("not-a-mac")]
    [Arguments("AA:BB:CC:00:11")]
    [Arguments("GG:BB:CC:00:11:22")]
    public async Task GivenAnInvalidMacWhenProvisionedThenItFails(string? mac)
    {
        var result = Device.Provision(mac, "og", "protected-token", "ABC234", Now);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("device.mac_address_invalid");
    }

    [Test]
    [DisplayName("given a model header when provisioned then an unusable model falls back to the default")]
    [Arguments(null, "og")]
    [Arguments("", "og")]
    [Arguments("OG", "og")]
    [Arguments("x1 <script>", "og")]
    public async Task GivenAModelHeaderWhenProvisionedThenAnUnusableModelFallsBackToTheDefault(string? model, string expected)
    {
        var result = Device.Provision(MacAddress, model, "protected-token", "ABC234", Now);

        await Assert.That(result.Value.Model).IsEqualTo(expected);
    }

    [Test]
    [DisplayName("given a pending device when claimed then it is claimed and named")]
    public async Task GivenAPendingDeviceWhenClaimedThenItIsClaimedAndNamed()
    {
        var device = PendingDevice();

        var result = device.Claim("  Kitchen  ");

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(device.Pairing.Status).IsEqualTo(PairingStatus.Claimed);
        await Assert.That(device.Name).IsEqualTo("Kitchen");
    }

    [Test]
    [DisplayName("given a claimed device when claimed again then it conflicts")]
    public async Task GivenAClaimedDeviceWhenClaimedAgainThenItConflicts()
    {
        var device = PendingDevice();
        device.Claim("Kitchen");

        var result = device.Claim("Other");

        await Assert.That(result.Error.Type).IsEqualTo(ErrorType.Conflict);
        await Assert.That(result.Error.Code).IsEqualTo("device.already_claimed");
        await Assert.That(device.Name).IsEqualTo("Kitchen");
    }

    [Test]
    [DisplayName("given a pending device when claimed without a name then it stays pending")]
    [Arguments(null)]
    [Arguments("")]
    [Arguments("   ")]
    public async Task GivenAPendingDeviceWhenClaimedWithoutANameThenItStaysPending(string? name)
    {
        var device = PendingDevice();

        var result = device.Claim(name);

        await Assert.That(result.Error.Code).IsEqualTo("device.name_required");
        await Assert.That(device.Pairing.Status).IsEqualTo(PairingStatus.Pending);
    }

    [Test]
    [DisplayName("given a too long name when renamed then it fails")]
    public async Task GivenATooLongNameWhenRenamedThenItFails()
    {
        var device = PendingDevice();

        var result = device.Rename(new string('a', Device.MaxNameLength + 1));

        await Assert.That(result.Error.Code).IsEqualTo("device.name_too_long");
    }

    [Test]
    [DisplayName("given a claimed device when renamed then the name changes and the pairing stays")]
    public async Task GivenAClaimedDeviceWhenRenamedThenTheNameChangesAndThePairingStays()
    {
        var device = PendingDevice();
        device.Claim("Kitchen");

        var result = device.Rename("Hallway");

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(device.Name).IsEqualTo("Hallway");
        await Assert.That(device.Pairing.Status).IsEqualTo(PairingStatus.Claimed);
    }

    [Test]
    [DisplayName("given a device when telemetry is recorded then the status and last seen update")]
    public async Task GivenADeviceWhenTelemetryIsRecordedThenTheStatusAndLastSeenUpdate()
    {
        var device = PendingDevice();
        var reported = new DeviceStatus(80, -60, "1.6.0", 900, null);
        var later = Now.AddMinutes(15);

        device.RecordContact(reported, later);

        await Assert.That(device.Status).IsEqualTo(reported);
        await Assert.That(device.LastSeenAt).IsEqualTo(later);
    }

    [Test]
    [DisplayName("given known telemetry when a contact reports only some fields then the other fields are kept")]
    public async Task GivenKnownTelemetryWhenAContactReportsOnlySomeFieldsThenTheOtherFieldsAreKept()
    {
        var device = PendingDevice();
        device.RecordContact(new DeviceStatus(80, -60, "1.6.0", 900, null), Now);

        device.RecordContact(new DeviceStatus(75, null, null, null, null), Now.AddMinutes(15));

        await Assert.That(device.Status).IsEqualTo(new DeviceStatus(75, -60, "1.6.0", 900, null));
    }

    [Test]
    [DisplayName("given a device when a schedule is attached then the schedule id is set")]
    public async Task GivenADeviceWhenAScheduleIsAttachedThenTheScheduleIdIsSet()
    {
        var device = PendingDevice();
        var scheduleId = new ScheduleId(Guid.CreateVersion7());

        device.AttachSchedule(scheduleId);

        await Assert.That(device.ScheduleId).IsEqualTo(scheduleId);
    }

    private static Device PendingDevice() =>
        Device.Provision(MacAddress, "og", "protected-token", "ABC234", Now).Value;
}

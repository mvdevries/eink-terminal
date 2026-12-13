using System.Text.Json.Serialization;

namespace EinkTerminal.DeviceSimulator.Device;

public sealed record DeviceSettings
{
    public const string DefaultServerUrl = "http://localhost:4304";
    public const string DefaultMacAddress = "AA:BB:CC:00:11:22";
    public const string DefaultFirmwareVersion = "1.6.2";
    public const double DefaultBatteryVoltage = 4.05;
    public const int DefaultRssi = -58;
    public const double DefaultSpeedFactor = 1;
    public const int DefaultSetupRetrySeconds = 30;

    public string ServerUrl { get; init; } = DefaultServerUrl;

    public string MacAddress { get; init; } = DefaultMacAddress;

    public string FirmwareVersion { get; init; } = DefaultFirmwareVersion;

    public double BatteryVoltage { get; init; } = DefaultBatteryVoltage;

    public int Rssi { get; init; } = DefaultRssi;

    public double SpeedFactor { get; init; } = DefaultSpeedFactor;

    public bool SimulateBatteryDrain { get; init; }

    public int SetupRetrySeconds { get; init; } = DefaultSetupRetrySeconds;
}

public sealed record DeviceRegistration
{
    public static readonly DeviceRegistration Empty = new();

    public RegistrationStatus Status { get; init; } = RegistrationStatus.None;

    public string? ApiKey { get; init; }

    public string? FriendlyId { get; init; }

    public string? SetupImageUrl { get; init; }

    [JsonIgnore]
    public bool HasApiKey => !string.IsNullOrEmpty(ApiKey);
}

public sealed record DeviceScreen
{
    public const int DefaultRefreshRateSeconds = 900;

    public int RefreshRateSeconds { get; init; } = DefaultRefreshRateSeconds;

    public string? Filename { get; init; }

    public string? ImageUrl { get; init; }

    public string? ImageContentType { get; init; }

    public ImageDescription? Image { get; init; }

    public int ImageVersion { get; init; }

    public bool LastDownloadSkipped { get; init; }
}

public sealed record ImageDescription(string Format, int? Width, int? Height, int? BitDepth, string? ColorType, int SizeBytes);

public sealed record WakeRecord(DateTimeOffset At, WakeReason Reason, string UpdateSource);

public sealed record DeviceState
{
    public const int Width = 800;
    public const int Height = 480;
    public const string Model = "og";
    public const double EmptyBatteryVoltage = 3.0;
    public const double BatteryDrainPerWake = 0.002;

    public DeviceSettings Settings { get; init; } = new();

    public DeviceRegistration Registration { get; init; } = DeviceRegistration.Empty;

    public DeviceScreen Screen { get; init; } = new();

    public WakeRecord? LastWake { get; init; }

    public DateTimeOffset? NextWakeAt { get; init; }

    public string? LastError { get; init; }

    [JsonIgnore]
    public DevicePhase Phase { get; init; } = DevicePhase.Booting;

    public DeviceState Wake(WakeReason reason, DateTimeOffset at) => this with
    {
        Phase = reason == WakeReason.PowerCycle ? DevicePhase.Booting : DevicePhase.Polling,
        LastWake = new WakeRecord(at, reason, reason.ToUpdateSource()),
        NextWakeAt = null,
        LastError = null,
        Settings = Settings.SimulateBatteryDrain ? DrainBattery(Settings) : Settings,
    };

    public DeviceState EnterPhase(DevicePhase phase) => this with { Phase = phase };

    public DeviceState Sleep(DateTimeOffset until) => this with { Phase = DevicePhase.Sleeping, NextWakeAt = until };

    public DeviceState Fail(string error) => this with { LastError = error };

    public DeviceState ForgetRegistration() => this with { Registration = DeviceRegistration.Empty };

    public DeviceState WithSettings(DeviceSettings settings) =>
        RequiresNewRegistration(settings)
            ? (this with { Settings = settings }).ForgetRegistration()
            : this with { Settings = settings };

    private bool RequiresNewRegistration(DeviceSettings settings) =>
        !string.Equals(settings.MacAddress, Settings.MacAddress, StringComparison.OrdinalIgnoreCase)
        || !string.Equals(settings.ServerUrl, Settings.ServerUrl, StringComparison.OrdinalIgnoreCase);

    private static DeviceSettings DrainBattery(DeviceSettings settings) => settings with
    {
        BatteryVoltage = Math.Max(EmptyBatteryVoltage, Math.Round(settings.BatteryVoltage - BatteryDrainPerWake, 3)),
    };
}

namespace EinkTerminal.Application.Features.Devices;

public sealed class DeviceHeaders
{
    private readonly Dictionary<string, string> _values;

    private DeviceHeaders(Dictionary<string, string> values) => _values = values;

    public string? MacAddress => Get("ID");

    public string? AccessToken => Get("Access-Token");

    public string? Model => Get("Model");

    public string? FirmwareVersion => Get("FW-Version");

    public string? BatteryVoltage => Get("Battery-Voltage");

    public string? PercentCharged => Get("Percent-Charged");

    public string? Rssi => Get("RSSI");

    public string? RefreshRate => Get("Refresh-Rate");

    public string? Timestamp => Get("X-Timestamp");

    public string? Nonce => Get("X-Nonce");

    public string? Signature => Get("X-Signature");

    public string? UpdateSource => Get("Update-Source");

    public static DeviceHeaders From(IEnumerable<KeyValuePair<string, string?>> headers)
    {
        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var (name, value) in headers)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                values.TryAdd(NormalizeName(name), value.Trim());
            }
        }

        return new DeviceHeaders(values);
    }

    private static string NormalizeName(string name) => name.Trim().Replace('_', '-');

    private string? Get(string name) => _values.GetValueOrDefault(name);
}

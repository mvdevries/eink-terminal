using System.Text.Json;
using EinkTerminal.DeviceSimulator.Device;

namespace EinkTerminal.DeviceSimulator.Persistence;

public sealed class JsonStateStore(string dataDirectory)
{
    public const string FileName = "device-state.json";

    public string FilePath { get; } = Path.Combine(dataDirectory, FileName);

    public DeviceState? Load()
    {
        if (!File.Exists(FilePath))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<DeviceState>(File.ReadAllText(FilePath), SimulatorJson.Options);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    public void Save(DeviceState state)
    {
        Directory.CreateDirectory(dataDirectory);
        var temporaryPath = FilePath + ".tmp";
        File.WriteAllText(temporaryPath, JsonSerializer.Serialize(state, SimulatorJson.Options));
        File.Move(temporaryPath, FilePath, overwrite: true);
    }
}

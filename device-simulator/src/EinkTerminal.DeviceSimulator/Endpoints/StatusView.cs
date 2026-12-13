using EinkTerminal.DeviceSimulator.Device;
using EinkTerminal.DeviceSimulator.Server;

namespace EinkTerminal.DeviceSimulator.Endpoints;

public sealed record StatusView(
    DevicePhase Phase,
    RegistrationStatus Registration,
    string? FriendlyId,
    string? AccessToken,
    DeviceSettings Settings,
    int Width,
    int Height,
    string Model,
    WakeRecord? LastWake,
    DateTimeOffset? NextWakeAt,
    int RefreshRateSeconds,
    string? Filename,
    ImageDescription? Image,
    int ImageVersion,
    bool LastDownloadSkipped,
    string? LastError,
    IReadOnlyList<ExchangeRecord> Requests)
{
    public static StatusView From(DeviceState state, IReadOnlyList<ExchangeRecord> requests) => new(
        state.Phase,
        state.Registration.Status,
        state.Registration.FriendlyId,
        state.Registration.HasApiKey ? SecretMasker.MaskToken(state.Registration.ApiKey) : null,
        state.Settings,
        DeviceState.Width,
        DeviceState.Height,
        DeviceState.Model,
        state.LastWake,
        state.NextWakeAt,
        state.Screen.RefreshRateSeconds,
        state.Screen.Filename,
        state.Screen.Image,
        state.Screen.ImageVersion,
        state.Screen.LastDownloadSkipped,
        state.LastError,
        requests);
}

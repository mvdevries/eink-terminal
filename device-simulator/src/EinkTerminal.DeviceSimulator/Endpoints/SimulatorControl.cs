using EinkTerminal.DeviceSimulator.Device;
using EinkTerminal.DeviceSimulator.Persistence;
using EinkTerminal.DeviceSimulator.Server;

namespace EinkTerminal.DeviceSimulator.Endpoints;

public sealed class SimulatorControl(DeviceStateHolder state, WakeSignal wakeSignal, RequestLog requestLog)
{
    public StatusView Status() => StatusView.From(state.Current, requestLog.Latest());

    public void PressButton() => wakeSignal.Request(WakeReason.Button);

    public void Restart() => wakeSignal.Request(WakeReason.PowerCycle);

    public void Wake() => wakeSignal.Request(WakeReason.Manual);

    public void ForgetRegistration() => state.Update(device => device.ForgetRegistration());

    public Dictionary<string, string[]> UpdateSettings(SettingsUpdate update)
    {
        var errors = SettingsValidator.Validate(update);
        if (errors.Count == 0)
        {
            state.Update(device => device.WithSettings(SettingsValidator.Apply(device.Settings, update)));
        }

        return errors;
    }
}

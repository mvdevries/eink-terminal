using EinkTerminal.DeviceSimulator.Device;

namespace EinkTerminal.DeviceSimulator.Persistence;

public sealed class DeviceStateHolder
{
    private readonly Lock _gate = new();
    private readonly JsonStateStore _store;
    private DeviceState _current;

    public DeviceStateHolder(JsonStateStore store, DeviceState initial)
    {
        _store = store;
        _current = (store.Load() ?? initial) with { Phase = DevicePhase.Booting };
    }

    public DeviceState Current
    {
        get
        {
            lock (_gate)
            {
                return _current;
            }
        }
    }

    public DeviceState Update(Func<DeviceState, DeviceState> change)
    {
        lock (_gate)
        {
            _current = change(_current);
            _store.Save(_current);
            return _current;
        }
    }
}

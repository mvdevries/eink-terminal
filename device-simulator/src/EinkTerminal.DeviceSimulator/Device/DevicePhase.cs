namespace EinkTerminal.DeviceSimulator.Device;

public enum DevicePhase
{
    Booting,
    Registering,
    Polling,
    Sleeping,
}

public enum RegistrationStatus
{
    None,
    Pending,
    Linked,
}

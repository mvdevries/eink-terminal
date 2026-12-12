using Microsoft.Extensions.DependencyInjection;

namespace EinkTerminal.Application.Features.Devices;

public static class DevicesFeatures
{
    public static IServiceCollection AddDevicesFeatures(this IServiceCollection services) => services
        .AddScoped<DeviceAuthenticator>()
        .AddScoped<SetupDevice>()
        .AddScoped<GetDeviceDisplay>()
        .AddScoped<RecordDeviceLogs>()
        .AddScoped<ManageDevices>();
}

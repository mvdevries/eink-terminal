using EinkTerminal.DeviceSimulator.Device;
using EinkTerminal.DeviceSimulator.Endpoints;
using EinkTerminal.DeviceSimulator.Imaging;
using EinkTerminal.DeviceSimulator.Persistence;
using EinkTerminal.DeviceSimulator.Server;

namespace EinkTerminal.DeviceSimulator.Configuration;

public static class SimulatorServiceCollectionExtensions
{
    public static IServiceCollection AddDeviceSimulator(
        this IServiceCollection services,
        IHostEnvironment environment,
        IConfiguration configuration)
    {
        var options = configuration.GetSection(SimulatorOptions.SectionName).Get<SimulatorOptions>() ?? new SimulatorOptions();
        var dataDirectory = Path.GetFullPath(options.DataDirectory, environment.ContentRootPath);

        services.AddSingleton(TimeProvider.System);
        services.AddSingleton(new JsonStateStore(dataDirectory));
        services.AddSingleton(new ImageStore(dataDirectory));
        services.AddSingleton(provider => CreateStateHolder(provider.GetRequiredService<JsonStateStore>(), options));
        services.AddSingleton<RequestLog>();
        services.AddSingleton<WakeSignal>();
        services.AddSingleton<TrmnlServerClient>();
        services.AddSingleton<DeviceCycle>();
        services.AddSingleton<SimulatorControl>();
        services.AddHostedService<DeviceLoop>();
        services.AddHttpClient(TrmnlServerClient.HttpClientName, client => client.Timeout = SimulatorOptions.RequestTimeout);
        services.ConfigureHttpJsonOptions(json => SimulatorJson.Configure(json.SerializerOptions));

        return services;
    }

    public static DeviceStateHolder CreateStateHolder(JsonStateStore store, SimulatorOptions options)
    {
        var holder = new DeviceStateHolder(store, new DeviceState());
        holder.Update(state => state.WithSettings(ApplyConfiguredOverrides(state.Settings, options)));
        return holder;
    }

    private static DeviceSettings ApplyConfiguredOverrides(DeviceSettings settings, SimulatorOptions options) => settings with
    {
        ServerUrl = ServerUri.IsValidServerUrl(options.ServerUrl) ? options.ServerUrl!.TrimEnd('/') : settings.ServerUrl,
        MacAddress = SettingsValidator.IsValidMacAddress(options.MacAddress)
            ? SettingsValidator.NormalizeMacAddress(options.MacAddress!)
            : settings.MacAddress,
    };
}

using System.Text.Json;
using EinkTerminal.Api.IntegrationTests.Fixtures;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Devices;
using EinkTerminal.Infrastructure.Rendering;
using EinkTerminal.Testing;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace EinkTerminal.Api.IntegrationTests.QuickCycles;

public sealed class QuickCycleApi : EinkTerminalApi
{
    private static readonly AppSource Source = new(SourceType.Zip, "app.zip", DateTimeOffset.UnixEpoch);

    private int _deviceCount;

    public string AppsRoot { get; } = Path.Combine(Path.GetTempPath(), $"eink-apps-{Guid.NewGuid():N}");

    public override async Task ResetAsync()
    {
        await base.ResetAsync();
        DeleteAppsRoot();
    }

    public async Task<List<App>> AddAppsAsync(int count)
    {
        var apps = Enumerable.Range(1, count).Select(NewApp).ToList();
        await Database.PersistAsync([.. apps]);
        return apps;
    }

    public async Task<SeededDevice> AddDeviceAsync(bool claimed, bool cycleEnabled, IReadOnlyList<App> cycleApps, int timeoutSeconds = 30)
    {
        _deviceCount++;
        var apiKey = $"test-api-key-{_deviceCount:D4}";
        var macAddress = $"AA:BB:CC:00:00:{_deviceCount:X2}";
        var device = Device.Provision(macAddress, Device.DefaultModel, new PassthroughSecretProtector().Protect(apiKey), $"QCT{_deviceCount:D3}", Now).Value;
        if (claimed)
        {
            device.Claim($"Device {_deviceCount}");
        }

        var cycle = QuickCycle.Create(device.Id);
        cycle.Configure(cycleEnabled, cycleApps.Select(app => app.Views[0].Id).ToList(), timeoutSeconds);
        await Database.PersistAsync(device, cycle);
        return new SeededDevice(device.Id, macAddress, apiKey);
    }

    public void WriteAppFile(string slug, string relativePath, string content)
    {
        var path = Path.Combine(AppsRoot, slug, relativePath);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, content);
    }

    protected override void ConfigureApp(IWebHostBuilder builder)
    {
        base.ConfigureApp(builder);
        builder.UseSetting("Apps:Root", AppsRoot);
    }

    protected override void ConfigureServices(IServiceCollection services)
    {
        base.ConfigureServices(services);
        var background = services
            .Where(descriptor => descriptor.ServiceType == typeof(IHostedService)
                && (descriptor.ImplementationType == typeof(PlannerService) || descriptor.ImplementationType == typeof(RetentionService)))
            .ToList();
        foreach (var descriptor in background)
        {
            services.Remove(descriptor);
        }
    }

    protected override async ValueTask TearDownAsync()
    {
        await base.TearDownAsync();
        DeleteAppsRoot();
    }

    private void DeleteAppsRoot()
    {
        if (Directory.Exists(AppsRoot))
        {
            Directory.Delete(AppsRoot, recursive: true);
        }
    }

    private static App NewApp(int number)
    {
        var slug = $"cycle-{number}";
        var app = App.CreateOk(slug, slug, "1.0.0", $"/apps/{slug}", JsonDocument.Parse("{}"), Source);
        app.ReplaceViews([View.Create("main", slug, Template.Full, "index.html")]);
        return app;
    }
}

public sealed record SeededDevice(DeviceId Id, string MacAddress, string ApiKey);

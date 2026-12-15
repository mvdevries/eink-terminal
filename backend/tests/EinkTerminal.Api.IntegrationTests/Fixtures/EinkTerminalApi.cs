using EinkTerminal.Application.Ports;
using EinkTerminal.Testing;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace EinkTerminal.Api.IntegrationTests.Fixtures;

public class EinkTerminalApi : AppFixture<Program>
{
    public const string ServerTimeZoneId = "Europe/Amsterdam";

    public static readonly DateTimeOffset Now = new(2026, 12, 14, 9, 0, 0, TimeSpan.Zero);

    public TestDatabase Database { get; private set; } = null!;

    public FixedTimeProvider Clock { get; } = new(Now);

    public InMemoryImageStore Images { get; } = new();

    public FakeRenderClient RenderClient { get; } = new();

    public AllowAllDeviceRequestVerifier DeviceVerifier { get; } = new();

    public virtual async Task ResetAsync()
    {
        await Database.ResetAsync();
        Clock.SetUtcNow(Now);
        Images.Clear();
        RenderClient.Fails = false;
        RenderClient.Calls.Clear();
        DeviceVerifier.Proofs.Clear();
    }

    protected override async ValueTask PreSetupAsync()
    {
        var postgres = await SharedTestContainers.Postgres.Value;
        Database = await TestDatabase.CreateAsync(postgres.GetConnectionString());
    }

    protected override async ValueTask TearDownAsync() => await Database.DropAsync();

    protected override void ConfigureApp(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:Postgres", Database.ConnectionString);
        builder.UseSetting("EinkTerminal:BaseUrl", "http://eink.test");
        builder.UseSetting("EinkTerminal:TimeZone", ServerTimeZoneId);
    }

    protected override void ConfigureServices(IServiceCollection services)
    {
        services.RemoveAll<TimeProvider>();
        services.AddSingleton<TimeProvider>(Clock);
        services.RemoveAll<IImageStore>();
        services.AddSingleton<IImageStore>(Images);
        services.RemoveAll<IRenderClient>();
        services.AddSingleton<IRenderClient>(RenderClient);
        services.RemoveAll<ISecretProtector>();
        services.AddSingleton<ISecretProtector, PassthroughSecretProtector>();
        services.RemoveAll<IDeviceRequestVerifier>();
        services.AddSingleton<IDeviceRequestVerifier>(DeviceVerifier);
        services.RemoveAll<IDeviceDisplayResolver>();
        services.AddSingleton<IDeviceDisplayResolver, FakeDeviceDisplayResolver>();
    }
}

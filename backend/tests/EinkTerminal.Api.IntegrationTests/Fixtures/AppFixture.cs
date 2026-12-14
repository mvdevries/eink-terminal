using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using TUnit.Core.Interfaces;

namespace EinkTerminal.Api.IntegrationTests.Fixtures;

public abstract class AppFixture<TProgram> : IAsyncInitializer, IAsyncDisposable where TProgram : class
{
    private WebApplicationFactory<TProgram>? _factory;

    public IServiceProvider Services
        => _factory?.Services ?? throw new InvalidOperationException("Fixture not initialized.");

    public HttpClient CreateClient()
        => _factory?.CreateClient() ?? throw new InvalidOperationException("Fixture not initialized.");

    protected virtual ValueTask PreSetupAsync() => ValueTask.CompletedTask;
    protected virtual ValueTask TearDownAsync() => ValueTask.CompletedTask;
    protected virtual void ConfigureApp(IWebHostBuilder builder) { }
    protected virtual void ConfigureServices(IServiceCollection services) { }

    public async Task InitializeAsync()
    {
        await PreSetupAsync();
        _factory = new WebApplicationFactory<TProgram>().WithWebHostBuilder(builder =>
        {
            builder.ConfigureTestServices(ConfigureServices);
            ConfigureApp(builder);
        });
        _ = _factory.Services;
    }

    public async ValueTask DisposeAsync()
    {
        if (_factory is not null)
        {
            await _factory.DisposeAsync();
        }

        await TearDownAsync();
    }
}

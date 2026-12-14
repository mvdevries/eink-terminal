using EinkTerminal.Api.IntegrationTests.Fixtures;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace EinkTerminal.Api.IntegrationTests.Logging;

[ClassDataSource<EinkTerminalApi>(Shared = SharedType.PerClass)]
public sealed class OutgoingHttpLoggingTests(EinkTerminalApi api)
{
    [Test]
    [DisplayName("given the api when an outgoing http request would be logged then only warnings are written")]
    [Arguments("System.Net.Http.HttpClient.IAppDataHttpClient.LogicalHandler")]
    [Arguments("System.Net.Http.HttpClient.IAppDataHttpClient.ClientHandler")]
    [Arguments("System.Net.Http.HttpClient.IRenderClient.LogicalHandler")]
    public async Task GivenTheApiWhenAnOutgoingHttpRequestWouldBeLoggedThenOnlyWarningsAreWritten(string category)
    {
        var logger = api.Services.GetRequiredService<ILoggerFactory>().CreateLogger(category);

        var informationEnabled = logger.IsEnabled(LogLevel.Information);
        var warningEnabled = logger.IsEnabled(LogLevel.Warning);

        await Assert.That(informationEnabled).IsFalse();
        await Assert.That(warningEnabled).IsTrue();
    }
}

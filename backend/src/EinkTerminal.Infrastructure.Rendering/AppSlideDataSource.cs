using System.Text.Json;
using EinkTerminal.Application.Features.Apps;
using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Domain.Apps;
using Microsoft.Extensions.Logging;

namespace EinkTerminal.Infrastructure.Rendering;

public sealed partial class AppSlideDataSource(AppDataService dataService, ILogger<AppSlideDataSource> logger)
    : ISlideDataSource
{
    private static readonly JsonDocument Empty = JsonDocument.Parse("{}");

    public async Task<JsonDocument> GetDataAsync(AppId appId, CancellationToken cancellationToken)
    {
        var result = await dataService.GetDataAsync(appId.Value, cancellationToken);
        if (result.IsSuccess)
        {
            return result.Value;
        }

        LogAppDataFailed(logger, appId.Value, result.Error.Code, result.Error.Message);
        return Empty;
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "App data for {AppId} could not be loaded: {Code} {Detail}")]
    private static partial void LogAppDataFailed(ILogger logger, Guid appId, string code, string detail);
}

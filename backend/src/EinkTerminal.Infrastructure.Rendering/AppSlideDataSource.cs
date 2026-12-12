using System.Text.Json;
using EinkTerminal.Application.Features.Apps;
using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Domain.Apps;

namespace EinkTerminal.Infrastructure.Rendering;

public sealed class AppSlideDataSource(AppDataService dataService) : ISlideDataSource
{
    private static readonly JsonDocument Empty = JsonDocument.Parse("{}");

    public async Task<JsonDocument> GetDataAsync(AppId appId, CancellationToken cancellationToken)
    {
        var result = await dataService.GetDataAsync(appId.Value, cancellationToken);
        return result.IsSuccess ? result.Value : Empty;
    }
}

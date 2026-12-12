using System.Text.Json;
using EinkTerminal.Domain.Apps;

namespace EinkTerminal.Application.Features.Rendering;

public interface ISlideDataSource
{
    Task<JsonDocument> GetDataAsync(AppId appId, CancellationToken cancellationToken);
}

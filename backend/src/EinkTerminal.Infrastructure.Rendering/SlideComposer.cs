using System.Text.Json;
using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Infrastructure.Rendering;

public sealed class SlideComposer(
    SlideResolver resolver,
    IInternalViewUrlBuilder urlBuilder,
    ISlideDataSource dataSource) : ISlideComposer
{
    public async Task<CompositionModel?> ComposeAsync(SlideId slideId, CancellationToken cancellationToken)
    {
        var resolved = await resolver.ResolveAsync(slideId, cancellationToken);
        if (resolved is null || resolved.Placements.Count == 0)
        {
            return null;
        }

        var data = new List<JsonDocument>(resolved.Placements.Count);
        foreach (var placement in resolved.Placements)
        {
            data.Add(await dataSource.GetDataAsync(placement.AppId, cancellationToken));
        }

        return SlideCompositionFactory.ToComposition(resolved, urlBuilder, data);
    }
}

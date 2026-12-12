using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Application.Features.Rendering;

public sealed record CompositionView(ViewPosition Position, Uri EntryUrl, string SettingsJson);

public sealed record CompositionModel(Layout Layout, IReadOnlyList<CompositionView> Views);

public interface ISlideComposer
{
    Task<CompositionModel?> ComposeAsync(SlideId slideId, CancellationToken cancellationToken);
}

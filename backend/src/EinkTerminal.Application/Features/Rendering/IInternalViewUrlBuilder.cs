using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Application.Features.Rendering;

public interface IInternalViewUrlBuilder
{
    Uri ForSlide(SlideId slideId);

    Uri ForSystemView(string name);

    Uri ForAppView(string slug, string entry, SlideId slideId, ViewPosition position);
}

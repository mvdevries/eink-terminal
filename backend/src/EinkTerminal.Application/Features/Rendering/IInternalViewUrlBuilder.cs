using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Application.Features.Rendering;

public interface IInternalViewUrlBuilder
{
    Uri ForSlide(SlideId slideId);

    Uri ForSystemIdle(string message);

    Uri ForSystemPending();

    Uri ForSystemError(string reason);

    Uri ForAppView(string slug, string entry, SlideId slideId, ViewPosition position);

    Uri ForView(ViewId viewId);

    Uri ForStandaloneAppView(string slug, string entry, ViewId viewId);
}

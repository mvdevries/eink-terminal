using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Application.Features.Rendering;

public interface IInternalViewUrlBuilder
{
    Uri ForSlide(SlideId slideId);

    Uri ForSystemPending();

    Uri ForSystemError(string reason);

    Uri ForSystemSleeping(SleepingScreen screen);

    Uri ForSystemNothingScheduled(int appCount);

    Uri ForAppView(string slug, string entry, SlideId slideId, ViewPosition position);

    Uri ForView(ViewId viewId);

    Uri ForStateView(ViewId viewId, DeviceScreenState state);

    Uri ForStandaloneAppView(string slug, string entry, ViewId viewId, DeviceScreenState? state = null);
}

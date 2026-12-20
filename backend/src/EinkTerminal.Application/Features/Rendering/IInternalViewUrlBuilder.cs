using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Application.Features.Rendering;

public interface IInternalViewUrlBuilder
{
    Uri ForSlide(SlideId slideId);

    Uri ForSystemPending(string language);

    Uri ForSystemError(string reason, string language);

    Uri ForSystemSleeping(SleepingScreen screen, string language);

    Uri ForSystemNothingScheduled(int appCount, string language);

    Uri ForAppView(string slug, string entry, SlideId slideId, ViewPosition position);

    Uri ForView(ViewId viewId);

    Uri ForStateView(ViewId viewId, DeviceScreenState state);

    Uri ForStandaloneAppView(string slug, string entry, ViewId viewId, DeviceScreenState? state = null);
}

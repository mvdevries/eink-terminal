using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Common;

namespace EinkTerminal.Domain.Devices;

public sealed class QuickCycleView : Entity<QuickCycleViewId>
{
    private QuickCycleView()
    {
    }

    public ViewId ViewId { get; private set; }

    public int Order { get; private set; }

    internal static QuickCycleView Create(ViewId viewId, int order) => new()
    {
        Id = QuickCycleViewId.New(),
        ViewId = viewId,
        Order = order,
    };
}

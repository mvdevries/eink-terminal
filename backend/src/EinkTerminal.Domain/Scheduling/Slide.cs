using EinkTerminal.Domain.Common;

namespace EinkTerminal.Domain.Scheduling;

public sealed class Slide : Entity<SlideId>
{
    private readonly List<SlideView> _views = [];

    private Slide()
    {
    }

    public int Order { get; private set; }

    public Layout Layout { get; private set; }

    public IReadOnlyList<SlideView> Views => _views;
}

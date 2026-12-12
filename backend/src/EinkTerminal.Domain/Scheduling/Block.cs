using EinkTerminal.Domain.Common;

namespace EinkTerminal.Domain.Scheduling;

public sealed class Block : Entity<BlockId>
{
    private readonly List<Slide> _slides = [];

    private Block()
    {
    }

    public TimeOnly Start { get; private set; }

    public TimeOnly End { get; private set; }

    public int IntervalSeconds { get; private set; }

    public int Order { get; private set; }

    public Rotation Rotation { get; private set; }

    public IReadOnlyList<Slide> Slides => _slides;
}

using EinkTerminal.Domain.Common;

namespace EinkTerminal.Domain.Scheduling;

public sealed class DayPlan : AggregateRoot<DayPlanId>
{
    private readonly List<Block> _blocks = [];

    private DayPlan()
    {
    }

    public ScheduleId ScheduleId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public IReadOnlyList<Block> Blocks => _blocks;

    public static Result<DayPlan> Create(ScheduleId scheduleId, string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return SchedulingErrors.EmptyDayPlanName();
        }

        return new DayPlan { Id = DayPlanId.New(), ScheduleId = scheduleId, Name = name.Trim() };
    }

    public Result Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return SchedulingErrors.EmptyDayPlanName();
        }

        Name = name.Trim();
        return Result.Success();
    }

    public Result<Block> AddBlock(TimeOnly start, TimeOnly end, int intervalSeconds, Rotation rotation)
    {
        if (OverlapsExisting(start, end, null))
        {
            return SchedulingErrors.OverlappingBlocks();
        }

        var block = Block.Create(start, end, intervalSeconds, _blocks.Count, rotation);
        if (block.IsFailure)
        {
            return block.Error;
        }

        _blocks.Add(block.Value);
        return block;
    }

    public Result UpdateBlock(BlockId blockId, TimeOnly start, TimeOnly end, int intervalSeconds, Rotation rotation)
    {
        var block = FindBlock(blockId);
        if (block is null)
        {
            return SchedulingErrors.BlockNotFound();
        }

        if (OverlapsExisting(start, end, blockId))
        {
            return SchedulingErrors.OverlappingBlocks();
        }

        return block.Apply(start, end, intervalSeconds, rotation);
    }

    public Result RemoveBlock(BlockId blockId)
    {
        var block = FindBlock(blockId);
        if (block is null)
        {
            return SchedulingErrors.BlockNotFound();
        }

        _blocks.Remove(block);
        return Result.Success();
    }

    public Result<Slide> AddSlide(BlockId blockId, Layout layout, IReadOnlyList<SlideViewDefinition> views)
    {
        var block = FindBlock(blockId);
        if (block is null)
        {
            return SchedulingErrors.BlockNotFound();
        }

        return block.AddSlide(layout, views);
    }

    public Result UpdateSlide(BlockId blockId, SlideId slideId, Layout layout, IReadOnlyList<SlideViewDefinition> views)
    {
        var block = FindBlock(blockId);
        if (block is null)
        {
            return SchedulingErrors.BlockNotFound();
        }

        return block.UpdateSlide(slideId, layout, views);
    }

    public Result RemoveSlide(BlockId blockId, SlideId slideId)
    {
        var block = FindBlock(blockId);
        if (block is null)
        {
            return SchedulingErrors.BlockNotFound();
        }

        return block.RemoveSlide(slideId);
    }

    public Result ReorderSlides(BlockId blockId, IReadOnlyList<SlideId> order)
    {
        var block = FindBlock(blockId);
        if (block is null)
        {
            return SchedulingErrors.BlockNotFound();
        }

        return block.ReorderSlides(order);
    }

    private Block? FindBlock(BlockId blockId) => _blocks.SingleOrDefault(block => block.Id == blockId);

    private bool OverlapsExisting(TimeOnly start, TimeOnly end, BlockId? ignore) =>
        _blocks.Any(block => block.Id != ignore && block.Overlaps(start, end));
}

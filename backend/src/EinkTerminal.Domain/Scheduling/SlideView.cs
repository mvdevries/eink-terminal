using System.Text.Json;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Common;

namespace EinkTerminal.Domain.Scheduling;

public sealed class SlideView : Entity<SlideViewId>
{
    private SlideView()
    {
    }

    public ViewPosition Position { get; private set; }

    public ViewId ViewId { get; private set; }

    public JsonDocument? Settings { get; private set; }

    internal static SlideView Create(SlideViewDefinition definition) => new()
    {
        Id = SlideViewId.New(),
        Position = definition.Position,
        ViewId = definition.ViewId,
        Settings = definition.Settings,
    };
}

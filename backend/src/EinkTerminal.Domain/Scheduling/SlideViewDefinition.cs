using System.Text.Json;
using EinkTerminal.Domain.Apps;

namespace EinkTerminal.Domain.Scheduling;

public sealed record SlideViewDefinition(ViewPosition Position, ViewId ViewId, JsonDocument? Settings);

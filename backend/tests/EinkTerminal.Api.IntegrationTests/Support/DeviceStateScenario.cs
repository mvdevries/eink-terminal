using EinkTerminal.Domain.Apps;

namespace EinkTerminal.Api.IntegrationTests.Support;

public sealed class DeviceStateScenario
{
    public string AppSlug { get; set; } = string.Empty;

    public ViewId? ViewId { get; set; }
}

namespace EinkTerminal.Infrastructure.Rendering;

public sealed class RenderBackgroundOptions
{
    public const string SectionName = "Rendering";

    public int PlannerIntervalSeconds { get; set; } = 30;

    public int RetentionIntervalMinutes { get; set; } = 60;
}

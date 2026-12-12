namespace EinkTerminal.Application.Features.Rendering;

public enum SystemViewKind
{
    Pending,
    Idle,
    Error,
}

public sealed record SystemView(SystemViewKind Kind, string Text)
{
    public static SystemView Pending() => new(SystemViewKind.Pending, string.Empty);

    public static SystemView Idle(string message) => new(SystemViewKind.Idle, message);

    public static SystemView Error(string reason) => new(SystemViewKind.Error, reason);

    public string Slug => Kind switch
    {
        SystemViewKind.Pending => "pending",
        SystemViewKind.Idle => "idle",
        SystemViewKind.Error => "error",
        _ => "system",
    };

    public Uri Url(IInternalViewUrlBuilder urlBuilder) => Kind switch
    {
        SystemViewKind.Pending => urlBuilder.ForSystemPending(),
        SystemViewKind.Idle => urlBuilder.ForSystemIdle(Text),
        SystemViewKind.Error => urlBuilder.ForSystemError(Text),
        _ => urlBuilder.ForSystemPending(),
    };
}

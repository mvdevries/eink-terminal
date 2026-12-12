namespace EinkTerminal.Domain.Rendering;

public readonly record struct RenderId(Guid Value)
{
    public static RenderId New() => new(Guid.CreateVersion7());
}

namespace EinkTerminal.Domain.Identity;

public readonly record struct ApiTokenId(Guid Value)
{
    public static ApiTokenId New() => new(Guid.CreateVersion7());
}

using EinkTerminal.Domain.Common;

namespace EinkTerminal.Domain.Identity;

public sealed class ApiToken : AggregateRoot<ApiTokenId>
{
    private ApiToken()
    {
    }

    public string Name { get; private set; } = string.Empty;

    public string KeyId { get; private set; } = string.Empty;

    public string ProtectedSecret { get; private set; } = string.Empty;

    public DateTimeOffset? LastUsedAt { get; private set; }
}

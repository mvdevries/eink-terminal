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

    public static ApiToken Create(string name, string keyId, string protectedSecret) => new()
    {
        Id = ApiTokenId.New(),
        Name = name,
        KeyId = keyId,
        ProtectedSecret = protectedSecret,
    };

    public void MarkUsed(DateTimeOffset usedAt) => LastUsedAt = usedAt;
}

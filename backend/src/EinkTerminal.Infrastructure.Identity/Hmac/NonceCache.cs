using System.Collections.Concurrent;

namespace EinkTerminal.Infrastructure.Identity.Hmac;

public sealed class NonceCache(TimeProvider timeProvider)
{
    private readonly ConcurrentDictionary<string, DateTimeOffset> _seen = new();

    public bool TryRegister(string nonce, DateTimeOffset expiresAt)
    {
        Prune();
        return _seen.TryAdd(nonce, expiresAt);
    }

    private void Prune()
    {
        var now = timeProvider.GetUtcNow();
        foreach (var entry in _seen)
        {
            if (entry.Value <= now)
            {
                _seen.TryRemove(entry.Key, out _);
            }
        }
    }
}

using EinkTerminal.Application.Features.Rendering;

namespace EinkTerminal.Testing;

public sealed class InMemoryScreenNumbers : IScreenNumbers
{
    private readonly Dictionary<string, ScreenNumbers> _screens = [];

    public Task<ScreenNumbers> ReserveVersionAsync(string screenIdentity, CancellationToken cancellationToken)
    {
        var current = _screens.TryGetValue(screenIdentity, out var known)
            ? known with { Version = known.Version + 1 }
            : new ScreenNumbers(_screens.Count + 1, 1);
        _screens[screenIdentity] = current;
        return Task.FromResult(current);
    }
}

using EinkTerminal.Application.Ports;
using EinkTerminal.Domain.Platform;

namespace EinkTerminal.Testing;

public sealed class FixedDisplayLanguage(string language = DisplayLanguages.English) : IDisplayLanguageSource
{
    public Task<string> GetAsync(CancellationToken cancellationToken = default) => Task.FromResult(language);
}

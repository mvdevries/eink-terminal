namespace EinkTerminal.Application.Ports;

public interface IDisplayLanguageSource
{
    Task<string> GetAsync(CancellationToken cancellationToken = default);
}

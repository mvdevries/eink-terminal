namespace EinkTerminal.Application.Ports;

public interface IAppPackageStore
{
    Task<string> ExtractAsync(string slug, Stream zip, CancellationToken cancellationToken);

    Task<string?> ReadTextAsync(string slug, string relativePath, CancellationToken cancellationToken);

    bool Exists(string slug, string relativePath);

    Task DeleteAsync(string slug, CancellationToken cancellationToken);
}

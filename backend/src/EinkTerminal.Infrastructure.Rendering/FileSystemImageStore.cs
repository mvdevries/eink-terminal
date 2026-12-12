using EinkTerminal.Application.Options;
using EinkTerminal.Application.Ports;
using Microsoft.Extensions.Options;

namespace EinkTerminal.Infrastructure.Rendering;

public sealed class FileSystemImageStore : IImageStore
{
    private readonly string _root;

    public FileSystemImageStore(IOptions<EinkTerminalOptions> options)
    {
        _root = Path.Combine(options.Value.DataRoot, "renders");
    }

    public async Task<string> SaveAsync(string fileName, ReadOnlyMemory<byte> content, CancellationToken cancellationToken)
    {
        var safeName = EnsureBareName(fileName);
        Directory.CreateDirectory(_root);
        await File.WriteAllBytesAsync(Path.Combine(_root, safeName), content, cancellationToken);
        return safeName;
    }

    public Task<Stream?> OpenReadAsync(string path, CancellationToken cancellationToken)
    {
        var safeName = EnsureBareName(path);
        var fullPath = Path.Combine(_root, safeName);
        Stream? stream = File.Exists(fullPath)
            ? new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read)
            : null;
        return Task.FromResult(stream);
    }

    public Task DeleteAsync(string path, CancellationToken cancellationToken)
    {
        var safeName = EnsureBareName(path);
        var fullPath = Path.Combine(_root, safeName);
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }

        return Task.CompletedTask;
    }

    private static string EnsureBareName(string fileName)
    {
        var name = Path.GetFileName(fileName);
        if (string.IsNullOrWhiteSpace(name) || !string.Equals(name, fileName, StringComparison.Ordinal))
        {
            throw new ArgumentException("Image path must be a bare file name.", nameof(fileName));
        }

        return name;
    }
}

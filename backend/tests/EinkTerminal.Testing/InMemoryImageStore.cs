using System.Collections.Concurrent;
using EinkTerminal.Application.Ports;

namespace EinkTerminal.Testing;

public sealed class InMemoryImageStore : IImageStore
{
    private readonly ConcurrentDictionary<string, byte[]> _images = new();

    public IReadOnlyDictionary<string, byte[]> Images => _images;

    public Task<string> SaveAsync(string fileName, ReadOnlyMemory<byte> content, CancellationToken cancellationToken)
    {
        _images[fileName] = content.ToArray();
        return Task.FromResult(fileName);
    }

    public Task<Stream?> OpenReadAsync(string path, CancellationToken cancellationToken) =>
        Task.FromResult<Stream?>(_images.TryGetValue(path, out var bytes) ? new MemoryStream(bytes) : null);

    public void Clear() => _images.Clear();

    public Task DeleteAsync(string path, CancellationToken cancellationToken)
    {
        _images.TryRemove(path, out _);
        return Task.CompletedTask;
    }
}

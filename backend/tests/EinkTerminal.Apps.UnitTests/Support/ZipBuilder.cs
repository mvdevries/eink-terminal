using System.IO.Compression;
using System.Text;

namespace EinkTerminal.Apps.UnitTests.Support;

public sealed class ZipBuilder
{
    private readonly List<(string Path, byte[] Content)> _entries = [];

    public ZipBuilder WithText(string path, string content)
    {
        _entries.Add((path, Encoding.UTF8.GetBytes(content)));
        return this;
    }

    public ZipBuilder WithBytes(string path, byte[] content)
    {
        _entries.Add((path, content));
        return this;
    }

    public MemoryStream Build()
    {
        var stream = new MemoryStream();

        using (var archive = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach (var (path, content) in _entries)
            {
                var entry = archive.CreateEntry(path);
                using var entryStream = entry.Open();
                entryStream.Write(content);
            }
        }

        stream.Seek(0, SeekOrigin.Begin);
        return stream;
    }
}

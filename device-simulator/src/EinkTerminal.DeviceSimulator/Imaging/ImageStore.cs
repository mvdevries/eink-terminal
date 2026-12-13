namespace EinkTerminal.DeviceSimulator.Imaging;

public sealed class ImageStore(string dataDirectory)
{
    public const string FileName = "current-image.bin";

    private readonly string _filePath = Path.Combine(dataDirectory, FileName);

    public bool HasImage => File.Exists(_filePath);

    public async Task SaveAsync(byte[] content, CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(dataDirectory);
        var temporaryPath = _filePath + ".tmp";
        await File.WriteAllBytesAsync(temporaryPath, content, cancellationToken);
        File.Move(temporaryPath, _filePath, overwrite: true);
    }

    public async Task<byte[]?> ReadAsync(CancellationToken cancellationToken) =>
        HasImage ? await File.ReadAllBytesAsync(_filePath, cancellationToken) : null;
}

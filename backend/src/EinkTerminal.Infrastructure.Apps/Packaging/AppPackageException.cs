namespace EinkTerminal.Infrastructure.Apps.Packaging;

public sealed class AppPackageException(string reason) : Exception(reason)
{
    public string Reason { get; } = reason;
}

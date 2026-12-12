namespace EinkTerminal.Infrastructure.Apps.Scripting;

public sealed class AppDataHostException(string host) : Exception($"The host '{host}' is not an allowed data source.")
{
    public string Host { get; } = host;
}

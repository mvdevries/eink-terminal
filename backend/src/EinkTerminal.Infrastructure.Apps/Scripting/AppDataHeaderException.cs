namespace EinkTerminal.Infrastructure.Apps.Scripting;

public sealed class AppDataHeaderException(string headerName)
    : Exception($"The request header '{headerName}' is not allowed.")
{
    public string HeaderName { get; } = headerName;
}

namespace EinkTerminal.Infrastructure.Apps.Scripting;

public sealed record AppDataRequest(
    HttpMethod Method,
    Uri Url,
    IReadOnlyDictionary<string, string> Headers,
    string? Body);

namespace EinkTerminal.Infrastructure.Apps.Scripting;

public sealed record AppDataResponse(
    int Status,
    IReadOnlyDictionary<string, string> Headers,
    string Body);

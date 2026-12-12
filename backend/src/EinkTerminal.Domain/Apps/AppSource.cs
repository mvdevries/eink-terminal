namespace EinkTerminal.Domain.Apps;

public sealed record AppSource(SourceType Type, string OriginalFileName, DateTimeOffset ImportedAt);

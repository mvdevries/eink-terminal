namespace EinkTerminal.Domain.Common;

public enum ErrorType
{
    Invalid,
    NotFound,
    Forbidden,
    Conflict,
    None,
}

public sealed record Error(ErrorType Type, string Code, string Message)
{
    public static Error Invalid(string code, string message) => new(ErrorType.Invalid, code, message);
    public static Error NotFound(string code, string message) => new(ErrorType.NotFound, code, message);
    public static Error Forbidden(string code, string message) => new(ErrorType.Forbidden, code, message);
    public static Error Conflict(string code, string message) => new(ErrorType.Conflict, code, message);

    public static readonly Error None = new(ErrorType.None, string.Empty, string.Empty);
}

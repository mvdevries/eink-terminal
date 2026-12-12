namespace EinkTerminal.Application.Features.Identity;

public static class PasswordPolicy
{
    public const int MinimumLength = 12;

    public static bool IsAcceptable(string? password) =>
        password is not null && password.Length >= MinimumLength;
}

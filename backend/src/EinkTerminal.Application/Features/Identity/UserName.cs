using EinkTerminal.Domain.Common;
using EinkTerminal.Domain.Identity;

namespace EinkTerminal.Application.Features.Identity;

public static class UserName
{
    public static Result<string> Normalize(string? name)
    {
        var trimmed = name?.Trim() ?? string.Empty;
        if (trimmed.Length == 0)
        {
            return IdentityErrors.NameRequired;
        }

        return trimmed.Length > User.NameMaxLength ? IdentityErrors.NameTooLong : trimmed;
    }
}

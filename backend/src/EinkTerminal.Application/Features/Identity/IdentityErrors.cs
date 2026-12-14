using EinkTerminal.Domain.Common;

namespace EinkTerminal.Application.Features.Identity;

public static class IdentityErrors
{
    public static readonly Error SetupAlreadyCompleted =
        Error.Conflict("auth.setup.already_completed", "Setup has already been completed.");

    public static readonly Error UsernameRequired =
        Error.Invalid("auth.username.required", "A username is required.");

    public static readonly Error NameRequired =
        Error.Invalid("auth.name.required", "A name is required.");

    public static readonly Error NameTooLong =
        Error.Invalid("auth.name.too_long", "The name is too long.");

    public static readonly Error PasswordTooShort =
        Error.Invalid("auth.password.too_short", "The password does not meet the minimum length.");

    public static readonly Error InvalidCredentials =
        Error.Invalid("auth.invalid_credentials", "Invalid username or password.");

    public static readonly Error ApiTokenNameRequired =
        Error.Invalid("auth.api_token.name_required", "An API token name is required.");

    public static readonly Error ApiTokenNotFound =
        Error.NotFound("auth.api_token.not_found", "The API token was not found.");
}

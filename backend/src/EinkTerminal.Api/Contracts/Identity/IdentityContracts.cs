namespace EinkTerminal.Api.Contracts.Identity;

public sealed record AuthStatusResponse(bool SetupRequired, bool Authenticated, string? Username, string? Name);

public sealed record SetupRequest(string Username, string Password, string? Name);

public sealed record UpdateProfileRequest(string Name);

public sealed record LoginRequest(string Username, string Password);

public sealed record ChangePasswordRequest(string CurrentPassword, string NewPassword);

public sealed record ApiTokenResponse(Guid Id, string Name, string KeyId, DateTimeOffset CreatedAt, DateTimeOffset? LastUsedAt);

public sealed record CreateApiTokenRequest(string Name);

public sealed record CreatedApiTokenResponse(Guid Id, string Name, string KeyId, string Secret);

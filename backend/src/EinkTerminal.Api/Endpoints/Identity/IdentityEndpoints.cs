using EinkTerminal.Api.Contracts.Identity;

namespace EinkTerminal.Api.Endpoints.Identity;

public sealed class IdentityEndpoints : IEndpoint
{
    public void Configure(IEndpointRouteBuilder app)
    {
        var anonymous = app.MapManagementAnonymous("Auth");
        anonymous.MapGet("auth/status", () => EndpointResults.NotImplementedYet())
            .WithName("GetAuthStatus").Produces<AuthStatusResponse>();
        anonymous.MapPost("auth/setup", (SetupRequest request) => EndpointResults.NotImplementedYet())
            .WithName("Setup").Produces(StatusCodes.Status204NoContent);
        anonymous.MapPost("auth/login", (LoginRequest request) => EndpointResults.NotImplementedYet())
            .WithName("Login").Produces(StatusCodes.Status204NoContent);

        var auth = app.MapManagement("Auth");
        auth.MapPost("auth/logout", () => EndpointResults.NotImplementedYet())
            .WithName("Logout").Produces(StatusCodes.Status204NoContent);
        auth.MapPost("auth/password", (ChangePasswordRequest request) => EndpointResults.NotImplementedYet())
            .WithName("ChangePassword").Produces(StatusCodes.Status204NoContent);

        var tokens = app.MapManagement("ApiTokens");
        tokens.MapGet("api-tokens", () => EndpointResults.NotImplementedYet())
            .WithName("GetApiTokens").Produces<IReadOnlyList<ApiTokenResponse>>();
        tokens.MapPost("api-tokens", (CreateApiTokenRequest request) => EndpointResults.NotImplementedYet())
            .WithName("CreateApiToken").Produces<CreatedApiTokenResponse>();
        tokens.MapDelete("api-tokens/{id:guid}", (Guid id) => EndpointResults.NotImplementedYet())
            .WithName("RevokeApiToken").Produces(StatusCodes.Status204NoContent);
    }
}

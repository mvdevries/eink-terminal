using System.Security.Claims;
using EinkTerminal.Api.Contracts.Identity;
using EinkTerminal.Api.Extensions;
using EinkTerminal.Application.Features.Identity;
using EinkTerminal.Domain.Identity;
using EinkTerminal.Infrastructure.Identity.Authentication;
using EinkTerminal.Infrastructure.Identity.Constants;
using Microsoft.AspNetCore.Authentication;

namespace EinkTerminal.Api.Endpoints.Identity;

public sealed class IdentityEndpoints : IEndpoint
{
    public void Configure(IEndpointRouteBuilder app)
    {
        var anonymous = app.MapManagementAnonymous("Auth");
        anonymous.MapGet("auth/status", GetStatusAsync)
            .WithName("GetAuthStatus").Produces<AuthStatusResponse>();
        anonymous.MapPost("auth/setup", SetupAsync)
            .WithName("Setup").Produces(StatusCodes.Status204NoContent);
        anonymous.MapPost("auth/login", LoginAsync)
            .WithName("Login").Produces(StatusCodes.Status204NoContent);

        var auth = app.MapManagement("Auth");
        auth.MapPost("auth/logout", LogoutAsync)
            .WithName("Logout").Produces(StatusCodes.Status204NoContent);
        auth.MapPost("auth/password", ChangePasswordAsync)
            .WithName("ChangePassword").Produces(StatusCodes.Status204NoContent);
        auth.MapPut("auth/profile", UpdateProfileAsync)
            .WithName("UpdateProfile").Produces<AuthStatusResponse>();

        var tokens = app.MapManagement("ApiTokens");
        tokens.MapGet("api-tokens", ListTokensAsync)
            .WithName("GetApiTokens").Produces<IReadOnlyList<ApiTokenResponse>>();
        tokens.MapPost("api-tokens", CreateTokenAsync)
            .WithName("CreateApiToken").Produces<CreatedApiTokenResponse>();
        tokens.MapDelete("api-tokens/{id:guid}", RevokeTokenAsync)
            .WithName("RevokeApiToken").Produces(StatusCodes.Status204NoContent);
    }

    private static async Task<IResult> GetStatusAsync(AuthStatusHandler handler, HttpContext http, CancellationToken cancellationToken)
    {
        var setupRequired = await handler.SetupRequiredAsync(cancellationToken);
        var authenticated = http.User.Identity?.IsAuthenticated == true;
        var username = authenticated ? http.User.Identity?.Name : null;
        var name = authenticated && TryGetUserId(http.User, out var userId)
            ? await handler.NameOfAsync(userId, cancellationToken)
            : null;
        return Results.Ok(new AuthStatusResponse(setupRequired, authenticated, username, name ?? username));
    }

    private static async Task<IResult> SetupAsync(SetupRequest request, CreateOwnerHandler handler, HttpContext http, CancellationToken cancellationToken)
    {
        var result = await handler.ExecuteAsync(request.Username, request.Name, request.Password, cancellationToken);
        if (result.IsFailure)
        {
            return result.Error.ToProblem();
        }

        await http.SignInAsync(AuthSchemes.Cookie, ClaimsPrincipalFactory.ForUser(result.Value.Id, result.Value.Username));
        return Results.NoContent();
    }

    private static async Task<IResult> LoginAsync(LoginRequest request, AuthenticateHandler handler, HttpContext http, CancellationToken cancellationToken)
    {
        var result = await handler.ExecuteAsync(request.Username, request.Password, cancellationToken);
        if (result.IsFailure)
        {
            return Results.Problem(title: result.Error.Code, detail: result.Error.Message, statusCode: StatusCodes.Status401Unauthorized);
        }

        await http.SignInAsync(AuthSchemes.Cookie, ClaimsPrincipalFactory.ForUser(result.Value.Id, result.Value.Username));
        return Results.NoContent();
    }

    private static async Task<IResult> LogoutAsync(HttpContext http, CancellationToken cancellationToken)
    {
        await http.SignOutAsync(AuthSchemes.Cookie);
        return Results.NoContent();
    }

    private static async Task<IResult> ChangePasswordAsync(ChangePasswordRequest request, ChangePasswordHandler handler, HttpContext http, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(http.User, out var userId))
        {
            return Results.Unauthorized();
        }

        var result = await handler.ExecuteAsync(userId, request.CurrentPassword, request.NewPassword, cancellationToken);
        return result.IsFailure ? result.Error.ToProblem() : Results.NoContent();
    }

    private static async Task<IResult> UpdateProfileAsync(UpdateProfileRequest request, RenameUserHandler handler, HttpContext http, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(http.User, out var userId))
        {
            return Results.Unauthorized();
        }

        var result = await handler.ExecuteAsync(userId, request.Name, cancellationToken);
        return result.IsFailure
            ? result.Error.ToProblem()
            : Results.Ok(new AuthStatusResponse(false, true, result.Value.Username, result.Value.Name));
    }

    private static async Task<IResult> ListTokensAsync(ListApiTokensHandler handler, CancellationToken cancellationToken)
    {
        var tokens = await handler.ExecuteAsync(cancellationToken);
        var response = tokens
            .Select(token => new ApiTokenResponse(token.Id.Value, token.Name, token.KeyId, token.CreatedAt, token.LastUsedAt))
            .ToList();
        return Results.Ok(response);
    }

    private static async Task<IResult> CreateTokenAsync(CreateApiTokenRequest request, CreateApiTokenHandler handler, CancellationToken cancellationToken)
    {
        var result = await handler.ExecuteAsync(request.Name, cancellationToken);
        if (result.IsFailure)
        {
            return result.Error.ToProblem();
        }

        var created = result.Value;
        return Results.Ok(new CreatedApiTokenResponse(created.Token.Id.Value, created.Token.Name, created.Token.KeyId, created.Secret));
    }

    private static async Task<IResult> RevokeTokenAsync(Guid id, RevokeApiTokenHandler handler, CancellationToken cancellationToken)
    {
        var result = await handler.ExecuteAsync(new ApiTokenId(id), cancellationToken);
        return result.IsFailure ? result.Error.ToProblem() : Results.NoContent();
    }

    private static bool TryGetUserId(ClaimsPrincipal principal, out UserId userId)
    {
        var value = principal.FindFirstValue(ClaimTypes.NameIdentifier);
        if (Guid.TryParse(value, out var guid))
        {
            userId = new UserId(guid);
            return true;
        }

        userId = default;
        return false;
    }
}

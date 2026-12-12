using Microsoft.Extensions.DependencyInjection;

namespace EinkTerminal.Application.Features.Identity;

public static class IdentityFeatures
{
    public static IServiceCollection AddIdentityFeatures(this IServiceCollection services) =>
        services
            .AddScoped<AuthStatusHandler>()
            .AddScoped<CreateOwnerHandler>()
            .AddScoped<AuthenticateHandler>()
            .AddScoped<ChangePasswordHandler>()
            .AddScoped<ListApiTokensHandler>()
            .AddScoped<CreateApiTokenHandler>()
            .AddScoped<RevokeApiTokenHandler>();
}

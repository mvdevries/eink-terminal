using EinkTerminal.Application.Ports;
using EinkTerminal.Infrastructure.Database;
using EinkTerminal.Infrastructure.Identity.Constants;
using EinkTerminal.Infrastructure.Identity.Hmac;
using EinkTerminal.Infrastructure.Identity.Options;
using EinkTerminal.Infrastructure.Identity.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EinkTerminal.Infrastructure.Identity.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddEinkTerminalInfrastructureIdentity(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<HmacOptions>(configuration.GetSection(HmacOptions.SectionName));

        services.AddDataProtection()
            .SetApplicationName("EinkTerminal")
            .PersistKeysToDbContext<DatabaseContext>();

        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddSingleton<ISecretProtector, DataProtectionSecretProtector>();
        services.AddSingleton<IDeviceRequestVerifier, AccessTokenDeviceRequestVerifier>();
        services.AddSingleton<NonceCache>();
        services.AddSingleton<IHmacVerifier, HmacVerifier>();

        services.AddAuthentication(AuthSchemes.Cookie)
            .AddCookie(AuthSchemes.Cookie, options =>
            {
                options.Cookie.Name = "eink.session";
                options.Cookie.HttpOnly = true;
                options.Cookie.SameSite = SameSiteMode.Strict;
                options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
                options.SlidingExpiration = true;
                options.Events.OnRedirectToLogin = context =>
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    return Task.CompletedTask;
                };
                options.Events.OnRedirectToAccessDenied = context =>
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    return Task.CompletedTask;
                };
            })
            .AddScheme<AuthenticationSchemeOptions, HmacAuthenticationHandler>(AuthSchemes.Hmac, _ => { });

        services.AddAuthorizationBuilder()
            .AddPolicy(AuthPolicies.Management, policy => policy
                .AddAuthenticationSchemes(AuthSchemes.Cookie, AuthSchemes.Hmac)
                .RequireAuthenticatedUser());

        return services;
    }
}

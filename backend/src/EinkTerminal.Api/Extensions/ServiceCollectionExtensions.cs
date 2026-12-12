using System.Text.Json;
using System.Text.Json.Serialization;
using EinkTerminal.Api.Endpoints;
using EinkTerminal.Infrastructure.Database;
using Microsoft.AspNetCore.HttpOverrides;

namespace EinkTerminal.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public const string ManagementDocument = "mgmt";
    public const string DeviceDocument = "device";

    public static IServiceCollection AddEinkTerminalApi(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpContextAccessor();
        services.AddEndpoints();
        services.ConfigureHttpJsonOptions(options =>
        {
            options.SerializerOptions.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
            options.SerializerOptions.NumberHandling = JsonNumberHandling.Strict;
        });

        services.AddOpenApi(ManagementDocument, options => options.ShouldInclude = description =>
            description.RelativePath?.StartsWith(RouteGroups.ManagementPrefix.TrimStart('/'), StringComparison.Ordinal) == true);
        services.AddOpenApi(DeviceDocument, options => options.ShouldInclude = description =>
            description.RelativePath?.StartsWith(RouteGroups.DevicePrefix.TrimStart('/'), StringComparison.Ordinal) == true);

        services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto | ForwardedHeaders.XForwardedHost;
            options.KnownIPNetworks.Clear();
            options.KnownProxies.Clear();
        });

        services.AddHealthChecks().AddDbContextCheck<DatabaseContext>("database", tags: ["ready"]);
        services.AddTelemetry(configuration);
        services.AddProblemDetails();

        return services;
    }

    private static void AddEndpoints(this IServiceCollection services)
    {
        var endpointType = typeof(IEndpoint);
        var endpointTypes = typeof(ServiceCollectionExtensions).Assembly
            .GetTypes()
            .Where(type => type is { IsClass: true, IsAbstract: false } && endpointType.IsAssignableFrom(type));

        foreach (var type in endpointTypes)
        {
            services.AddTransient(endpointType, type);
        }
    }
}

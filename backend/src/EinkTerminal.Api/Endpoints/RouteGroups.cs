using EinkTerminal.Infrastructure.Identity.Constants;

namespace EinkTerminal.Api.Endpoints;

public static class RouteGroups
{
    public const string ManagementPrefix = "/mgmt";
    public const string DevicePrefix = "/api";
    public const string InternalPrefix = "/internal";

    public static RouteGroupBuilder MapManagement(this IEndpointRouteBuilder app, string tag) =>
        app.MapGroup(ManagementPrefix)
            .WithTags(tag)
            .RequireAuthorization(AuthPolicies.Management);

    public static RouteGroupBuilder MapManagementAnonymous(this IEndpointRouteBuilder app, string tag) =>
        app.MapGroup(ManagementPrefix)
            .WithTags(tag)
            .AllowAnonymous();

    public static RouteGroupBuilder MapDevice(this IEndpointRouteBuilder app) =>
        app.MapGroup(DevicePrefix)
            .WithTags("Device")
            .AllowAnonymous();

    public static RouteGroupBuilder MapInternal(this IEndpointRouteBuilder app) =>
        app.MapGroup(InternalPrefix)
            .ExcludeFromDescription()
            .AllowAnonymous();
}

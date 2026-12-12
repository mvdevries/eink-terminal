using EinkTerminal.Api.Contracts.Apps;

namespace EinkTerminal.Api.Endpoints.Apps;

public sealed class AppsEndpoints : IEndpoint
{
    public void Configure(IEndpointRouteBuilder app)
    {
        var group = app.MapManagement("Apps");
        group.MapGet("apps", () => EndpointResults.NotImplementedYet())
            .WithName("GetApps").Produces<IReadOnlyList<AppSummaryResponse>>();
        group.MapGet("apps/{id:guid}", (Guid id) => EndpointResults.NotImplementedYet())
            .WithName("GetApp").Produces<AppResponse>();
        group.MapPost("apps", (IFormFile file) => EndpointResults.NotImplementedYet())
            .WithName("UploadApp").Produces<AppResponse>().DisableAntiforgery();
        group.MapDelete("apps/{id:guid}", (Guid id) => EndpointResults.NotImplementedYet())
            .WithName("DeleteApp").Produces(StatusCodes.Status204NoContent);
        group.MapPut("apps/{id:guid}/settings", (Guid id, UpdateAppSettingsRequest request) => EndpointResults.NotImplementedYet())
            .WithName("UpdateAppSettings").Produces<AppResponse>();
        group.MapPut("apps/{id:guid}/secrets", (Guid id, UpdateAppSecretsRequest request) => EndpointResults.NotImplementedYet())
            .WithName("UpdateAppSecrets").Produces(StatusCodes.Status204NoContent);
    }
}

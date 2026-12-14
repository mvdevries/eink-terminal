using EinkTerminal.Api.Contracts.Apps;
using EinkTerminal.Application.Features.Apps;

namespace EinkTerminal.Api.Endpoints.Apps;

public sealed class AppsEndpoints : IEndpoint
{
    public void Configure(IEndpointRouteBuilder app)
    {
        var group = app.MapManagement("Apps");

        group.MapGet("apps", GetApps)
            .WithName("GetApps").Produces<IReadOnlyList<AppSummaryResponse>>();

        group.MapGet("apps/{id:guid}", GetApp)
            .WithName("GetApp").Produces<AppResponse>().Produces(StatusCodes.Status404NotFound);

        group.MapGet("apps/{id:guid}/views/{viewId:guid}/preview", GetViewPreview)
            .WithName("GetAppViewPreview").Produces(StatusCodes.Status200OK, contentType: "image/png")
            .Produces(StatusCodes.Status404NotFound);

        group.MapPost("apps", UploadApp)
            .WithName("UploadApp").Produces<AppResponse>().DisableAntiforgery();

        group.MapDelete("apps/{id:guid}", DeleteApp)
            .WithName("DeleteApp").Produces(StatusCodes.Status204NoContent);

        group.MapPut("apps/{id:guid}/settings", UpdateAppSettings)
            .WithName("UpdateAppSettings").Produces<AppResponse>();

        group.MapGet("apps/{id:guid}/secrets", GetAppSecrets)
            .WithName("GetAppSecrets").Produces<AppSecretsResponse>();
        group.MapPut("apps/{id:guid}/secrets", UpdateAppSecrets)
            .WithName("UpdateAppSecrets").Produces(StatusCodes.Status204NoContent);
    }

    private static async Task<IResult> GetApps(GetAppsHandler handler, CancellationToken cancellationToken)
    {
        var summaries = await handler.HandleAsync(cancellationToken);
        return Results.Ok(summaries.Select(AppContractMapper.ToResponse));
    }

    private static async Task<IResult> GetApp(Guid id, GetAppHandler handler, CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(id, cancellationToken);

        return result.IsSuccess
            ? Results.Ok(AppContractMapper.ToResponse(result.Value))
            : AppEndpointResults.Problem(result.Error);
    }

    private static async Task<IResult> GetViewPreview(
        Guid id,
        Guid viewId,
        GetAppHandler handler,
        IAppFileProvider fileProvider,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(id, cancellationToken);
        if (result.IsFailure)
        {
            return AppEndpointResults.Problem(result.Error);
        }

        var preview = result.Value.Views.FirstOrDefault(view => view.Id == viewId)?.Preview;
        var file = preview is null ? null : fileProvider.Resolve(result.Value.Slug, preview);

        return file is null ? Results.NotFound() : Results.File(file.AbsolutePath, file.ContentType);
    }

    private static async Task<IResult> UploadApp(IFormFile file, ImportAppHandler handler, CancellationToken cancellationToken)
    {
        await using var stream = file.OpenReadStream();
        var result = await handler.HandleAsync(stream, file.FileName, cancellationToken);

        return result.IsSuccess
            ? Results.Ok(AppContractMapper.ToResponse(result.Value))
            : AppEndpointResults.Problem(result.Error);
    }

    private static async Task<IResult> DeleteApp(Guid id, DeleteAppHandler handler, CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(id, cancellationToken);

        return result.IsSuccess
            ? Results.NoContent()
            : AppEndpointResults.Problem(result.Error);
    }

    private static async Task<IResult> UpdateAppSettings(
        Guid id,
        UpdateAppSettingsRequest request,
        UpdateAppSettingsHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(id, request.Settings, cancellationToken);

        return result.IsSuccess
            ? Results.Ok(AppContractMapper.ToResponse(result.Value))
            : AppEndpointResults.Problem(result.Error);
    }

    private static async Task<IResult> GetAppSecrets(
        Guid id,
        RevealAppSecretsHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(id, cancellationToken);

        return result.IsSuccess
            ? Results.Ok(new AppSecretsResponse(result.Value))
            : AppEndpointResults.Problem(result.Error);
    }

    private static async Task<IResult> UpdateAppSecrets(
        Guid id,
        UpdateAppSecretsRequest request,
        UpdateAppSecretsHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(id, request.Secrets, cancellationToken);

        return result.IsSuccess
            ? Results.NoContent()
            : AppEndpointResults.Problem(result.Error);
    }
}

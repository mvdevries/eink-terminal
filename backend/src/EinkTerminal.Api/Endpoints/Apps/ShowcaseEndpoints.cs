using EinkTerminal.Api.Contracts.Apps;
using EinkTerminal.Application.Features.Apps;

namespace EinkTerminal.Api.Endpoints.Apps;

public sealed class ShowcaseEndpoints : IEndpoint
{
    public void Configure(IEndpointRouteBuilder app)
    {
        var anonymous = app.MapManagementAnonymous("Showcase");

        anonymous.MapGet("showcase", GetShowcase)
            .WithName("GetShowcase").Produces<IReadOnlyList<ShowcaseItemResponse>>();

        anonymous.MapGet("showcase/{appId:guid}/{viewId:guid}", GetShowcaseImage)
            .WithName("GetShowcaseImage").Produces(StatusCodes.Status200OK, contentType: "image/png")
            .Produces(StatusCodes.Status404NotFound);
    }

    private static async Task<IResult> GetShowcase(GetShowcaseHandler handler, CancellationToken cancellationToken)
    {
        var items = await handler.HandleAsync(cancellationToken);
        return Results.Ok(items.Select(item => new ShowcaseItemResponse(item.AppId, item.ViewId)));
    }

    private static async Task<IResult> GetShowcaseImage(
        Guid appId,
        Guid viewId,
        GetShowcaseHandler handler,
        IAppFileProvider fileProvider,
        CancellationToken cancellationToken)
    {
        var items = await handler.HandleAsync(cancellationToken);
        var item = items.FirstOrDefault(candidate => candidate.AppId == appId && candidate.ViewId == viewId);
        var file = item is null ? null : fileProvider.Resolve(item.Slug, item.Preview);

        return file is null ? Results.NotFound() : Results.File(file.AbsolutePath, file.ContentType);
    }
}

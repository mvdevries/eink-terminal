using EinkTerminal.Application.Features.Apps;

namespace EinkTerminal.Api.Endpoints.Internal;

public sealed class InternalAppViewEndpoints : IEndpoint
{
    public void Configure(IEndpointRouteBuilder app)
    {
        var group = app.MapInternal();
        group.MapGet("apps/{slug}/{**path}", ServeAppFile);
    }

    private static IResult ServeAppFile(string slug, string path, IAppFileProvider fileProvider)
    {
        var file = fileProvider.Resolve(slug, path);

        return file is null
            ? Results.NotFound()
            : Results.File(file.AbsolutePath, file.ContentType);
    }
}

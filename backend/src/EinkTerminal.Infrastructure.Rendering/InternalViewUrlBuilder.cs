using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Application.Options;
using EinkTerminal.Domain.Scheduling;
using Microsoft.Extensions.Options;

namespace EinkTerminal.Infrastructure.Rendering;

public sealed class InternalViewUrlBuilder(IOptions<EinkTerminalOptions> options) : IInternalViewUrlBuilder
{
    private readonly Uri _baseUri = new(options.Value.BaseUrl, UriKind.Absolute);

    public Uri ForSlide(SlideId slideId) =>
        new(_baseUri, $"/internal/render/slides/{slideId.Value}");

    public Uri ForSystemView(string name) =>
        new(_baseUri, $"/internal/render/system/{Uri.EscapeDataString(name)}");
}

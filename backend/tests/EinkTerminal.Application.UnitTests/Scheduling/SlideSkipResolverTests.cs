using System.Text.Json;
using EinkTerminal.Application.Features.Scheduling;

namespace EinkTerminal.Application.UnitTests.Scheduling;

public sealed class SlideSkipResolverTests
{
    [Test]
    [Arguments("{\"skip\":true,\"rows\":[]}", true)]
    [Arguments("{\"skip\":false}", false)]
    [Arguments("{\"skip\":\"true\"}", false)]
    [Arguments("{}", false)]
    [Arguments("[]", false)]
    public async Task given_app_data_when_checking_for_skip_then_only_a_true_skip_counts(string json, bool expected)
    {
        using var data = JsonDocument.Parse(json);

        var skip = SlideSkipResolver.AsksToSkip(data);

        await Assert.That(skip).IsEqualTo(expected);
    }

    [Test]
    public async Task given_no_data_when_checking_for_skip_then_the_slide_is_shown()
    {
        var skip = SlideSkipResolver.AsksToSkip(null);

        await Assert.That(skip).IsFalse();
    }
}

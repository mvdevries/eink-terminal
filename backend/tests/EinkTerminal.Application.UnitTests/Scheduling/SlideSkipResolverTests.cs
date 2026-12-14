using System.Text.Json;
using EinkTerminal.Application.Features.Scheduling;

namespace EinkTerminal.Application.UnitTests.Scheduling;

public sealed class SlideSkipResolverTests
{
    [Test]
    [DisplayName("given app data when checking for skip then only a true skip counts")]
    [Arguments("{\"skip\":true,\"rows\":[]}", true)]
    [Arguments("{\"skip\":false}", false)]
    [Arguments("{\"skip\":\"true\"}", false)]
    [Arguments("{}", false)]
    [Arguments("[]", false)]
    public async Task GivenAppDataWhenCheckingForSkipThenOnlyATrueSkipCounts(string json, bool expected)
    {
        using var data = JsonDocument.Parse(json);

        var skip = SlideSkipResolver.AsksToSkip(data);

        await Assert.That(skip).IsEqualTo(expected);
    }

    [Test]
    [DisplayName("given no data when checking for skip then the slide is shown")]
    public async Task GivenNoDataWhenCheckingForSkipThenTheSlideIsShown()
    {
        var skip = SlideSkipResolver.AsksToSkip(null);

        await Assert.That(skip).IsFalse();
    }
}

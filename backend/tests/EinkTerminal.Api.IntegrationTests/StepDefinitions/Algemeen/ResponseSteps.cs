using EinkTerminal.Api.IntegrationTests.Support;

namespace EinkTerminal.Api.IntegrationTests.StepDefinitions.Algemeen;

[Binding]
public sealed class ResponseSteps(ScenarioState state)
{
    [Then("is de HTTP-statuscode {int}")]
    public async Task ThenIsDeHttpStatuscode(int statuscode) =>
        await Assert.That((int)state.Response!.StatusCode).IsEqualTo(statuscode);

    [Then("antwoordt de API met {string}")]
    public async Task ThenAntwoordtDeApiMet(string tekst) =>
        await Assert.That(await state.BodyAsync()).IsEqualTo(tekst);
}

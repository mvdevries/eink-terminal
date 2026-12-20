using EinkTerminal.Api.IntegrationTests.Support;

namespace EinkTerminal.Api.IntegrationTests.StepDefinitions.Common;

[Binding]
public sealed class ResponseSteps(ScenarioState state)
{
    [Then("the HTTP status code is {int}")]
    public async Task ThenTheHttpStatusCodeIs(int statusCode) =>
        await Assert.That((int)state.Response!.StatusCode).IsEqualTo(statusCode);

    [Then("the API answers with {string}")]
    public async Task ThenTheApiAnswersWith(string text) =>
        await Assert.That(await state.BodyAsync()).IsEqualTo(text);
}

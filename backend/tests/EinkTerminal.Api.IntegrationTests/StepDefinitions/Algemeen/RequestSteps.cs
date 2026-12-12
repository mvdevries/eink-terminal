using System.Text;
using EinkTerminal.Api.IntegrationTests.Support;

namespace EinkTerminal.Api.IntegrationTests.StepDefinitions.Algemeen;

[Binding]
public sealed class RequestSteps(ApiClient api, ScenarioState state)
{
    [When("ik {string} {string} aanroep")]
    public async Task WhenIkEenEndpointAanroep(string methode, string pad)
    {
        var request = new HttpRequestMessage(new HttpMethod(methode), pad);
        if (methode is "POST" or "PUT" or "PATCH")
        {
            request.Content = new StringContent("{}", Encoding.UTF8, "application/json");
        }

        state.Response = await api.Client.SendAsync(request);
    }
}

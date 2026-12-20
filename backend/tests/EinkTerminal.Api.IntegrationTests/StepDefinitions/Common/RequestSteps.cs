using System.Text;
using EinkTerminal.Api.IntegrationTests.Support;

namespace EinkTerminal.Api.IntegrationTests.StepDefinitions.Common;

[Binding]
public sealed class RequestSteps(ApiClient api, ScenarioState state)
{
    [When("I call {string} {string}")]
    public async Task WhenICallAnEndpoint(string method, string path)
    {
        var request = new HttpRequestMessage(new HttpMethod(method), path);
        if (method is "POST" or "PUT" or "PATCH")
        {
            request.Content = new StringContent("{}", Encoding.UTF8, "application/json");
        }

        state.Response = await api.Client.SendAsync(request);
    }
}

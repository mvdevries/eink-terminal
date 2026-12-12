namespace EinkTerminal.Api.IntegrationTests.Support;

public sealed class DeviceScenario
{
    public string MacAddress { get; set; } = string.Empty;

    public string ApiKey { get; set; } = string.Empty;

    public string FriendlyId { get; set; } = string.Empty;

    public Guid? DeviceId { get; set; }
}

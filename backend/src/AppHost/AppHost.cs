var builder = DistributedApplication.CreateBuilder(args);

var postgresPassword = builder.AddParameter("postgres-password", "EinkTerminalDev1!", secret: true);

var useEphemeralDatabase = Environment.GetEnvironmentVariable("EINK_EPHEMERAL_DB") is "1" or "true";

var postgres = builder
    .AddPostgres("pg", password: postgresPassword)
    .WithImageTag("18");

if (!useEphemeralDatabase)
{
    postgres
        .WithDataVolume()
        .WithLifetime(ContainerLifetime.Persistent);
}

var database = postgres.AddDatabase("postgres", databaseName: "einkterminal");

var renderWorker = builder
    .AddDotnetProject("renderworker", "../EinkTerminal.RenderWorker/EinkTerminal.RenderWorker.csproj")
    .WithHttpHealthCheck("/health/ready");

var api = builder
    .AddDotnetProject("api", "../EinkTerminal.Api/EinkTerminal.Api.csproj")
    .WithReference(database)
    .WaitFor(database)
    .WithReference(renderWorker)
    .WithEnvironment("RenderWorker__BaseUrl", renderWorker.GetEndpoint("http"))
    .WithHttpHealthCheck("/health/ready");

api.WithEnvironment("EinkTerminal__BaseUrl", api.GetEndpoint("http"));
var publicBaseUrl = Environment.GetEnvironmentVariable("EINK_PUBLIC_BASEURL");
if (publicBaseUrl is not null)
    api.WithEnvironment("EinkTerminal__PublicBaseUrl", publicBaseUrl);

builder
    .AddJavaScriptApp("frontend", "../../../frontend", runScriptName: "start:aspire")
    .WithReference(api)
    .WaitFor(api)
    .WithHttpEndpoint(port: 4306, env: "PORT")
    .WithExternalHttpEndpoints();

builder
    .Build()
    .Run();

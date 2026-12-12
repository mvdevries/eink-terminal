using EinkTerminal.Api.Extensions;
using EinkTerminal.Application.Extensions;
using EinkTerminal.Infrastructure.Apps.Extensions;
using EinkTerminal.Infrastructure.Database.Extensions;
using EinkTerminal.Infrastructure.Identity.Extensions;
using EinkTerminal.Infrastructure.Rendering.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddEinkTerminalApi(builder.Configuration)
    .AddEinkTerminalApplication(builder.Configuration)
    .AddEinkTerminalInfrastructureDatabase(builder.Configuration)
    .AddEinkTerminalInfrastructureIdentity(builder.Configuration)
    .AddEinkTerminalInfrastructureApps(builder.Configuration)
    .AddEinkTerminalInfrastructureRendering(builder.Configuration);
builder.Logging.AddEinkTerminalLogging();

var app = builder.Build();
await app.MigrateEinkTerminalDatabaseIfConfiguredAsync();
await app.SeedEinkTerminalDefaultsIfConfiguredAsync();
app.UseEinkTerminalApi();
await app.RunAsync();

public partial class Program;

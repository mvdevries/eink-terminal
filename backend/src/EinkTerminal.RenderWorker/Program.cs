using EinkTerminal.RenderWorker.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRenderWorker(builder.Configuration);
builder.Logging.AddRenderWorkerLogging();

var app = builder.Build();
app.UseRenderWorker();
await app.RunAsync();

using EinkTerminal.DeviceSimulator.Configuration;
using EinkTerminal.DeviceSimulator.Endpoints;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDeviceSimulator(builder.Environment, builder.Configuration);

var app = builder.Build();

app.Use(async (context, next) =>
{
    context.Response.Headers.CacheControl = "no-store";
    context.Response.Headers.XContentTypeOptions = "nosniff";
    context.Response.Headers.ContentSecurityPolicy =
        "default-src 'self'; img-src 'self'; style-src 'self'; script-src 'self'; connect-src 'self'; frame-ancestors 'none'";
    await next();
});

app.UseDefaultFiles();
app.UseStaticFiles();
app.MapSimulatorEndpoints();

app.Run();

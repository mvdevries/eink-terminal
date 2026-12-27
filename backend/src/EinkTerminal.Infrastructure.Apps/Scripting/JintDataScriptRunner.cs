using System.Text;
using System.Text.Json;
using EinkTerminal.Application.Features.Apps;
using EinkTerminal.Application.Ports;
using EinkTerminal.Domain.Common;
using EinkTerminal.Infrastructure.Apps.Options;
using Jint;
using Jint.Native;
using Microsoft.Extensions.Options;

namespace EinkTerminal.Infrastructure.Apps.Scripting;

public sealed class JintDataScriptRunner(IOptions<AppsOptions> options, IAppDataHttpClient httpClient) : IDataScriptRunner
{
    private const string EntryFunction = "data";

    private readonly AppsOptions _options = options.Value;

    public Task<Result<JsonDocument>> RunAsync(
        string script,
        JsonDocument settings,
        JsonDocument secrets,
        IReadOnlyCollection<string> allowedHosts,
        CancellationToken cancellationToken)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(_options.DataScriptTimeoutSeconds));

        try
        {
            return Task.FromResult(Run(script, settings, secrets, allowedHosts, timeout.Token));
        }
        catch (AppDataHostException ex)
        {
            return Task.FromResult<Result<JsonDocument>>(AppErrors.DataHostNotAllowed(ex.Host));
        }
        catch (AppDataHeaderException ex)
        {
            return Task.FromResult<Result<JsonDocument>>(AppErrors.DataScriptHeaderInvalid(ex.HeaderName));
        }
        catch (DataScriptOutputTooLargeException)
        {
            return Task.FromResult<Result<JsonDocument>>(AppErrors.DataScriptOutputTooLarge());
        }
        catch (OperationCanceledException)
        {
            return Task.FromResult<Result<JsonDocument>>(AppErrors.DataScriptTimedOut());
        }
        catch (Exception ex) when (FindHostException(ex) is { } host)
        {
            return Task.FromResult<Result<JsonDocument>>(AppErrors.DataHostNotAllowed(host.Host));
        }
        catch (Exception ex) when (FindHeaderException(ex) is { } header)
        {
            return Task.FromResult<Result<JsonDocument>>(AppErrors.DataScriptHeaderInvalid(header.HeaderName));
        }
        catch (Exception ex) when (IsTimeout(ex))
        {
            return Task.FromResult<Result<JsonDocument>>(AppErrors.DataScriptTimedOut());
        }
        catch (Exception ex)
        {
            return Task.FromResult<Result<JsonDocument>>(AppErrors.DataScriptFailed(ex.Message));
        }
    }

    private Result<JsonDocument> Run(
        string script,
        JsonDocument settings,
        JsonDocument secrets,
        IReadOnlyCollection<string> allowedHosts,
        CancellationToken cancellationToken)
    {
        var engine = CreateEngine(cancellationToken);
        var bridge = new JintHttpBridge(
            httpClient,
            _options.AllowedDataHosts,
            allowedHosts,
            _options.DataScriptMaxFetchResponseBytes,
            cancellationToken,
            _options.DataScriptMaxRequestBodyBytes);

        engine.SetValue("__httpGetText", (Func<JsValue?, JsValue?, string>)((url, headers) =>
            bridge.GetText(RequiredText(url), RequiredText(headers))));
        engine.SetValue("__httpRequest", (Func<JsValue?, JsValue?, JsValue?, JsValue?, string>)((method, url, headers, body) =>
            bridge.Request(RequiredText(method), RequiredText(url), RequiredText(headers), OptionalText(body))));
        engine.SetValue("__settingsJson", JsonSerializer.Serialize(settings));
        engine.SetValue("__secretsJson", JsonSerializer.Serialize(secrets));
        engine.Execute(ContextBootstrap);
        engine.Execute(script);

        if (engine.GetValue(EntryFunction).IsUndefined())
        {
            return AppErrors.DataScriptNoEntry();
        }

        var result = engine.Invoke(EntryFunction, engine.GetValue("__ctx"));

        return Serialize(result, cancellationToken);
    }

    private static string RequiredText(JsValue? value) => OptionalText(value) ?? string.Empty;

    private static string? OptionalText(JsValue? value)
    {
        if (value is null || value.IsNull() || value.IsUndefined())
        {
            return null;
        }

        if (value.IsObject())
        {
            throw new InvalidOperationException("The data script passed an object where text is expected.");
        }

        return value.ToString();
    }

    private Result<JsonDocument> Serialize(JsValue result, CancellationToken cancellationToken)
    {
        var output = new DataScriptOutput(_options.DataScriptMaxOutputBytes, cancellationToken);
        var json = JsonSerializer.Serialize(output.ToClrValue(result));

        if (Encoding.UTF8.GetByteCount(json) > _options.DataScriptMaxOutputBytes)
        {
            return AppErrors.DataScriptOutputTooLarge();
        }

        return JsonDocument.Parse(json);
    }

    private Engine CreateEngine(CancellationToken cancellationToken) =>
        new(engineOptions =>
        {
            engineOptions.LimitRecursion(64);
            engineOptions.Constraints.StackOverflowGuard = true;
            engineOptions.MaxStatements(_options.DataScriptMaxStatements);
            engineOptions.LimitMemory(_options.DataScriptMemoryLimitBytes);
            engineOptions.TimeoutInterval(TimeSpan.FromSeconds(_options.DataScriptTimeoutSeconds));
            engineOptions.CancellationToken(cancellationToken);
        });

    private static AppDataHostException? FindHostException(Exception exception)
    {
        for (var current = exception; current is not null; current = current.InnerException)
        {
            if (current is AppDataHostException host)
            {
                return host;
            }
        }

        return null;
    }

    private static AppDataHeaderException? FindHeaderException(Exception exception)
    {
        for (var current = exception; current is not null; current = current.InnerException)
        {
            if (current is AppDataHeaderException header)
            {
                return header;
            }
        }

        return null;
    }

    private static bool IsTimeout(Exception exception)
    {
        for (var current = exception; current is not null; current = current.InnerException)
        {
            var name = current.GetType().Name;

            if (current is TimeoutException
                || name.Contains("Timeout", StringComparison.Ordinal)
                || name.Contains("ExecutionCanceled", StringComparison.Ordinal)
                || name.Contains("StatementsCountOverflow", StringComparison.Ordinal)
                || name.Contains("MemoryLimitExceeded", StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }

    private const string ContextBootstrap =
        "delete globalThis.Atomics; delete globalThis.ShadowRealm; " +
        "function __headersJson(o) { return (o && o.headers) ? JSON.stringify(o.headers) : '{}'; } " +
        "var __ctx = { settings: JSON.parse(__settingsJson), secrets: JSON.parse(__secretsJson), " +
        "http: { getText: function (u, o) { return __httpGetText(u, __headersJson(o)); }, " +
        "getJson: function (u, o) { return JSON.parse(__httpGetText(u, __headersJson(o))); }, " +
        "request: function (r) { r = r || {}; return JSON.parse(__httpRequest(String(r.method || 'GET'), String(r.url), " +
        "__headersJson(r), __requestBody(r.body))); } } }; " +
        "function __requestBody(b) { if (b === undefined || b === null) { return null; } " +
        "return typeof b === 'string' ? b : JSON.stringify(b); }";
}

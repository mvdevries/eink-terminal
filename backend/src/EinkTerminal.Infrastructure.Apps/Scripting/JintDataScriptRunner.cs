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
        IReadOnlyDictionary<string, string> secrets,
        CancellationToken cancellationToken)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(_options.DataScriptTimeoutSeconds));

        try
        {
            return Task.FromResult(Run(script, settings, secrets, timeout.Token));
        }
        catch (AppDataHostException ex)
        {
            return Task.FromResult<Result<JsonDocument>>(AppErrors.DataHostNotAllowed(ex.Host));
        }
        catch (OperationCanceledException)
        {
            return Task.FromResult<Result<JsonDocument>>(AppErrors.DataScriptTimedOut());
        }
        catch (Exception ex) when (FindHostException(ex) is { } host)
        {
            return Task.FromResult<Result<JsonDocument>>(AppErrors.DataHostNotAllowed(host.Host));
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
        IReadOnlyDictionary<string, string> secrets,
        CancellationToken cancellationToken)
    {
        var engine = CreateEngine(cancellationToken);
        var bridge = new JintHttpBridge(
            httpClient,
            _options.AllowedDataHosts,
            _options.DataScriptMaxFetchResponseBytes,
            cancellationToken);

        engine.SetValue("__httpGetText", (Func<string, string>)bridge.GetText);
        engine.SetValue("__settingsJson", JsonSerializer.Serialize(settings));
        engine.SetValue("__secretsJson", JsonSerializer.Serialize(secrets));
        engine.Execute(ContextBootstrap);
        engine.Execute(script);

        if (engine.GetValue(EntryFunction).IsUndefined())
        {
            return AppErrors.DataScriptNoEntry();
        }

        var result = engine.Invoke(EntryFunction, engine.GetValue("__ctx"));

        return Serialize(result);
    }

    private Result<JsonDocument> Serialize(JsValue result)
    {
        var json = JsonSerializer.Serialize(result.ToObject());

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
        "var __ctx = { settings: JSON.parse(__settingsJson), secrets: JSON.parse(__secretsJson), " +
        "http: { getText: function (u) { return __httpGetText(u); }, " +
        "getJson: function (u) { return JSON.parse(__httpGetText(u)); } } };";
}

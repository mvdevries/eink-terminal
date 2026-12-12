using System.Text.Json;
using EinkTerminal.Domain.Common;

namespace EinkTerminal.Application.Ports;

public interface IDataScriptRunner
{
    Task<Result<JsonDocument>> RunAsync(
        string script,
        JsonDocument settings,
        IReadOnlyDictionary<string, string> secrets,
        IReadOnlyCollection<string> allowedHosts,
        CancellationToken cancellationToken);
}

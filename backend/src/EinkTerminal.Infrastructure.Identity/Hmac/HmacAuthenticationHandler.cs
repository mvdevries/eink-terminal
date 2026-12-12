using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using EinkTerminal.Application.Ports;
using EinkTerminal.Infrastructure.Database;
using EinkTerminal.Infrastructure.Identity.Authentication;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace EinkTerminal.Infrastructure.Identity.Hmac;

public sealed class HmacAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder,
    DatabaseContext context,
    ISecretProtector secretProtector,
    IHmacVerifier verifier,
    TimeProvider timeProvider) : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var headerValues = HmacHeaderReader.Read(Request.Headers);
        if (headerValues is null)
        {
            return AuthenticateResult.NoResult();
        }

        var token = await context.ApiTokens.FirstOrDefaultAsync(candidate => candidate.KeyId == headerValues.KeyId);
        if (token is null)
        {
            return AuthenticateResult.Fail("Unknown API key.");
        }

        string secret;
        try
        {
            secret = secretProtector.Unprotect(token.ProtectedSecret);
        }
        catch (CryptographicException)
        {
            return AuthenticateResult.Fail("The API token secret could not be read.");
        }

        var body = await ReadBodyAsync();
        var signedRequest = new SignedRequest(
            Request.Method,
            Request.Path.Value ?? string.Empty,
            body,
            headerValues.Timestamp,
            headerValues.Nonce,
            headerValues.Signature);

        var verification = verifier.Verify(signedRequest, secret);
        if (verification.IsFailure)
        {
            return AuthenticateResult.Fail(verification.Error.Code);
        }

        token.MarkUsed(timeProvider.GetUtcNow());
        await context.SaveChangesAsync();

        var principal = ClaimsPrincipalFactory.ForToken(token.Id, token.Name);
        return AuthenticateResult.Success(new AuthenticationTicket(principal, Scheme.Name));
    }

    private async Task<string> ReadBodyAsync()
    {
        Request.EnableBuffering();
        Request.Body.Position = 0;
        using var reader = new StreamReader(Request.Body, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, leaveOpen: true);
        var body = await reader.ReadToEndAsync();
        Request.Body.Position = 0;
        return body;
    }
}

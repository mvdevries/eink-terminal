using System.Security.Claims;
using EinkTerminal.Domain.Identity;
using EinkTerminal.Infrastructure.Identity.Constants;

namespace EinkTerminal.Infrastructure.Identity.Authentication;

public static class ClaimsPrincipalFactory
{
    public static ClaimsPrincipal ForUser(UserId userId, string username)
    {
        var identity = new ClaimsIdentity(AuthSchemes.Cookie);
        identity.AddClaim(new Claim(ClaimTypes.NameIdentifier, userId.Value.ToString()));
        identity.AddClaim(new Claim(ClaimTypes.Name, username));
        return new ClaimsPrincipal(identity);
    }

    public static ClaimsPrincipal ForToken(ApiTokenId tokenId, string name)
    {
        var identity = new ClaimsIdentity(AuthSchemes.Hmac);
        identity.AddClaim(new Claim(ClaimTypes.NameIdentifier, tokenId.Value.ToString()));
        identity.AddClaim(new Claim(ClaimTypes.Name, name));
        identity.AddClaim(new Claim(EinkClaims.TokenId, tokenId.Value.ToString()));
        return new ClaimsPrincipal(identity);
    }
}

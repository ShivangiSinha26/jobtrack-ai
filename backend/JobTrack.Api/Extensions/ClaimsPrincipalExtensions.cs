using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;

namespace JobTrack.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    // Reads the logged-in user's id from the "sub" claim inside the JWT.
    // Used by every controller that needs to know "who is calling?".
    public static int GetUserId(this ClaimsPrincipal user)
    {
        var sub = user.FindFirstValue(JwtRegisteredClaimNames.Sub)
            ?? throw new InvalidOperationException("The token has no 'sub' (user id) claim.");

        return int.Parse(sub);
    }
}

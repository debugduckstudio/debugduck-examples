// Debug Duck: Episode 17 - ASP.NET Core Auth, JWT & OAuth 2.0 / OIDC (401 vs 403, Claims, Policies & Refresh Rotation)
// Companion reference snippet for ASP.NET Core (.NET 9).
//
// Watch the visual explainer on YouTube: https://youtu.be/XHHBauHUFg0
// Free Visual Sample PDF & resources: https://thedebugduck.com

using System.Security.Claims;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace DebugDuck.Ep17AuthJwtOidc;

public static class AuthPolicyReference
{
    public static void ConfigureAuthorizationPolicies(IServiceCollection services)
    {
        services.AddAuthorizationBuilder()
            // Policy checks claims cleanly without scattering magic role strings
            .AddPolicy("CanApproveRefunds", policy =>
                policy.RequireAuthenticatedUser()
                      .RequireClaim("department", "finance")
                      .RequireRole("Manager", "Admin"));
    }

    public static void MapProtectedEndpoints(WebApplication app)
    {
        // Missing/invalid token -> 401 Unauthorized (AuthN failed)
        // Valid token missing "CanApproveRefunds" claims -> 403 Forbidden (AuthZ failed)
        app.MapPost("/api/refunds/{id:guid}/approve", (Guid id, ClaimsPrincipal user) =>
        {
            string approver = user.FindFirstValue(ClaimTypes.NameIdentifier) ?? "unknown";
            return TypedResults.Ok(new { RefundId = id, ApprovedBy = approver });
        })
        .RequireAuthorization("CanApproveRefunds");
    }
}

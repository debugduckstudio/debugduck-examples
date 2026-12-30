// Debug Duck: Episode 13 - ASP.NET Core Middleware Pipeline, Short-Circuiting & .NET 9 Order Traps
// Companion reference snippet for Program.cs in an ASP.NET Core (.NET 9) Web API.
//
// Watch the visual explainer on YouTube: https://youtu.be/p8NRRJkrRoA
// Free Visual Sample PDF & resources: https://thedebugduck.com

using System.Diagnostics;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace DebugDuck.Ep13Middleware;

// Factory-activated IMiddleware: safe for Scoped constructor injection!
public sealed class RequestTimingMiddleware : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        var sw = Stopwatch.StartNew();

        // Short-circuit example: reject missing API key before hitting downstream endpoints
        if (context.Request.Path.StartsWithSegments("/api/vip") &&
            !context.Request.Headers.ContainsKey("X-Vip-Key"))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsync("Missing X-Vip-Key header.");
            return; // Short-circuits pipeline!
        }

        await next(context); // Pass inward through the Russian-doll pipeline

        sw.Stop();
        if (!context.Response.HasStarted)
        {
            context.Response.Headers["X-Elapsed-Ms"] = sw.ElapsedMilliseconds.ToString();
        }
    }
}

public static class PipelineOrderReference
{
    public static void ConfigurePipeline(WebApplication app)
    {
        // Correct .NET 9 Middleware Order (never swap AuthN & AuthZ!):
        app.UseExceptionHandler("/error");
        app.UseHsts();
        app.UseHttpsRedirection();
        app.UseRouting();
        app.UseCors("AllowedFrontends");
        app.UseAuthentication(); // 1. Identify HttpContext.User first
        app.UseAuthorization();  // 2. Enforce [Authorize] policies second
        app.UseMiddleware<RequestTimingMiddleware>();
        app.MapGet("/api/ping", () => Results.Ok(new { Status = "Healthy" }));
    }
}

// Debug Duck: Episode 14 - ASP.NET Core DI Lifetimes (Transient, Scoped, Singleton), Captive Dependencies & .NET 9 Keyed Services
// Companion reference snippet for ASP.NET Core (.NET 9).
//
// Watch the visual explainer on YouTube: https://youtu.be/GUNgytr9mZ0
// Free Visual Sample PDF & resources: https://thedebugduck.com

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace DebugDuck.Ep14DiLifetimes;

public interface IPaymentGateway { string Provider { get; } Task<bool> ChargeAsync(decimal amount); }
public sealed class StripeGateway : IPaymentGateway { public string Provider => "Stripe"; public Task<bool> ChargeAsync(decimal amount) => Task.FromResult(true); }
public sealed class PayPalGateway : IPaymentGateway { public string Provider => "PayPal"; public Task<bool> ChargeAsync(decimal amount) => Task.FromResult(true); }

public sealed class ScopedOrderContext { public Guid RequestId { get; } = Guid.NewGuid(); }

// Safe Singleton / BackgroundService using IServiceScopeFactory (zero Captive Dependency!)
public sealed class OrderCleanupWorker(IServiceScopeFactory scopeFactory) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(5));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            using var scope = scopeFactory.CreateScope();
            var ctx = scope.ServiceProvider.GetRequiredService<ScopedOrderContext>();
            Console.WriteLine($"Processed cleanup in fresh scope: {ctx.RequestId}");
        }
    }
}

public static class DiRegistrationReference
{
    public static void RegisterServices(IServiceCollection services)
    {
        // Standard lifetimes
        services.AddScoped<ScopedOrderContext>();
        services.AddHostedService<OrderCleanupWorker>();

        // .NET 8/9+ Keyed Services (eliminates boilerplate factory switches)
        services.AddKeyedScoped<IPaymentGateway, StripeGateway>("stripe");
        services.AddKeyedScoped<IPaymentGateway, PayPalGateway>("paypal");
    }

    // Consuming a Keyed Service cleanly via [FromKeyedServices]
    public static Task<bool> ChargeWithStripeAsync([FromKeyedServices("stripe")] IPaymentGateway gateway, decimal total)
        => gateway.ChargeAsync(total);
}

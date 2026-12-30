// Debug Duck: Episode 18 - Clean Architecture vs. Vertical Slices, .NET 9 Resilience & Testcontainers
// Companion reference snippet for resilient .NET 9 services and real Docker integration tests.
//
// Watch the visual explainer on YouTube: https://youtu.be/wknCvpqr730
// Free Visual Sample PDF & resources: https://thedebugduck.com

using Microsoft.Extensions.DependencyInjection;

namespace DebugDuck.Ep18CleanArchResilience;

public interface IExternalPaymentClient
{
    Task<string> GetStatusAsync(string paymentId, CancellationToken ct);
}

public sealed class ExternalPaymentClient(HttpClient http) : IExternalPaymentClient
{
    public Task<string> GetStatusAsync(string paymentId, CancellationToken ct)
        => http.GetStringAsync($"/payments/{paymentId}", ct);
}

public static class ResilienceAndTestcontainersReference
{
    // 1. .NET 9 Standard Resilience Handler (Polly v8):
    // Wires Total Timeout -> Exponential Backoff Retry w/ Jitter -> Circuit Breaker -> Attempt Timeout
    public static void AddResilientPaymentClient(IServiceCollection services)
    {
        services.AddHttpClient<IExternalPaymentClient, ExternalPaymentClient>(client =>
        {
            client.BaseAddress = new Uri("https://payments.duckcoffee.internal");
        })
        .AddStandardResilienceHandler();
    }

    // 2. Real Docker Integration Test with Testcontainers + WebApplicationFactory
    // Replaces fragile EF Core InMemory mocks with a real ephemeral PostgreSQL container!
    public const string TestcontainersFixtureSnippet = """
        public sealed class PostgresTestFixture : IAsyncLifetime
        {
            public PostgreSqlContainer Db { get; } = new PostgreSqlBuilder()
                .WithImage("postgres:16-alpine")
                .Build();

            public Task InitializeAsync() => Db.StartAsync();
            public Task DisposeAsync() => Db.DisposeAsync().AsTask();
        }
        """;
  }

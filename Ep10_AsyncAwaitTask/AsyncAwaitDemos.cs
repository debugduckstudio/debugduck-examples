// Debug Duck: Episode 10 - async / await & Task Under the Hood (.Result Deadlocks, Task.WhenAll & ValueTask)
// Companion runnable examples using Duck's Coffee Shop async kitchen workflow.
//
// Watch the visual explainer on YouTube: https://youtu.be/8VqA1aUvJEQ
// Free Visual Sample PDF & resources: https://thedebugduck.com

namespace DebugDuck.Ep10AsyncAwaitTask;

public static class AsyncAwaitDemos
{
    private static readonly Dictionary<string, decimal> PriceCache = new()
    {
        ["Latte"] = 5.00m,
        ["Espresso"] = 3.50m,
    };

    public static async Task RunAllAsync(CancellationToken ct = default)
    {
        Console.WriteLine("=== Debug Duck Ep 10: async / await & Task Under the Hood ===\n");
        await SequentialVsConcurrentDemoAsync(ct);
        await ValueTaskHotPathDemoAsync();
    }

    // 1. Task.WhenAll runs independent I/O concurrently instead of waiting one by one
    public static async Task SequentialVsConcurrentDemoAsync(CancellationToken ct)
    {
        Console.WriteLine("--- 1. Concurrent I/O with Task.WhenAll ---");
        Task<string> brewTask = SimulateIoAsync("Brewing Espresso", 120, ct);
        Task<string> toastTask = SimulateIoAsync("Toasting Croissant", 150, ct);

        string[] results = await Task.WhenAll(brewTask, toastTask);
        foreach (var r in results) Console.WriteLine($"  Done: {r}");
        Console.WriteLine();
    }

    // 2. ValueTask<T> avoids Task<T> heap allocation on synchronous cache hits
    public static ValueTask<decimal> GetPriceAsync(string drink)
    {
        if (PriceCache.TryGetValue(drink, out decimal cached))
            return ValueTask.FromResult(cached); // Zero Task allocation!

        return new ValueTask<decimal>(FetchPriceFromDbAsync(drink));
    }

    public static async Task ValueTaskHotPathDemoAsync()
    {
        Console.WriteLine("--- 2. ValueTask<T> Cache Hit (Zero Task Heap Allocation) ---");
        // Rule: always await a ValueTask strictly ONCE!
        decimal lattePrice = await GetPriceAsync("Latte");
        decimal matchaPrice = await GetPriceAsync("Matcha");
        Console.WriteLine($"  Latte (cached): ${lattePrice:F2} | Matcha (DB): ${matchaPrice:F2}\n");
    }

    private static async Task<string> SimulateIoAsync(string step, int ms, CancellationToken ct)
    {
        await Task.Delay(ms, ct);
        return step;
    }

    private static async Task<decimal> FetchPriceFromDbAsync(string drink)
    {
        await Task.Delay(50);
        return 5.75m;
    }
}

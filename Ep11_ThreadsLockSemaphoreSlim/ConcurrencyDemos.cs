// Debug Duck: Episode 11 - C# Threads, Race Conditions, SemaphoreSlim & C# 13 System.Threading.Lock
// Companion runnable examples demonstrating race conditions, Interlocked, C# 13 Lock, and async SemaphoreSlim.
//
// Watch the visual explainer on YouTube: https://youtu.be/svxNkiLSI8Y
// Free Visual Sample PDF & resources: https://thedebugduck.com

namespace DebugDuck.Ep11ThreadsLockSemaphoreSlim;

public static class ConcurrencyDemos
{
    public static async Task RunAllAsync()
    {
        Console.WriteLine("=== Debug Duck Ep 11: Threads, Race Conditions, SemaphoreSlim & C# 13 Lock ===\n");
        InterlockedVsRaceConditionDemo();
        CSharp13LockDemo();
        await SemaphoreSlimAsyncGateDemo();
    }

    // 1. Atomic counter with Interlocked.Increment (lock-free, zero lost updates)
    public static void InterlockedVsRaceConditionDemo()
    {
        Console.WriteLine("--- 1. Atomic Counter with Interlocked ---");
        int safeCount = 0;
        Parallel.For(0, 10_000, _ => Interlocked.Increment(ref safeCount));
        Console.WriteLine($"  Expected: 10000 | Interlocked result: {safeCount}\n");
    }

    // 2. C# 13 / .NET 9 System.Threading.Lock (faster, dedicated lock type)
    public static void CSharp13LockDemo()
    {
        Console.WriteLine("--- 2. C# 13 System.Threading.Lock ---");
        var balanceLock = new Lock();
        decimal registerTotal = 0m;

        Parallel.For(0, 1_000, _ =>
        {
            using (balanceLock.EnterScope())
            {
                registerTotal += 5.00m;
            }
        });
        Console.WriteLine($"  Register total (1000 x $5): ${registerTotal:F2}\n");
    }

    // 3. SemaphoreSlim(maxConcurrency): async-safe throttling across await boundaries
    public static async Task SemaphoreSlimAsyncGateDemo()
    {
        Console.WriteLine("--- 3. Async Gate with SemaphoreSlim (max 2 baristas at once) ---");
        using var gate = new SemaphoreSlim(initialCount: 2, maxCount: 2);

        var tasks = Enumerable.Range(1, 5).Select(async orderId =>
        {
            await gate.WaitAsync();
            try
            {
                Console.WriteLine($"  [Start] Making Order #{orderId}");
                await Task.Delay(60);
                Console.WriteLine($"  [Done]  Order #{orderId}");
            }
            finally
            {
                gate.Release();
            }
        });

        await Task.WhenAll(tasks);
    }
}

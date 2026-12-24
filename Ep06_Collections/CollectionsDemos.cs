// Debug Duck: Episode 06 - C# Collections Under the Hood
// Companion runnable examples for: List<T>, Dictionary<TKey, TValue>, HashSet<T>,
// Queue<T>, Stack<T>, FrozenDictionary<TKey, TValue>, and ConcurrentDictionary + Lazy<T>.
//
// Watch the visual explainer on YouTube (@TheDebugDuckDev)
// Free Visual Sample PDF & resources: https://thedebugduck.com

using System.Collections.Concurrent;
using System.Collections.Frozen;
using System.Diagnostics;

namespace DebugDuck.Ep06Collections;

public static class CollectionsDemos
{
    public static void RunAll()
    {
        Console.WriteLine("=== Debug Duck Ep 06: C# Collections Under the Hood ===\n");
        ListCapacityAndShiftDemo();
        DictionaryTryGetValueDemo();
        HashSetUniqueAndSetMathDemo();
        QueueAndStackDemo();
        FrozenAndConcurrentLazyDemo();
    }

    // 1. List<T>: Watch internal array capacity double (0 -> 4 -> 8 -> 16) vs EnsureCapacity
    public static void ListCapacityAndShiftDemo()
    {
        Console.WriteLine("--- 1. List<T> Capacity Doubling & EnsureCapacity ---");
        var dynamicList = new List<string>();
        Console.WriteLine($"Start: Count={dynamicList.Count}, Capacity={dynamicList.Capacity}");

        int lastCap = dynamicList.Capacity;
        for (int i = 1; i <= 17; i++)
        {
            dynamicList.Add($"Order #{i}");
            if (dynamicList.Capacity != lastCap)
            {
                Console.WriteLine($"  After adding item #{i}: Capacity resized {lastCap} -> {dynamicList.Capacity}");
                lastCap = dynamicList.Capacity;
            }
        }

        // Pre-sizing skips intermediate allocations & copying
        var preSized = new List<string>(capacity: 1000);
        preSized.EnsureCapacity(5000);
        Console.WriteLine($"Pre-sized Capacity: {preSized.Capacity}");

        // O(1) index access vs O(n) Insert(0)
        string third = dynamicList[2];
        dynamicList.Insert(0, "VIP Mocha"); // Shifts every existing item right!
        Console.WriteLine($"Original index 2: {third} | New index 0: {dynamicList[0]}\n");
    }

    // 2. Dictionary<TKey, TValue>: TryGetValue single lookup & O(1) vs List O(n)
    public static void DictionaryTryGetValueDemo()
    {
        Console.WriteLine("--- 2. Dictionary<TKey, TValue> TryGetValue & Speed ---");
        var prices = new Dictionary<string, decimal>
        {
            ["LATTE"] = 4.50m,
            ["MOCHA"] = 5.00m,
            ["ESPRESSO"] = 3.25m,
        };

        // Best practice: check AND fetch in ONE single hash lookup
        if (prices.TryGetValue("LATTE", out decimal price))
        {
            Console.WriteLine($"LATTE price (single lookup): ${price:F2}");
        }

        // Mini speed comparison: 20,000 items looked up 5,000 times
        var listIds = Enumerable.Range(0, 20_000).Select(i => $"USER-{i}").ToList();
        var dictIds = listIds.ToDictionary(id => id, _ => true);

        var sw = Stopwatch.StartNew();
        int listHits = 0;
        for (int i = 0; i < 5_000; i++)
            if (listIds.Contains("USER-19999")) listHits++;
        long listMs = sw.ElapsedMilliseconds;

        sw.Restart();
        int dictHits = 0;
        for (int i = 0; i < 5_000; i++)
            if (dictIds.TryGetValue("USER-19999", out _)) dictHits++;
        long dictMs = sw.ElapsedMilliseconds;

        Console.WriteLine($"5,000 worst-case lookups -> List.Contains: {listMs} ms | Dictionary: {dictMs} ms\n");
    }

    // 3. HashSet<T>: O(1) uniqueness & built-in set math
    public static void HashSetUniqueAndSetMathDemo()
    {
        Console.WriteLine("--- 3. HashSet<T> Uniqueness & Set Math ---");
        var vipIds = new HashSet<string>();
        bool addedFirst = vipIds.Add("USER-42");
        bool addedDuplicate = vipIds.Add("USER-42");
        Console.WriteLine($"Add USER-42 first time: {addedFirst} | duplicate: {addedDuplicate}");

        vipIds.Add("USER-07");
        vipIds.Add("USER-99");

        var morningBuyers = new HashSet<string> { "USER-42", "USER-99", "GUEST-12" };
        vipIds.IntersectWith(morningBuyers);
        Console.WriteLine($"VIPs who ordered this morning: {string.Join(", ", vipIds)}\n");
    }

    // 4. Queue<T> (FIFO Circular Array) & Stack<T> (LIFO Top-Pointer Array)
    public static void QueueAndStackDemo()
    {
        Console.WriteLine("--- 4. Queue<T> (FIFO) & Stack<T> (LIFO) ---");
        var drinkLine = new Queue<string>();
        drinkLine.Enqueue("Flat White");
        drinkLine.Enqueue("Cold Brew");
        Console.WriteLine($"Next drink served (FIFO): {drinkLine.Dequeue()}");

        var undoStack = new Stack<string>();
        undoStack.Push("Add Oat Milk");
        undoStack.Push("Add Vanilla");
        Console.WriteLine($"Cashier Undo popped (LIFO): {undoStack.Pop()}\n");
    }

    // 5. FrozenDictionary (read-only) & ConcurrentDictionary.GetOrAdd + Lazy<T> Fix
    public static void FrozenAndConcurrentLazyDemo()
    {
        Console.WriteLine("--- 5. FrozenDictionary & ConcurrentDictionary + Lazy<T> ---");

        // Immutable, lookup-optimized startup cache (.NET 8+)
        var rawPrices = new Dictionary<string, decimal>
        {
            ["LATTE"] = 4.50m,
            ["COLD_BREW"] = 4.25m,
        };
        FrozenDictionary<string, decimal> frozenMenu = rawPrices.ToFrozenDictionary();
        Console.WriteLine($"FrozenDictionary lookup LATTE: ${frozenMenu["LATTE"]:F2}");

        // Concurrent writes with fine-grained internal locks
        var pastryStock = new ConcurrentDictionary<string, int>();
        Parallel.For(0, 100, _ => pastryStock.AddOrUpdate("CROISSANT", 1, (_, count) => count + 1));
        Console.WriteLine($"Thread-safe pastryStock[\"CROISSANT\"]: {pastryStock["CROISSANT"]}");

        // Senior Interview Trap: GetOrAdd factory runs OUTSIDE locks -> can run multiple times!
        // Fix: Wrap the cached value in Lazy<T> so LoadFromDb runs strictly ONCE.
        int dbCallCount = 0;
        var safeCache = new ConcurrentDictionary<string, Lazy<string>>();

        string LoadFromDb(string key)
        {
            Interlocked.Increment(ref dbCallCount);
            Thread.Sleep(25);
            return $"CustomerRecord({key})";
        }

        Parallel.For(0, 8, _ =>
        {
            _ = safeCache.GetOrAdd(
                "VIP-42",
                k => new Lazy<string>(() => LoadFromDb(k))
            ).Value;
        });

        Console.WriteLine($"8 concurrent threads called GetOrAdd + Lazy<T> -> DB calls: {dbCallCount} (strictly 1!)\n");
    }
}

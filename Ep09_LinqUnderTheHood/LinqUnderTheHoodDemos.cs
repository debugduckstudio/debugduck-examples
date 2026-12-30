// Debug Duck: Episode 09 - LINQ Under the Hood (Deferred Execution, Multiple Enumeration & IEnumerable vs. IQueryable)
// Companion runnable examples using Duck's Coffee Shop orders.
//
// Watch the visual explainer on YouTube: https://youtu.be/LJd7aaKAKZE
// Free Visual Sample PDF & resources: https://thedebugduck.com

namespace DebugDuck.Ep09LinqUnderTheHood;

public sealed record CoffeeOrder(int Id, string Drink, decimal Price, bool IsPaid);

public static class LinqUnderTheHoodDemos
{
    public static void RunAll()
    {
        Console.WriteLine("=== Debug Duck Ep 09: LINQ Under the Hood ===\n");
        DeferredExecutionDemo();
        MultipleEnumerationTrapDemo();
        CustomYieldIteratorDemo();
    }

    // 1. Deferred Execution: query defines a recipe, executes ONLY on iteration
    public static void DeferredExecutionDemo()
    {
        Console.WriteLine("--- 1. Deferred Execution ---");
        var orders = new List<CoffeeOrder>
        {
            new(1, "Latte", 5.00m, true),
            new(2, "Espresso", 3.50m, false),
        };

        IEnumerable<CoffeeOrder> paidQuery = orders.Where(o => o.IsPaid);

        // Added AFTER defining the query, yet included when enumerated!
        orders.Add(new(3, "Mocha", 5.50m, true));

        foreach (var o in paidQuery)
            Console.WriteLine($"  Paid order: #{o.Id} {o.Drink}");
        Console.WriteLine();
    }

    // 2. Multiple Enumeration Trap & Materialization Fix (.ToList())
    public static void MultipleEnumerationTrapDemo()
    {
        Console.WriteLine("--- 2. Avoiding Multiple Enumeration ---");
        int filterCalls = 0;
        var source = Enumerable.Range(1, 5).Select(i =>
        {
            filterCalls++;
            return new CoffeeOrder(i, $"Drink-{i}", i * 2.50m, true);
        });

        // Materialize ONCE when you need both .Any(), .Count(), and foreach!
        List<CoffeeOrder> materialized = source.ToList();
        Console.WriteLine($"  Has items: {materialized.Any()}, Count: {materialized.Count}, Total: ${materialized.Sum(o => o.Price):F2}");
        Console.WriteLine($"  Projection executed exactly {filterCalls} times (not 15!)\n");
    }

    // 3. How LINQ works under the hood: yield return state machine
    public static IEnumerable<T> DuckWhere<T>(IEnumerable<T> items, Func<T, bool> predicate)
    {
        foreach (var item in items)
        {
            if (predicate(item))
                yield return item;
        }
    }

    public static void CustomYieldIteratorDemo()
    {
        Console.WriteLine("--- 3. Custom yield return Iterator ---");
        var prices = new[] { 3.50m, 6.00m, 8.25m, 4.00m };
        foreach (var premium in DuckWhere(prices, p => p >= 5.00m))
            Console.WriteLine($"  Premium drink: ${premium:F2}");
    }
}

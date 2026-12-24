// Debug Duck: Episode 07 - Delegates, Func, Action, Predicates & Closures
// Companion runnable examples comparing Old C# (1.0 / 2.0) vs. Modern C# (3.0 / 5.0 / 9 / 10 / 12).
//
// Watch the visual explainer on YouTube (@TheDebugDuckDev)
// Free Visual Sample PDF & resources: https://thedebugduck.com

namespace DebugDuck.Ep07DelegatesAndClosures;

public static class DelegatesClosuresDemos
{
    // Custom delegate ("Recipe Card Slot": decimal -> decimal)
    public delegate decimal DiscountRule(decimal price);

    public static void RunAll()
    {
        Console.WriteLine("=== Debug Duck Ep 07: Delegates, Func, Action & Closures ===\n");
        CustomDelegateDemo();
        BuiltInActionFuncPredicateDemo();
        MulticastAndSafeInvocationDemo();
        OldVsModernLambdaEvolutionDemo();
        ClosureForLoopBugAndStaticLambdaDemo();
    }

    // 1. Custom Delegate: Passing behavior straight into Checkout()
    public static void CustomDelegateDemo()
    {
        Console.WriteLine("--- 1. Custom Delegate (Recipe Card Slot) ---");
        static decimal ApplyVip(decimal p) => p * 0.80m;
        static decimal Checkout(decimal price, DiscountRule rule) => rule(price);

        decimal total = Checkout(5.00m, ApplyVip);
        Console.WriteLine($"VIP Latte ($5.00 -> 20% off): ${total:F2}\n");
    }

    // 2. Built-in Action<T>, Func<TIn, TResult>, and Predicate<T> vs Func<T, bool>
    public static void BuiltInActionFuncPredicateDemo()
    {
        Console.WriteLine("--- 2. Action, Func & Predicate ---");
        Action<string> printReceipt = msg => Console.WriteLine($"  [Receipt] {msg}");
        printReceipt("Latte Ready!");

        Func<decimal, int, decimal> calcTotal = (price, qty) => price * qty;
        Console.WriteLine($"  3 Lattes @ $4.50 = ${calcTotal(4.50m, 3):F2}");

        var orderTotals = new List<decimal> { 4.50m, 22.00m, 8.75m, 31.50m };
        Predicate<decimal> isLargePred = t => t >= 20m;      // Older List.FindAll
        Func<decimal, bool> isLargeFunc = t => t >= 20m;     // Modern LINQ Where

        Console.WriteLine($"  List.FindAll count: {orderTotals.FindAll(isLargePred).Count}");
        Console.WriteLine($"  LINQ .Where count:  {orderTotals.Where(isLargeFunc).Count()}\n");
    }

    // 3. Multicast Delegates (+=) & Safe Error Isolation via GetInvocationList()
    public static void MulticastAndSafeInvocationDemo()
    {
        Console.WriteLine("--- 3. Multicast (+=) & GetInvocationList() ---");
        Action<string> onPaid = id => Console.WriteLine($"  1. Printed receipt for {id}");
        onPaid += id => throw new InvalidOperationException($"Email server timeout on {id}");
        onPaid += id => Console.WriteLine($"  3. Added loyalty points for {id}");

        foreach (Action<string> step in onPaid.GetInvocationList())
        {
            try
            {
                step("ORD-107");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  [Caught safely so Step 3 still runs]: {ex.Message}");
            }
        }
        Console.WriteLine();
    }

    // 4. Old C# (1.0 / 2.0) vs. Modern C# (3.0 / 10 / 12) Lambda Evolution
    public static void OldVsModernLambdaEvolutionDemo()
    {
        Console.WriteLine("--- 4. Old C# -> Modern C# 12 Lambda Evolution ---");
        static decimal NamedVip(decimal p) => p * 0.80m;

        // C# 1.0: Named method
        DiscountRule r1 = new DiscountRule(NamedVip);

        // C# 2.0: Anonymous method
        DiscountRule r2 = delegate (decimal p) { return p * 0.80m; };

        // C# 3.0: Lambda expression
        Func<decimal, decimal> r3 = p => p * 0.80m;

        // C# 10+: Natural lambda type (var infers Func<decimal, decimal>)
        var r10 = (decimal p) => p * 0.80m;

        // C# 12+: Default lambda parameters!
        var applyDiscount = (decimal p, decimal rate = 0.10m) => p * (1 - rate);

        Console.WriteLine($"  C# 1/2/3/10 VIP ($5.00): ${r1(5m):F2}, ${r2(5m):F2}, ${r3(5m):F2}, ${r10(5m):F2}");
        Console.WriteLine($"  C# 12 default 10%: ${applyDiscount(5.00m):F2} | custom 25%: ${applyDiscount(5.00m, 0.25m):F2}\n");
    }

    // 5. Closures, The Famous For-Loop Bug, 1-Line Fix & C# 9 Static Lambdas
    public static void ClosureForLoopBugAndStaticLambdaDemo()
    {
        Console.WriteLine("--- 5. Closure For-Loop Bug, Fix & C# 9 static Lambda ---");

        // BUG: All 3 lambdas share ONE captured variable 'i' (which becomes 3!)
        var buggyButtons = new List<Action>();
        for (int i = 0; i < 3; i++)
        {
            buggyButtons.Add(() => Console.Write($"Order #{i}  "));
        }
        Console.Write("  Buggy output: ");
        foreach (var click in buggyButtons) click();
        Console.WriteLine();

        // FIX: Copy into a fresh local variable per iteration (fresh heap backpack!)
        var fixedButtons = new List<Action>();
        for (int i = 0; i < 3; i++)
        {
            int orderNum = i;
            fixedButtons.Add(() => Console.Write($"Order #{orderNum}  "));
        }
        Console.Write("  Fixed output: ");
        foreach (var click in fixedButtons) click();
        Console.WriteLine();

        // C# 9+ static lambda: compile-time guarantee of ZERO accidental captures!
        Func<decimal, decimal> fastDiscount = static price => price * 0.85m;
        Console.WriteLine($"  C# 9 static lambda (zero heap capture): ${fastDiscount(5.00m):F2}\n");
    }
}

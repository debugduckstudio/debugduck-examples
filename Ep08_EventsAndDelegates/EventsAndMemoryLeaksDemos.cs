// Debug Duck: Episode 08 - C# Events vs. Delegates & Memory Leaks
// Companion runnable examples: event encapsulation, EventHandler<T>, memory leaks from forgotten -=, and IDisposable cleanup.
//
// Watch the visual explainer on YouTube: https://youtu.be/fvy_xTj84iw
// Free Visual Sample PDF & resources: https://thedebugduck.com

namespace DebugDuck.Ep08EventsAndDelegates;

public sealed record OrderCompletedEventArgs(string OrderId, decimal Total);

public sealed class CoffeeShopTicker
{
    // Safe encapsulation: external callers can ONLY += or -= (cannot overwrite with = or invoke directly)
    public event EventHandler<OrderCompletedEventArgs>? OrderCompleted;

    public void CompleteOrder(string orderId, decimal total)
    {
        Console.WriteLine($"  [Publisher] Completed {orderId} (${total:F2})");
        OrderCompleted?.Invoke(this, new OrderCompletedEventArgs(orderId, total));
    }
}

public sealed class ReceiptScreen : IDisposable
{
    private readonly CoffeeShopTicker _ticker;
    private readonly string _name;

    public ReceiptScreen(CoffeeShopTicker ticker, string name)
    {
        _ticker = ticker;
        _name = name;
        _ticker.OrderCompleted += OnOrderCompleted;
    }

    private void OnOrderCompleted(object? sender, OrderCompletedEventArgs e)
        => Console.WriteLine($"  [{_name}] Printed receipt for {e.OrderId}");

    // Always unsubscribe from longer-lived / Singleton publishers to prevent GC retention leaks!
    public void Dispose()
    {
        _ticker.OrderCompleted -= OnOrderCompleted;
        Console.WriteLine($"  [{_name}] Unsubscribed cleanly (eligible for GC)");
    }
}

public static class EventsAndMemoryLeaksDemos
{
    public static void RunAll()
    {
        Console.WriteLine("=== Debug Duck Ep 08: C# Events vs. Delegates & Memory Leaks ===\n");
        var ticker = new CoffeeShopTicker();

        using (var screen = new ReceiptScreen(ticker, "CounterScreen-1"))
        {
            ticker.CompleteOrder("ORD-801", 6.50m);
        }

        // CounterScreen-1 is disposed and unsubscribed, so it will NOT fire or leak RAM
        ticker.CompleteOrder("ORD-802", 4.25m);
    }
}

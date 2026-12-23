// Episode 02: Stack vs. Heap, Value vs. Reference Types & Boxing
// Watch: https://youtu.be/nb9kQ5iMYm4

// Mystery #1: Reference type copy shares the exact same Heap object (#B04)!
public class PriceQuoteClass
{
    public decimal Total { get; set; }
    public PriceQuoteClass(decimal total) => Total = total;
}

// Tiny immutable value type (ideal readonly struct)
public readonly struct MoneyPoint(decimal x, decimal y)
{
    public decimal X { get; } = x;
    public decimal Y { get; } = y;
}

public static class MemoryExamples
{
    // Zero-copy parameter keywords
    public static decimal ReadTotal(in MoneyPoint point) => point.X + point.Y;
    public static void ApplyVip(ref decimal total) => total -= 2.00m;
    public static bool TryReadPrice(string input, out decimal price) => decimal.TryParse(input, out price);

    // Mystery #2: Boxing vs. Generics <T>
    public static void LogBoxed(object value) { /* Boxes every int -> Heap allocation! */ }
    public static void LogUnboxed<T>(T value) { /* Zero boxing for value types! */ }

    public static void Demo()
    {
        var baseQuote = new PriceQuoteClass(8.50m);
        var vipQuote = baseQuote; // Copies address only
        vipQuote.Total = 6.50m;
        Console.WriteLine($"baseQuote.Total = {baseQuote.Total}"); // 6.50!

        // Boxing demo
        for (int i = 0; i < 50_000; i++)
        {
            LogUnboxed(i); // Keep object out of hot loops!
        }
    }
}

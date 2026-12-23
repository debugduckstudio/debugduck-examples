// Episode 03: Immutability, Records, Equality & Null Safety
// Watch: https://youtu.be/vPz-gvFjbX0

// 1-line Value Equality + Immutability (replaces ~25 lines of Equals/GetHashCode boilerplate!)
public record Money(decimal Amount, string Currency);

// Laminated menu card copy with `with` expression
public record PriceQuote(decimal Total, string CustomerName);

// Watch out: `required` checks SUPPLIED, NOT non-null!
public class UserProfile
{
    public required string Email { get; init; }       // Supplied + non-null expected
    public required string? MiddleName { get; init; } // Supplied, yet null still compiles!
}

public static class RecordsAndNullDemos
{
    public static void Demo()
    {
        // Mystery #1 Solved: identical Money keys match cleanly inside Dictionary!
        var rules = new Dictionary<Money, string>
        {
            [new Money(10m, "EUR")] = "Standard"
        };
        Console.WriteLine(rules[new Money(10m, "EUR")]); // "Standard"

        // Episode 2 mutation bug solved permanently with `with`
        var samQuote = new PriceQuote(8.50m, "Sam");
        var vipQuote = samQuote with { Total = 6.50m };
        Console.WriteLine($"Sam: €{samQuote.Total}, VIP: €{vipQuote.Total}"); // 8.50, 6.50

        // Mystery #2 Solved: safe null handling instead of `!`
        string? guestEmail = null;
        int emailLength = guestEmail?.Length ?? 0;
        Console.WriteLine($"Guest email length: {emailLength}"); // 0
    }
}

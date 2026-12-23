// Episode 01: OOP in C# Explained Simply (Duck's Coffee Shop)
// Watch: https://youtu.be/K-TreuLjR8o

public class CoffeeOrder
{
    // Encapsulation: protect state from negative prices!
    public string DrinkName { get; }
    public decimal Price { get; private set; }

    public CoffeeOrder(string drinkName, decimal price)
    {
        if (price <= 0) throw new ArgumentOutOfRangeException(nameof(price));
        DrinkName = drinkName;
        Price = price;
    }

    public void ApplyDiscount(decimal percent)
    {
        if (percent is < 0 or > 50) throw new ArgumentOutOfRangeException(nameof(percent));
        Price = Math.Round(Price * (1 - percent / 100m), 2);
    }
}

// Abstraction + Polymorphism: swap payment providers without if/else chains
public interface IPaymentMethod
{
    string Charge(decimal amount);
}

public class CardPayment : IPaymentMethod
{
    public string Charge(decimal amount) => $"Charged €{amount:F2} via Card.";
}

public class ApplePayPayment : IPaymentMethod
{
    public string Charge(decimal amount) => $"Charged €{amount:F2} via Apple Pay.";
}

// Composition over Inheritance: MenuItem HAS A payment / milk strategy instead of deep trees
public class CheckoutService(IPaymentMethod paymentMethod)
{
    public string PayOrder(CoffeeOrder order) => paymentMethod.Charge(order.Price);
}

// Episode 05: Generics in C# Explained Simply (Constraints, Reification & Variance)
// Watch: https://youtu.be/ddoWkW9gCH0

public interface IEntity
{
    int Id { get; }
}

public class CoffeeOrder : IEntity
{
    public int Id { get; init; }
    public string DrinkName { get; init; } = "";
}

// 1. Generic Repository<T> with `where` constraint (zero duplicate repos, compile-time safe!)
public interface IRepository<T> where T : class, IEntity
{
    void Save(T entity);
    T? GetById(int id);
}

public class InMemoryRepository<T> : IRepository<T> where T : class, IEntity
{
    private readonly Dictionary<int, T> _store = new();
    public void Save(T entity) => _store[entity.Id] = entity;
    public T? GetById(int id) => _store.TryGetValue(id, out var item) ? item : null;
}

// 2. Multi-parameter Result<TValue, TError>
public record Result<TValue, TError>(TValue? Value, TError? Error)
{
    public bool IsSuccess => Error is null;
}

// 3. Covariance (out T = Output Only) & Contravariance (in T = Input Only)
public class Drink { public string Name { get; init; } = "Drink"; }
public class Espresso : Drink { public int Shots { get; init; } = 1; }

public static class GenericsDemos
{
    public static void Swap<T>(ref T a, ref T b) => (a, b) = (b, a);

    public static void Demo()
    {
        // Runtime Reification: exact type argument stays alive at runtime!
        var intListType = typeof(List<int>).GetGenericArguments()[0];
        Console.WriteLine($"Reified type: {intListType.FullName}"); // System.Int32

        // Type Inference on generic methods
        int x = 1, y = 2;
        Swap(ref x, ref y);
        Console.WriteLine($"Swapped: x={x}, y={y}"); // x=2, y=1

        // Covariance (out T): Derived -> Base safely
        IEnumerable<Espresso> shots = [new Espresso { Name = "Double", Shots = 2 }];
        IEnumerable<Drink> drinks = shots;
        Console.WriteLine($"First drink: {drinks.First().Name}");

        // Contravariance (in T): Base -> Derived safely
        Action<object> logAny = obj => Console.WriteLine($"LOG: {obj}");
        Action<string> logText = logAny;
        logText("Hello Generics!");
    }
}

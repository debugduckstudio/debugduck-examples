// Debug Duck: Episode 15 - ASP.NET Core Minimal APIs vs. Controllers, TypedResults, MapGroup & .NET 9 OpenAPI
// Companion reference snippet for ASP.NET Core (.NET 9).
//
// Watch the visual explainer on YouTube: https://youtu.be/JB8pH_ggDFA
// Free Visual Sample PDF & resources: https://thedebugduck.com

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Routing;

namespace DebugDuck.Ep15MinimalApis;

public sealed record OrderDto(Guid Id, string Drink, decimal Total);
public sealed record CreateOrderRequest(string Drink, decimal Total);

// Reusable IEndpointFilter for clean validation before the handler executes
public sealed class PositiveTotalFilter : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var req = context.Arguments.OfType<CreateOrderRequest>().FirstOrDefault();
        if (req is not null && req.Total <= 0)
        {
            return TypedResults.ValidationProblem(new Dictionary<string, string[]>
            {
                ["Total"] = ["Order total must be greater than zero."]
            });
        }
        return await next(context);
    }
}

public static class OrderEndpoints
{
    private static readonly Dictionary<Guid, OrderDto> Store = new();

    public static RouteGroupBuilder MapOrderEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/orders").WithTags("Orders");

        group.MapGet("/{id:guid}", GetById);
        group.MapPost("/", CreateOrder).AddEndpointFilter<PositiveTotalFilter>();

        return group;
    }

    // Strongly typed union return: compiler-checked + automatic .NET 9 AddOpenApi() metadata!
    public static Results<Ok<OrderDto>, NotFound> GetById(Guid id)
        => Store.TryGetValue(id, out var order)
            ? TypedResults.Ok(order)
            : TypedResults.NotFound();

    public static Created<OrderDto> CreateOrder(CreateOrderRequest req)
    {
        var created = new OrderDto(Guid.NewGuid(), req.Drink, req.Total);
        Store[created.Id] = created;
        return TypedResults.Created($"/api/orders/{created.Id}", created);
    }
}

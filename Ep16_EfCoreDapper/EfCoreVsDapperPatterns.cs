// Debug Duck: Episode 16 - EF Core 9 Under the Hood vs. Dapper (AsNoTracking, N+1, AsSplitQuery & ExecuteUpdateAsync)
// Companion reference patterns for high-performance .NET 9 data access.
//
// Watch the visual explainer on YouTube: https://youtu.be/U0JeISAdL8w
// Free Visual Sample PDF & resources: https://thedebugduck.com

namespace DebugDuck.Ep16EfCoreDapper;

public sealed record OrderSummaryDto(Guid Id, string CustomerName, decimal Total);

public static class EfCoreVsDapperPatterns
{
    // Pattern 1: Read-only endpoint -> AsNoTracking + DTO projection (zero Change Tracker overhead)
    public const string EfCoreReadQuery = """
        var paidOrders = await db.Orders
            .AsNoTracking()
            .Where(o => o.Status == OrderStatus.Paid)
            .Select(o => new OrderSummaryDto(o.Id, o.Customer.Name, o.Total))
            .ToListAsync(ct);
        """;

    // Pattern 2: Prevent Cartesian Explosion across multiple .Include() collections with AsSplitQuery()
    public const string EfCoreSplitQuery = """
        var orderDetails = await db.Orders
            .AsNoTracking()
            .Include(o => o.LineItems)
            .Include(o => o.Payments)
            .AsSplitQuery()
            .FirstOrDefaultAsync(o => o.Id == orderId, ct);
        """;

    // Pattern 3: EF Core 9 Bulk Update/Delete without loading entities into RAM
    public const string EfCoreBulkDelete = """
        int deleted = await db.ExpiredCarts
            .Where(c => c.ExpiresAtUtc < DateTime.UtcNow)
            .ExecuteDeleteAsync(ct);
        """;

    // Pattern 4: Drop down to Dapper for complex SQL reporting / window functions
    public const string DapperReportingQuery = """
        const string sql = '''
            SELECT o.Id, c.Name AS CustomerName, o.Total
            FROM Orders o
            JOIN Customers c ON c.Id = o.CustomerId
            WHERE o.CreatedAtUtc >= @SinceUtc
            ORDER BY o.Total DESC
            LIMIT 50;
            ''';
        var topOrders = await dbConnection.QueryAsync<OrderSummaryDto>(sql, new { SinceUtc = since });
        """;
  }

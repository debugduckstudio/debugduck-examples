// Episode 04: SOLID Principles in Real C# Systems
// Watch: https://youtu.be/qAu8wT2AyDk

// S & O: Plug-in discount rules without editing core calculator
public interface IDiscountRule
{
    decimal Apply(decimal total);
}

public class VipDiscount : IDiscountRule
{
    public decimal Apply(decimal total) => total * 0.85m;
}

public class HolidayDiscount : IDiscountRule
{
    public decimal Apply(decimal total) => total * 0.75m;
}

// L: Split by real capability so GiftVoucher never throws NotSupportedException on Refund()!
public interface IChargeable { void Charge(decimal amount); }
public interface IRefundable { void Refund(decimal amount); }

public class CardPayment : IChargeable, IRefundable
{
    public void Charge(decimal amount) => Console.WriteLine($"Charged €{amount}");
    public void Refund(decimal amount) => Console.WriteLine($"Refunded €{amount}");
}

public class GiftVoucher : IChargeable
{
    public void Charge(decimal amount) => Console.WriteLine($"Redeemed €{amount} voucher");
}

// Real .NET LSP Fix: prefer IReadOnlyList<T> over IList<T> when reading only!
public static class ListPrinter
{
    public static void Print(IReadOnlyList<string> items)
    {
        foreach (var item in items) Console.WriteLine(item);
    }
}

// I: Lean role-based interfaces (zero fake NotImplementedException stubs!)
public interface ICsvExporter { void ExportCsv(); }
public interface IInvoicePdfPrinter { void RenderPdf(); }
public interface IInvoiceEmailer { void SendEmail(); }

public class CsvExporter : ICsvExporter
{
    public void ExportCsv() => Console.WriteLine("CSV exported cleanly!");
}

// D: Wall socket abstraction -> 2ms unit tests with FakeInvoiceRepo!
public interface IInvoiceRepository { decimal GetTotal(int id); }

public class FakeInvoiceRepo : IInvoiceRepository
{
    public decimal GetTotal(int id) => 42.00m;
}

public class InvoiceCoordinator(IInvoiceRepository repo)
{
    public decimal CalculateOrderTotal(int id) => repo.GetTotal(id);
}

// Debug Duck: Episode 12 - .NET Garbage Collection (Gen 0/1/2, LOH) & IDisposable Explained Visually
// Companion runnable examples: ArrayPool<T> avoiding LOH fragmentation, IDisposable, and IAsyncDisposable.
//
// Watch the visual explainer on YouTube: https://youtu.be/u5F0gRA9Pvk
// Free Visual Sample PDF & resources: https://thedebugduck.com

using System.Buffers;

namespace DebugDuck.Ep12GcLohDisposable;

public sealed class ReceiptPrinterStream : IDisposable, IAsyncDisposable
{
    private readonly MemoryStream _buffer = new();
    private bool _disposed;

    public void WriteLine(string text)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        var bytes = System.Text.Encoding.UTF8.GetBytes(text + "\n");
        _buffer.Write(bytes);
    }

    public void Dispose()
    {
        if (_disposed) return;
        _buffer.Dispose();
        _disposed = true;
        Console.WriteLine("  [IDisposable] Unmanaged/stream resources released deterministically.");
    }

    public async ValueTask DisposeAsync()
    {
        if (_disposed) return;
        await _buffer.DisposeAsync();
        _disposed = true;
        Console.WriteLine("  [IAsyncDisposable] Async stream flushed & disposed cleanly.");
    }
}

public static class GcAndDisposableDemos
{
    public static async Task RunAllAsync()
    {
        Console.WriteLine("=== Debug Duck Ep 12: .NET GC (Gen 0/1/2, LOH) & IDisposable ===\n");
        AvoidLohWithArrayPoolDemo();
        await DeterministicDisposeDemoAsync();
    }

    // Objects >= 85,000 bytes go straight to the Large Object Heap (LOH).
    // Rent & return buffers via ArrayPool<T>.Shared to avoid Gen 2 / LOH spikes!
    public static void AvoidLohWithArrayPoolDemo()
    {
        Console.WriteLine("--- 1. Avoiding LOH Spikes with ArrayPool<byte>.Shared ---");
        byte[] rented = ArrayPool<byte>.Shared.Rent(100_000);
        try
        {
            Span<byte> slice = rented.AsSpan(0, 100_000);
            slice.Fill(42);
            Console.WriteLine($"  Processed {slice.Length:N0} bytes with ZERO LOH allocation.");
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(rented, clearArray: true);
        }
        Console.WriteLine();
    }

    public static async Task DeterministicDisposeDemoAsync()
    {
        Console.WriteLine("--- 2. Deterministic Cleanup with await using ---");
        await using var printer = new ReceiptPrinterStream();
        printer.WriteLine("Order #1201 - Oat Latte - $5.50");
    }
}

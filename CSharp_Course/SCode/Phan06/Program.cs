class Program
{
    static void SleepBlocking()
    {
        Console.WriteLine($"[Thread {Thread.CurrentThread.ManagedThreadId}] Blocking 3s...");
        Thread.Sleep(3000);
        Console.WriteLine($"[Thread {Thread.CurrentThread.ManagedThreadId}] Done blocking.");
    }

    static async Task SleepNonBlockingAsync()
    {
        Console.WriteLine($"[Thread {Thread.CurrentThread.ManagedThreadId}] Non-blocking 3s...");
        // Giải phóng thread hiện tại ở đây
        await Task.Delay(3000);
        // Khi quay lại, có thể là một Thread ID khác (hoặc cũ) tùy vào hệ thống quản lý
        Console.WriteLine($"[Thread {Thread.CurrentThread.ManagedThreadId}] Done non-blocking.");
    }

    static async Task Main(string[] args)
    {
        Console.WriteLine("--- TEST BLOCKING ---");
        SleepBlocking();

        Console.WriteLine("\n--- TEST NON-BLOCKING ---");
        await SleepNonBlockingAsync();

        Console.WriteLine("\n--- KẾT THÚC ---");
        Console.ReadKey();
    }
}
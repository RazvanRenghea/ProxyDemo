using System.Diagnostics;

namespace SimpleProxyDemo;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== BEFORE (no proxy) ===");
        Before_NoProxy();

        Console.WriteLine();
        Console.WriteLine("=== AFTER (with proxy) ===");
        After_WithProxy();

        Console.WriteLine();
        Console.WriteLine("Done.");
    }

    static void Before_NoProxy()
    {
        var sw = Stopwatch.StartNew();

        Console.WriteLine("[Client] Creating RealService immediately...");
        IService service = new RealService(creationDelayMs: 600);

        Console.WriteLine("[Client] Calling DoWork() twice...");
        service.DoWork();
        service.DoWork();

        sw.Stop();
        Console.WriteLine($"[BEFORE] Total time: {sw.ElapsedMilliseconds} ms");
    }

    static void After_WithProxy()
    {
        var sw = Stopwatch.StartNew();

        Console.WriteLine("[Client] Creating Proxy (no heavy object yet)...");
        IService service = new ServiceProxy(creationDelayMs: 600);

        Console.WriteLine("[Client] Calling DoWork() twice...");
        service.DoWork(); 
        service.DoWork(); 

        sw.Stop();
        Console.WriteLine($"[AFTER]  Total time: {sw.ElapsedMilliseconds} ms");
    }
}

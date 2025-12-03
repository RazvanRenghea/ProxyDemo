using System.Threading;

namespace SimpleProxyDemo;

public class RealService : IService
{
    private readonly int _creationDelayMs;

    public RealService(int creationDelayMs = 500)
    {
        _creationDelayMs = creationDelayMs;
        Console.WriteLine("[RealService] Creating expensive object...");
        Thread.Sleep(_creationDelayMs);
    }

    public void DoWork()
    {
        Console.WriteLine("[RealService] Doing the work.");
    }
}

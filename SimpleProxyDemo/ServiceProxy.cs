namespace SimpleProxyDemo;

/// <summary>
/// Virtual Proxy
/// </summary>
public class ServiceProxy : IService
{
    private RealService? _real;
    private readonly int _creationDelayMs;

    public ServiceProxy(int creationDelayMs = 500)
    {
        _creationDelayMs = creationDelayMs;
    }

    public void DoWork()
    {
        if (_real is null)
        {
            Console.WriteLine("[Proxy] Lazy-create RealService now.");
            _real = new RealService(_creationDelayMs);
        }

        _real.DoWork();
    }
}

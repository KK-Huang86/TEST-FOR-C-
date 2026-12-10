namespace DiPractice.Services;

// Contract: what the store can do. Consumers depend on this, not on the concrete class.
public interface IReadingStore
{
    Guid InstanceId { get; }
    void Add(int heartRate);
    IReadOnlyList<int> GetAll();
}

// Implementation. Registered as Singleton: one shared copy for the whole app.
public class ReadingStore : IReadingStore
{
    private readonly List<int> _readings = new();
    private readonly object _lock = new();

    public Guid InstanceId { get; } = Guid.NewGuid();

    public void Add(int heartRate)
    {
        lock (_lock) _readings.Add(heartRate);
    }

    public IReadOnlyList<int> GetAll()
    {
        lock (_lock) return _readings.ToList();
    }
}

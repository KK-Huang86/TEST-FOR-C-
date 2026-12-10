namespace DiPractice.Services;

// Hosted service: started automatically by the framework, like DataProcessingJob in the gateway.
// Pretends to be a device sending a heart-rate reading every 2 seconds.
public class FakeDeviceService : BackgroundService
{
    private readonly IReadingStore _store;
    private readonly ILogger<FakeDeviceService> _logger;

    public FakeDeviceService(IReadingStore store, ILogger<FakeDeviceService> logger)
    {
        _store = store;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var heartRate = Random.Shared.Next(60, 100);
            _store.Add(heartRate);
            _logger.LogInformation("Device sent {HeartRate}, store {StoreId}", heartRate, _store.InstanceId);
            await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);
        }
    }
}

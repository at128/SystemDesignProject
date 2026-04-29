using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace ServerMonitoringDemo.Services;

public class StatisticsCollectorService : BackgroundService
{
    private readonly ISystemMetricsProvider _metricsProvider;
    private readonly IStatisticsPublisher _publisher;
    private readonly ServerStatisticsConfig _config;

    public StatisticsCollectorService(
        ISystemMetricsProvider metricsProvider,
        IStatisticsPublisher publisher,
        IOptions<ServerStatisticsConfig> configOptions)
    {
        _metricsProvider = metricsProvider;
        _publisher = publisher;
        _config = configOptions.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        Console.WriteLine("StatisticsCollectorService started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            var stats = _metricsProvider.GetCurrentMetrics();
            string topic = $"ServerStatistics.{_config.ServerIdentifier}";

            await _publisher.PublishAsync(topic, stats);

            Console.WriteLine($"[Sent] Topic={topic}, CPU={stats.CpuUsage:F2}%, RAM={stats.MemoryUsage:F2} MB");

            try
            {
                await Task.Delay(
                    TimeSpan.FromSeconds(_config.SamplingIntervalSeconds),
                    stoppingToken);
            }
            catch (TaskCanceledException)
            {
                // Service is stopping
                break;
            }
        }

        Console.WriteLine("StatisticsCollectorService stopping.");
    }
}

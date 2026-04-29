using System.Diagnostics;

namespace ServerMonitoringDemo.Services;

public class SystemDiagnosticsMetricsProvider : ISystemMetricsProvider
{
    private readonly Process _currentProcess;
    private readonly Random _random = new();

    public SystemDiagnosticsMetricsProvider()
    {
        _currentProcess = Process.GetCurrentProcess();
    }

    public ServerStatistics GetCurrentMetrics()
    {
        double usedMemoryMb = _currentProcess.WorkingSet64 / (1024.0 * 1024.0);

        // Simulated available memory for demo purposes
        double availableMemoryMb = 1024;

        // Simulated CPU usage for demo purposes
        double cpuUsagePercent = _random.NextDouble() * 100;

        return new ServerStatistics
        {
            MemoryUsage = usedMemoryMb,
            AvailableMemory = availableMemoryMb,
            CpuUsage = cpuUsagePercent,
            Timestamp = DateTime.UtcNow
        };
    }
}

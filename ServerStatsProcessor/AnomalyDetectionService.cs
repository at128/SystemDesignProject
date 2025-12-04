using System.Collections.Concurrent;
using Microsoft.Extensions.Options;
public class AnomalyDetectionService : IAnomalyDetectionService
{
    private readonly AnomalyDetectionConfig _config;

    private readonly ConcurrentDictionary<string, ServerStatistics> _lastByServer = new();

    public AnomalyDetectionService(IOptions<AnomalyDetectionConfig> options)
    {
        _config = options.Value;
    }

    public bool IsAnomalous(ServerStatistics current)
    {

        if (!_lastByServer.TryGetValue(current.ServerIdentifier, out var previous))
        {
            _lastByServer[current.ServerIdentifier] = current;
            return false;
        }

        bool memAnomaly = false;
        bool cpuAnomaly = false;

        // Memory anomaly
        if (previous.MemoryUsage > 0)
        {
            var ratio = current.MemoryUsage / previous.MemoryUsage;
            if (ratio > 1.0 + _config.MemoryUsageAnomalyThresholdPercentage)
            {
                memAnomaly = true;
            }
        }

        // CPU anomaly
        if (previous.CpuUsage > 0)
        {
            var ratio = current.CpuUsage / previous.CpuUsage;
            if (ratio > 1.0 + _config.CpuUsageAnomalyThresholdPercentage)
            {
                cpuAnomaly = true;
            }
        }

        // حدّث آخر قراءة
        _lastByServer[current.ServerIdentifier] = current;

        return memAnomaly || cpuAnomaly;
    }

    public bool IsHighUsage(ServerStatistics current)
    {
        bool highMem = false;
        bool highCpu = false;

        // Memory high usage
        var totalMemory = current.MemoryUsage + current.AvailableMemory;
        if (totalMemory > 0)
        {
            var usedFraction = current.MemoryUsage / totalMemory; // من 0 إلى 1
            if (usedFraction > _config.MemoryUsageHighThresholdPercentage)
            {
                highMem = true;
            }
        }

        // CPU high usage
        var cpuFraction = current.CpuUsage / 100.0; // نحوله من % إلى 0..1
        if (cpuFraction > _config.CpuUsageHighThresholdPercentage)
        {
            highCpu = true;
        }

        return highMem || highCpu;
    }
}

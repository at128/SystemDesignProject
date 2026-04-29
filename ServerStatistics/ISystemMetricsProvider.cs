using System.Runtime.InteropServices.ComTypes;
public interface ISystemMetricsProvider
{
    ServerStatistics GetCurrentMetrics();
}
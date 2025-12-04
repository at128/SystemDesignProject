public interface IAnomalyDetectionService
{
    bool IsAnomalous(ServerStatistics stats);
    bool IsHighUsage(ServerStatistics stats);
}
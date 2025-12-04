public interface IAlertNotifier
{
    Task SendAnomalyAlertAsync(ServerStatistics stats, string alertMessage, CancellationToken cancellationToken = default);
    Task SendHighUsageAlertAsync(ServerStatistics stats, string alertMessage, CancellationToken cancellationToken = default);
}
public interface IStatisticsPublisher
{
    Task PublishAsync(string topic, ServerStatistics stats);
}
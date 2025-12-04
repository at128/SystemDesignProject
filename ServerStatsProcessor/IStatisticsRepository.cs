public interface IStatisticsRepository
{
    Task InsertAsync(ServerStatistics stats, CancellationToken cancellationToken = default);
}
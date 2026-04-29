using System;
using System.Threading;
using System.Threading.Tasks;

public class NoOpStatisticsRepository : IStatisticsRepository
{
    public Task InsertAsync(ServerStatistics stats, CancellationToken cancellationToken = default)
    {
        // حالياً بس نطبع عالكونسول بدل ما نخزّن في Mongo
        Console.WriteLine(
            $"[Repo] (NoOp) Received stats for {stats.ServerIdentifier} at {stats.Timestamp:o} " +
            $"CPU={stats.CpuUsage:F1}%, Mem={stats.MemoryUsage:F1} MB");

        return Task.CompletedTask;
    }
}

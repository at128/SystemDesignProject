public class ConsoleAlertNotifier : IAlertNotifier
{
    public Task SendAnomalyAlertAsync(ServerStatistics stats, string message, CancellationToken cancellationToken = default)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"[ANOMALY] {stats.ServerIdentifier} @ {stats.Timestamp:o}");
        Console.WriteLine($"          {message}");
        Console.ResetColor();
        return Task.CompletedTask;
    }

    public Task SendHighUsageAlertAsync(ServerStatistics stats, string message, CancellationToken cancellationToken = default)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"[HIGH USAGE] {stats.ServerIdentifier} @ {stats.Timestamp:o}");
        Console.WriteLine($"             {message}");
        Console.ResetColor();
        return Task.CompletedTask;
    }
}

using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.Options;

namespace ServerStatsProcessor.Services;

public class SignalRAlertNotifier : IAlertNotifier, IAsyncDisposable
{
    private readonly SignalRConfig _config;
    private readonly HubConnection _connection;
    private bool _started;

    public SignalRAlertNotifier(IOptions<SignalRConfig> options)
    {
        _config = options.Value;

        _connection = new HubConnectionBuilder()
            .WithUrl(_config.SignalRUrl)
            .WithAutomaticReconnect()
            .Build();
    }

    private async Task EnsureStartedAsync(CancellationToken cancellationToken)
    {
        if (_started)
            return;

        await _connection.StartAsync(cancellationToken);
        _started = true;
    }

    public async Task SendAnomalyAlertAsync(ServerStatistics stats, string message, CancellationToken cancellationToken = default)
    {
        await EnsureStartedAsync(cancellationToken);

        var alert = new AlertMessage
        {
            Type = "Anomaly",
            ServerIdentifier = stats.ServerIdentifier,
            CpuUsage = stats.CpuUsage,
            MemoryUsage = stats.MemoryUsage,
            Timestamp = stats.Timestamp,
            Message = message
        };


        await _connection.InvokeAsync("ReceiveAlert", alert, cancellationToken);
    }

    public async Task SendHighUsageAlertAsync(ServerStatistics stats, string message, CancellationToken cancellationToken = default)
    {
        await EnsureStartedAsync(cancellationToken);

        var alert = new AlertMessage
        {
            Type = "HighUsage",
            ServerIdentifier = stats.ServerIdentifier,
            CpuUsage = stats.CpuUsage,
            MemoryUsage = stats.MemoryUsage,
            Timestamp = stats.Timestamp,
            Message = message
        };

        await _connection.InvokeAsync("ReceiveAlert", alert, cancellationToken);
    }

    public async ValueTask DisposeAsync()
    {
        if (_started)
        {
            await _connection.StopAsync();
        }

        await _connection.DisposeAsync();
    }
}

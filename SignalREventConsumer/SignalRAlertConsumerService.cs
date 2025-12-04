using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;


public class SignalRAlertConsumerService : BackgroundService
{
    private readonly SignalRConfig _config;
    private HubConnection? _connection;

    public SignalRAlertConsumerService(IOptions<SignalRConfig> options)
    {
        _config = options.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        Console.WriteLine($"[SignalRConsumer] Using SignalR URL: {_config.SignalRUrl}");

        // 1) نبني الـ connection
        _connection = new HubConnectionBuilder()
            .WithUrl(_config.SignalRUrl)
            .WithAutomaticReconnect()
            .Build();

        // 2) نسمع للإيفنت اللي الـ Hub بيبثه (لازم يطابق Clients.All.SendAsync("AlertReceived", alert))
        _connection.On<AlertMessage>("AlertReceived", alert =>
        {
            PrintAlert(alert);
        });

        // شوية logging لحالات الاتصال
        _connection.Reconnecting += error =>
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"[SignalRConsumer] Reconnecting... Reason: {error?.Message}");
            Console.ResetColor();
            return Task.CompletedTask;
        };

        _connection.Reconnected += connectionId =>
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[SignalRConsumer] Reconnected. ConnectionId = {connectionId}");
            Console.ResetColor();
            return Task.CompletedTask;
        };

        _connection.Closed += async error =>
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[SignalRConsumer] Connection closed: {error?.Message}");
            Console.ResetColor();

            // ننتظر شوي قبل ما نحاول نرجع
            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        };

        // 3) نحاول الاتصال ونكرر إذا فشل
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                Console.WriteLine("[SignalRConsumer] Connecting to hub...");
                await _connection.StartAsync(stoppingToken);
                Console.WriteLine("[SignalRConsumer] Connected. Waiting for alerts...");
                break;
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[SignalRConsumer] Failed to connect: {ex.Message}");
                Console.ResetColor();

                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }

        // نخلي الخدمة عايشة لحد ما الـ token يُلغى
        try
        {
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        catch (TaskCanceledException)
        {
            // طبيعي لما التطبيق يوقف
        }
    }

    private static void PrintAlert(AlertMessage alert)
    {
        var originalColor = Console.ForegroundColor;

        if (string.Equals(alert.AlertType, "Anomaly", StringComparison.OrdinalIgnoreCase))
            Console.ForegroundColor = ConsoleColor.Yellow;
        else if (string.Equals(alert.AlertType, "HighUsage", StringComparison.OrdinalIgnoreCase))
            Console.ForegroundColor = ConsoleColor.Red;
        else
            Console.ForegroundColor = ConsoleColor.Cyan;

        Console.WriteLine("====================================================");
        Console.WriteLine($"[{alert.AlertType}] {alert.ServerIdentifier} @ {alert.Timestamp:o}");
        Console.WriteLine($"CPU    : {alert.CpuUsage:F2}%");
        Console.WriteLine($"Memory : {alert.MemoryUsage:F2} MB (Available: {alert.AvailableMemory:F2} MB)");
        Console.WriteLine($"Message: {alert.Message}");
        Console.WriteLine("====================================================");

        Console.ForegroundColor = originalColor;
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        if (_connection is not null)
        {
            await _connection.StopAsync(cancellationToken);
            await _connection.DisposeAsync();
        }

        await base.StopAsync(cancellationToken);
    }
}

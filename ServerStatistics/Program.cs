
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ServerMonitoringDemo.Services;

namespace ServerMonitoringDemo;

internal class Program
{
    public static async Task Main(string[] args)
    {
        var host = Host.CreateDefaultBuilder(args)
            .ConfigureAppConfiguration((context, config) =>
            {
                config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            })
            .ConfigureServices((context, services) =>
            {
                IConfiguration configuration = context.Configuration;

                // Bind configs
                services.Configure<ServerStatisticsConfig>(
                    configuration.GetSection("ServerStatisticsConfig"));

                services.Configure<RabbitMqConfig>(
                    configuration.GetSection("RabbitMqConfig"));

                // Services
                services.AddSingleton<ISystemMetricsProvider, SystemDiagnosticsMetricsProvider>();
                services.AddSingleton<IStatisticsPublisher, RabbitMqStatisticsPublisher>();

                // Background service
                services.AddHostedService<StatisticsCollectorService>();
            })
            .Build();

        Console.WriteLine("ServerMonitoringDemo starting...");
        await host.RunAsync();
    }
}

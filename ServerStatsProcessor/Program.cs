using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ServerStatsProcessor.Services;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureAppConfiguration((context, config) =>
    {
        config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
    })
    .ConfigureServices((context, services) =>
    {
        var configuration = context.Configuration;

        // Bind configs
        services.Configure<RabbitMqConfig>(configuration.GetSection("RabbitMqConfig"));
        services.Configure<MongoDbConfig>(configuration.GetSection("MongoDbConfig"));
        services.Configure<AnomalyDetectionConfig>(configuration.GetSection("AnomalyDetectionConfig"));
        services.Configure<SignalRConfig>(configuration.GetSection("SignalRConfig"));

        // Services
        services.AddSingleton<IStatisticsRepository, MongoStatisticsRepository>();
        services.AddSingleton<IAlertNotifier, SignalRAlertNotifier>();
        services.AddSingleton<IAnomalyDetectionService, AnomalyDetectionService>();

        // Hosted service (RabbitMQ consumer)
        services.AddHostedService<RabbitMqStatisticsConsumer>();
    })
    .Build();

Console.WriteLine("ServerStatsProcessor starting...");
await host.RunAsync();

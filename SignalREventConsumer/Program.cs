using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var host = Host.CreateDefaultBuilder(args)
            .ConfigureAppConfiguration((context, config) =>
            {
                config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            })
            .ConfigureServices((context, services) =>
            {
                IConfiguration configuration = context.Configuration;

                // نربط SignalRConfig من appsettings.json
                services.Configure<SignalRConfig>(
                    configuration.GetSection("SignalRConfig"));

                services.AddHostedService<SignalRAlertConsumerService>();
            })
            .Build();

Console.WriteLine("SignalR Event Consumer starting...");
await host.RunAsync();
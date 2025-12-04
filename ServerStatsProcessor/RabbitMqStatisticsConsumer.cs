

using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace ServerStatsProcessor.Services
{
    public class RabbitMqStatisticsConsumer : BackgroundService
    {
        private readonly IAnomalyDetectionService _detector;
        private readonly IStatisticsRepository _repository;
        private readonly IAlertNotifier _notifier;
        private readonly RabbitMqConfig _config;

        private IConnection? _connection;
        private IModel? _channel;

        public RabbitMqStatisticsConsumer(
            IAnomalyDetectionService detector,
            IStatisticsRepository repository,
            IAlertNotifier notifier,
            IOptions<RabbitMqConfig> options)
        {
            _detector   = detector;
            _repository = repository;
            _notifier   = notifier;
            _config     = options.Value;
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var factory = new ConnectionFactory
            {
                HostName = _config.HostName,
                Port     = _config.Port,
                UserName = _config.UserName,
                Password = _config.Password
            };

            _connection = factory.CreateConnection();
            _channel    = _connection.CreateModel();

            // نضمن إن الـ exchange و الـ queue موجودين ومربوطين
            _channel.ExchangeDeclare(
                exchange: _config.ExchangeName,
                type: _config.ExchangeType,
                durable: true,
                autoDelete: false);

            _channel.QueueDeclare(
                queue: _config.QueueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null);

            _channel.QueueBind(
                queue: _config.QueueName,
                exchange: _config.ExchangeName,
                routingKey: _config.RoutingKey);

            var consumer = new EventingBasicConsumer(_channel);

            consumer.Received += async (_, ea) =>
            {
                try
                {
                    var json = Encoding.UTF8.GetString(ea.Body.ToArray());

                    var stats = JsonSerializer.Deserialize<ServerStatistics>(
                        json,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });

                    if (stats is null)
                    {
                        Console.WriteLine("[Consumer] Failed to deserialize message.");
                        _channel.BasicAck(ea.DeliveryTag, multiple: false);
                        return;
                    }

                    // مثال: "ServerStatistics.linux1" → "linux1"
                    stats.ServerIdentifier = ParseServerIdentifier(ea.RoutingKey);

                    // 1) خزّن في MongoDB (أو أي Repo)
                    await _repository.InsertAsync(stats, stoppingToken);

                    // 2) كشف الـ Anomaly
                    if (_detector.IsAnomalous(stats))
                    {
                        await _notifier.SendAnomalyAlertAsync(
                            stats,
                            $"Anomaly detected for {stats.ServerIdentifier}.",
                            stoppingToken);
                    }

                    // 3) كشف الـ High Usage
                    if (_detector.IsHighUsage(stats))
                    {
                        await _notifier.SendHighUsageAlertAsync(
                            stats,
                            $"High usage detected for {stats.ServerIdentifier}.",
                            stoppingToken);
                    }

                    // 4) نعمل ACK
                    _channel.BasicAck(ea.DeliveryTag, multiple: false);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Consumer] Error while processing message: {ex.Message}");
                    // حالياً عشان ما ندخل في loop، نعمل Ack حتى لو صار خطأ
                    _channel!.BasicAck(ea.DeliveryTag, multiple: false);
                }
            };

            _channel.BasicConsume(
                queue: _config.QueueName,
                autoAck: false,
                consumer: consumer);

            Console.WriteLine(
                $"[Consumer] Listening on queue '{_config.QueueName}' with routing key '{_config.RoutingKey}'.");

            // نخلي الـ BackgroundService عايش لحد ما يتلغى الـ token
            return Task.Delay(Timeout.Infinite, stoppingToken);
        }

        private static string ParseServerIdentifier(string routingKey)
        {
            if (string.IsNullOrWhiteSpace(routingKey))
                return "unknown";

            var parts = routingKey.Split('.', StringSplitOptions.RemoveEmptyEntries);
            return parts.Length >= 2 ? parts[1] : routingKey;
        }

        public override void Dispose()
        {
            _channel?.Close();
            _channel?.Dispose();
            _connection?.Close();
            _connection?.Dispose();
            base.Dispose();
        }
    }
}

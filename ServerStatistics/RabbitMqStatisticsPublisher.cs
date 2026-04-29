using System;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

public class RabbitMqStatisticsPublisher : IStatisticsPublisher, IDisposable
{
    private readonly IConnection _connection;
    private readonly IModel _channel;
    private readonly IOptions<RabbitMqConfig> _config;

    public RabbitMqStatisticsPublisher(IOptions<RabbitMqConfig> config)
    {
        _config = config;

        var factory = new ConnectionFactory
        {
            HostName = _config.Value.HostName,
            Port     = _config.Value.Port,
            UserName = _config.Value.UserName,
            Password = _config.Value.Password
        };

        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();


        _channel.ExchangeDeclare(
            exchange: _config.Value.ExchangeName,
            type: _config.Value.ExchangeType,
            durable: true,
            autoDelete: false);
    }

    public Task PublishAsync(string topic, ServerStatistics statistics)
    {
        var json = JsonSerializer.Serialize(statistics);
        var body = Encoding.UTF8.GetBytes(json);

        var props = _channel.CreateBasicProperties();
        props.ContentType = "application/json";
        props.DeliveryMode = 2; // Persistent

        _channel.BasicPublish(
            exchange: _config.Value.ExchangeName,
            routingKey: topic,         
            basicProperties: props,
            body: body);

        return Task.CompletedTask;
    }

    public void Dispose()
    {
        _channel?.Close();
        _channel?.Dispose();
        _connection?.Close();
        _connection?.Dispose();
    }

}

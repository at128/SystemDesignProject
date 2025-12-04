public class RabbitMqConfig
{
    public string HostName { get; set; } = "localhost";
    public int Port { get; set; } = 5672;
    public string UserName { get; set; } = "guest";
    public string Password { get; set; } = "guest";
    public string ExchangeName { get; set; } = "server_stats";
    public string ExchangeType { get; set; } = "topic";
    public string QueueName { get; set; } = "server_stats_processor";
    public string RoutingKey { get; set; } = "ServerStatistics.*";
}
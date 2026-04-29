public class AlertMessage
{
    public string Type { get; set; } = "";
    public string ServerIdentifier { get; set; } = "";
    public double CpuUsage { get; set; }
    public double MemoryUsage { get; set; }
    public DateTime Timestamp { get; set; }
    public string Message { get; set; } = "";
}

public class AlertMessage
{
    public string AlertType { get; set; } = "";          // "Anomaly" / "HighUsage"
    public string ServerIdentifier { get; set; } = "unknown";

    public double MemoryUsage { get; set; }
    public double AvailableMemory { get; set; }
    public double CpuUsage { get; set; }

    public DateTime Timestamp { get; set; }

    public string Message { get; set; } = "";
}
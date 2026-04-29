public class ServerStatistics
{
    public double MemoryUsage { get; set; } //in MB
    public double AvailableMemory { get; set; } //in MB
    public double CpuUsage { get; set; } //in percentage
    public DateTime Timestamp { get; set; }
}
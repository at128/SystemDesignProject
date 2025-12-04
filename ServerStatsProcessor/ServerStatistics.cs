public class ServerStatistics
{
    public string ServerIdentifier { get; set; } = "unknown";
    public double MemoryUsage { get; set; }       // MB
    public double AvailableMemory { get; set; }   // MB
    public double CpuUsage { get; set; }          // 0..100
    public DateTime Timestamp { get; set; }
}
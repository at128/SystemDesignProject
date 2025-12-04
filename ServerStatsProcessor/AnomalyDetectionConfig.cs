public class AnomalyDetectionConfig
{
    public double MemoryUsageAnomalyThresholdPercentage { get; set; } = .4; 
    public double CpuUsageAnomalyThresholdPercentage { get; set; } = .5;
    public double MemoryUsageHighThresholdPercentage { get; set; } = .8;
    public double CpuUsageHighThresholdPercentage { get; set; } = .9;
}
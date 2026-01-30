namespace HardwareMonitor.Models;

/// <summary>
/// Immutable snapshot of all hardware metrics at a point in time
/// </summary>
public class MetricSnapshot
{
    public DateTime Timestamp { get; init; } = DateTime.Now;
    
    // CPU Metrics
    public float? CpuUsage { get; init; }
    public float? CpuPackageTemp { get; init; }
    public float? CpuPower { get; init; }
    public float? CpuClock { get; init; }
    public IReadOnlyList<float?> CpuCoreTemps { get; init; } = Array.Empty<float?>();
    public IReadOnlyList<float?> CpuCoreClocks { get; init; } = Array.Empty<float?>();
    
    // RAM Metrics
    public float? RamUsedGb { get; init; }
    public float? RamTotalGb { get; init; }
    public float? RamUsagePercent => RamTotalGb > 0 ? (RamUsedGb / RamTotalGb) * 100 : null;
    
    // GPU Metrics
    public string? GpuName { get; init; }
    public float? GpuUsage { get; init; }
    public float? GpuTemp { get; init; }
    public float? GpuCoreClock { get; init; }
    public float? GpuMemoryClock { get; init; }
    public float? GpuVramUsedGb { get; init; }
    public float? GpuVramTotalGb { get; init; }
    public float? GpuPower { get; init; }
    public float? GpuFanSpeed { get; init; }
    
    // Disk Metrics
    public float? DiskReadMbps { get; init; }
    public float? DiskWriteMbps { get; init; }
    
    // Network Metrics
    public float? NetworkUploadMbps { get; init; }
    public float? NetworkDownloadMbps { get; init; }
    
    /// <summary>
    /// Converts snapshot to a list of MetricItems for UI binding
    /// </summary>
    public List<MetricItem> ToMetricItems()
    {
        var items = new List<MetricItem>();
        int order = 0;
        
        // CPU
        items.Add(new MetricItem { Id = "cpu_usage", Category = "CPU", Name = "CPU Usage", Value = CpuUsage, Unit = "%", DisplayOrder = order++ });
        items.Add(new MetricItem { Id = "cpu_temp", Category = "CPU", Name = "CPU Temp", Value = CpuPackageTemp, Unit = "°C", DisplayOrder = order++ });
        items.Add(new MetricItem { Id = "cpu_clock", Category = "CPU", Name = "CPU Clock", Value = CpuClock, Unit = "MHz", DisplayOrder = order++ });
        items.Add(new MetricItem { Id = "cpu_power", Category = "CPU", Name = "CPU Power", Value = CpuPower, Unit = "W", DisplayOrder = order++ });
        
        // RAM
        items.Add(new MetricItem { Id = "ram_used", Category = "RAM", Name = "RAM Used", Value = RamUsedGb, Unit = "GB", DisplayOrder = order++ });
        items.Add(new MetricItem { Id = "ram_percent", Category = "RAM", Name = "RAM Usage", Value = RamUsagePercent, Unit = "%", DisplayOrder = order++ });
        
        // GPU
        items.Add(new MetricItem { Id = "gpu_usage", Category = "GPU", Name = "GPU Usage", Value = GpuUsage, Unit = "%", DisplayOrder = order++ });
        items.Add(new MetricItem { Id = "gpu_temp", Category = "GPU", Name = "GPU Temp", Value = GpuTemp, Unit = "°C", DisplayOrder = order++ });
        items.Add(new MetricItem { Id = "gpu_clock", Category = "GPU", Name = "GPU Clock", Value = GpuCoreClock, Unit = "MHz", DisplayOrder = order++ });
        items.Add(new MetricItem { Id = "gpu_vram_used", Category = "GPU", Name = "VRAM Used", Value = GpuVramUsedGb, Unit = "GB", DisplayOrder = order++ });
        items.Add(new MetricItem { Id = "gpu_power", Category = "GPU", Name = "GPU Power", Value = GpuPower, Unit = "W", DisplayOrder = order++ });
        items.Add(new MetricItem { Id = "gpu_fan", Category = "GPU", Name = "GPU Fan", Value = GpuFanSpeed, Unit = "%", DisplayOrder = order++ });
        
        // Disk
        items.Add(new MetricItem { Id = "disk_read", Category = "Disk", Name = "Disk Read", Value = DiskReadMbps, Unit = "MB/s", DisplayOrder = order++ });
        items.Add(new MetricItem { Id = "disk_write", Category = "Disk", Name = "Disk Write", Value = DiskWriteMbps, Unit = "MB/s", DisplayOrder = order++ });
        
        // Network
        items.Add(new MetricItem { Id = "net_up", Category = "Network", Name = "Net Up", Value = NetworkUploadMbps, Unit = "Mbps", DisplayOrder = order++ });
        items.Add(new MetricItem { Id = "net_down", Category = "Network", Name = "Net Down", Value = NetworkDownloadMbps, Unit = "Mbps", DisplayOrder = order++ });
        
        return items;
    }
}

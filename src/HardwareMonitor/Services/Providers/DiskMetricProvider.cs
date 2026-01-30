using System.Diagnostics;

namespace HardwareMonitor.Services.Providers;

/// <summary>
/// Disk metrics provider using Performance Counters
/// </summary>
public class DiskMetricProvider : IMetricProvider
{
    private PerformanceCounter? _readCounter;
    private PerformanceCounter? _writeCounter;
    
    public string Name => "Disk";
    public bool IsAvailable { get; private set; }
    public string? LastError { get; private set; }
    
    public bool Initialize()
    {
        try
        {
            // Use total for all disks
            _readCounter = new PerformanceCounter("PhysicalDisk", "Disk Read Bytes/sec", "_Total");
            _writeCounter = new PerformanceCounter("PhysicalDisk", "Disk Write Bytes/sec", "_Total");
            
            // Warm up counters
            _readCounter.NextValue();
            _writeCounter.NextValue();
            
            IsAvailable = true;
            return true;
        }
        catch (Exception ex)
        {
            LastError = ex.Message;
            IsAvailable = false;
            return false;
        }
    }
    
    public Dictionary<string, float?> GetMetrics()
    {
        var metrics = new Dictionary<string, float?>();
        
        if (!IsAvailable) return metrics;
        
        try
        {
            // Convert bytes/sec to MB/s
            float readBytes = _readCounter?.NextValue() ?? 0;
            float writeBytes = _writeCounter?.NextValue() ?? 0;
            
            metrics["disk_read"] = readBytes / (1024f * 1024f);
            metrics["disk_write"] = writeBytes / (1024f * 1024f);
        }
        catch (Exception ex)
        {
            LastError = ex.Message;
        }
        
        return metrics;
    }
    
    public void Dispose()
    {
        _readCounter?.Dispose();
        _writeCounter?.Dispose();
    }
}

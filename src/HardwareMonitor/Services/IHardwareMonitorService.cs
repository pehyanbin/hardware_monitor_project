using HardwareMonitor.Models;

namespace HardwareMonitor.Services;

/// <summary>
/// Interface for the main hardware monitoring service
/// </summary>
public interface IHardwareMonitorService : IDisposable
{
    /// <summary>
    /// Current snapshot of all hardware metrics (thread-safe read)
    /// </summary>
    MetricSnapshot CurrentSnapshot { get; }
    
    /// <summary>
    /// Event fired when a new snapshot is available
    /// </summary>
    event Action<MetricSnapshot>? SnapshotUpdated;
    
    /// <summary>
    /// Indicates if the service is currently running
    /// </summary>
    bool IsRunning { get; }
    
    /// <summary>
    /// Starts the monitoring loop with the specified refresh rate
    /// </summary>
    void Start(int refreshRateMs = 500);
    
    /// <summary>
    /// Stops the monitoring loop
    /// </summary>
    void Stop();
    
    /// <summary>
    /// Changes the refresh rate while running
    /// </summary>
    void SetRefreshRate(int refreshRateMs);
    
    /// <summary>
    /// Gets diagnostic information about provider status
    /// </summary>
    IReadOnlyDictionary<string, bool> GetProviderStatus();
}

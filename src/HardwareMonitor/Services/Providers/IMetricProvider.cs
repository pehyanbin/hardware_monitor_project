namespace HardwareMonitor.Services.Providers;

/// <summary>
/// Interface for individual metric providers (CPU, GPU, RAM, etc.)
/// </summary>
public interface IMetricProvider : IDisposable
{
    /// <summary>
    /// Display name of the provider
    /// </summary>
    string Name { get; }
    
    /// <summary>
    /// Indicates if the provider is available and functioning
    /// </summary>
    bool IsAvailable { get; }
    
    /// <summary>
    /// Last error message if provider failed
    /// </summary>
    string? LastError { get; }
    
    /// <summary>
    /// Initialize the provider
    /// </summary>
    bool Initialize();
    
    /// <summary>
    /// Update and return current metrics
    /// </summary>
    Dictionary<string, float?> GetMetrics();
}

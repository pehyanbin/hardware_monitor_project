using System.Collections.Concurrent;
using HardwareMonitor.Models;
using HardwareMonitor.Services.Providers;
using LibreHardwareMonitor.Hardware;

namespace HardwareMonitor.Services;

/// <summary>
/// Main hardware monitoring service that aggregates all providers
/// </summary>
public class HardwareMonitorService : IHardwareMonitorService
{
    private readonly Computer _computer;
    private readonly List<IMetricProvider> _providers = new();
    private readonly ConcurrentDictionary<string, bool> _providerStatus = new();
    
    private MetricSnapshot _currentSnapshot = new();
    private CancellationTokenSource? _cts;
    private Task? _pollingTask;
    private int _refreshRateMs = 500;
    private readonly object _snapshotLock = new();
    
    public MetricSnapshot CurrentSnapshot
    {
        get
        {
            lock (_snapshotLock)
            {
                return _currentSnapshot;
            }
        }
    }
    
    public event Action<MetricSnapshot>? SnapshotUpdated;
    public bool IsRunning => _pollingTask != null && !_pollingTask.IsCompleted;
    
    public HardwareMonitorService()
    {
        _computer = new Computer
        {
            IsCpuEnabled = true,
            IsGpuEnabled = true,
            IsMemoryEnabled = true,
            IsMotherboardEnabled = false,
            IsStorageEnabled = false, // We use performance counters for disk
            IsNetworkEnabled = false, // We use .NET NetworkInterface
            IsControllerEnabled = false
        };
    }
    
    public void Start(int refreshRateMs = 500)
    {
        if (IsRunning) return;
        
        _refreshRateMs = refreshRateMs;
        
        try
        {
            _computer.Open();
            
            // Initialize providers
            _providers.Clear();
            _providers.Add(new CpuMetricProvider(_computer));
            _providers.Add(new GpuMetricProvider(_computer));
            _providers.Add(new RamMetricProvider(_computer));
            _providers.Add(new DiskMetricProvider());
            _providers.Add(new NetworkMetricProvider());
            
            foreach (var provider in _providers)
            {
                bool success = provider.Initialize();
                _providerStatus[provider.Name] = success;
            }
            
            _cts = new CancellationTokenSource();
            _pollingTask = Task.Run(() => PollingLoop(_cts.Token));
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Failed to start monitoring: {ex.Message}");
        }
    }
    
    public void Stop()
    {
        if (!IsRunning) return;
        
        _cts?.Cancel();
        _pollingTask?.Wait(TimeSpan.FromSeconds(2));
        
        foreach (var provider in _providers)
        {
            provider.Dispose();
        }
        _providers.Clear();
        
        _computer.Close();
        _cts?.Dispose();
        _cts = null;
    }
    
    public void SetRefreshRate(int refreshRateMs)
    {
        _refreshRateMs = Math.Clamp(refreshRateMs, 100, 5000);
    }
    
    public IReadOnlyDictionary<string, bool> GetProviderStatus()
    {
        return _providerStatus;
    }
    
    private async Task PollingLoop(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try
            {
                var allMetrics = new Dictionary<string, float?>();
                
                foreach (var provider in _providers)
                {
                    if (!_providerStatus.GetValueOrDefault(provider.Name, false))
                        continue;
                    
                    try
                    {
                        var metrics = provider.GetMetrics();
                        foreach (var kvp in metrics)
                        {
                            allMetrics[kvp.Key] = kvp.Value;
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Provider {provider.Name} failed: {ex.Message}");
                    }
                }
                
                var snapshot = new MetricSnapshot
                {
                    Timestamp = DateTime.Now,
                    CpuUsage = allMetrics.GetValueOrDefault("cpu_usage"),
                    CpuPackageTemp = allMetrics.GetValueOrDefault("cpu_temp"),
                    CpuPower = allMetrics.GetValueOrDefault("cpu_power"),
                    CpuClock = allMetrics.GetValueOrDefault("cpu_clock"),
                    RamUsedGb = allMetrics.GetValueOrDefault("ram_used"),
                    RamTotalGb = allMetrics.GetValueOrDefault("ram_total"),
                    GpuUsage = allMetrics.GetValueOrDefault("gpu_usage"),
                    GpuTemp = allMetrics.GetValueOrDefault("gpu_temp"),
                    GpuCoreClock = allMetrics.GetValueOrDefault("gpu_clock"),
                    GpuMemoryClock = allMetrics.GetValueOrDefault("gpu_mem_clock"),
                    GpuVramUsedGb = allMetrics.GetValueOrDefault("gpu_vram_used"),
                    GpuVramTotalGb = allMetrics.GetValueOrDefault("gpu_vram_total"),
                    GpuPower = allMetrics.GetValueOrDefault("gpu_power"),
                    GpuFanSpeed = allMetrics.GetValueOrDefault("gpu_fan"),
                    DiskReadMbps = allMetrics.GetValueOrDefault("disk_read"),
                    DiskWriteMbps = allMetrics.GetValueOrDefault("disk_write"),
                    NetworkUploadMbps = allMetrics.GetValueOrDefault("net_up"),
                    NetworkDownloadMbps = allMetrics.GetValueOrDefault("net_down")
                };
                
                lock (_snapshotLock)
                {
                    _currentSnapshot = snapshot;
                }
                
                SnapshotUpdated?.Invoke(snapshot);
                
                await Task.Delay(_refreshRateMs, ct);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Polling error: {ex.Message}");
                await Task.Delay(1000, ct);
            }
        }
    }
    
    public void Dispose()
    {
        Stop();
    }
}

using LibreHardwareMonitor.Hardware;

namespace HardwareMonitor.Services.Providers;

/// <summary>
/// RAM metrics provider using LibreHardwareMonitor
/// </summary>
public class RamMetricProvider : IMetricProvider
{
    private readonly Computer _computer;
    private IHardware? _memory;
    
    public string Name => "RAM";
    public bool IsAvailable => _memory != null;
    public string? LastError { get; private set; }
    
    public RamMetricProvider(Computer computer)
    {
        _computer = computer;
    }
    
    public bool Initialize()
    {
        try
        {
            _memory = _computer.Hardware.FirstOrDefault(h => h.HardwareType == HardwareType.Memory);
            if (_memory == null)
            {
                LastError = "No RAM detected";
                return false;
            }
            return true;
        }
        catch (Exception ex)
        {
            LastError = ex.Message;
            return false;
        }
    }
    
    public Dictionary<string, float?> GetMetrics()
    {
        var metrics = new Dictionary<string, float?>();
        
        if (_memory == null) return metrics;
        
        try
        {
            _memory.Update();
            
            foreach (var sensor in _memory.Sensors)
            {
                switch (sensor.SensorType)
                {
                    case SensorType.Data when sensor.Name.Contains("Memory Used"):
                        metrics["ram_used"] = sensor.Value;
                        break;
                    case SensorType.Data when sensor.Name.Contains("Memory Available"):
                        // We'll calculate total from used + available
                        if (metrics.ContainsKey("ram_used") && sensor.Value.HasValue)
                        {
                            metrics["ram_total"] = metrics["ram_used"] + sensor.Value;
                        }
                        break;
                    case SensorType.Load when sensor.Name.Contains("Memory"):
                        metrics["ram_percent"] = sensor.Value;
                        break;
                }
            }
        }
        catch (Exception ex)
        {
            LastError = ex.Message;
        }
        
        return metrics;
    }
    
    public void Dispose()
    {
        // Computer handles cleanup
    }
}

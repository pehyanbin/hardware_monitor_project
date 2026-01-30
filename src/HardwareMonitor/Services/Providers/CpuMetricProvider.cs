using LibreHardwareMonitor.Hardware;

namespace HardwareMonitor.Services.Providers;

/// <summary>
/// CPU metrics provider using LibreHardwareMonitor
/// </summary>
public class CpuMetricProvider : IMetricProvider
{
    private readonly Computer _computer;
    private IHardware? _cpu;
    
    public string Name => "CPU";
    public bool IsAvailable => _cpu != null;
    public string? LastError { get; private set; }
    
    public CpuMetricProvider(Computer computer)
    {
        _computer = computer;
    }
    
    public bool Initialize()
    {
        try
        {
            _cpu = _computer.Hardware.FirstOrDefault(h => h.HardwareType == HardwareType.Cpu);
            if (_cpu == null)
            {
                LastError = "No CPU detected";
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
        
        if (_cpu == null) return metrics;
        
        try
        {
            _cpu.Update();
            
            foreach (var sensor in _cpu.Sensors)
            {
                switch (sensor.SensorType)
                {
                    case SensorType.Load when sensor.Name.Contains("Total"):
                        metrics["cpu_usage"] = sensor.Value;
                        break;
                    case SensorType.Temperature when sensor.Name.Contains("Package") || sensor.Name.Contains("Core Average"):
                        metrics["cpu_temp"] = sensor.Value;
                        break;
                    case SensorType.Power when sensor.Name.Contains("Package"):
                        metrics["cpu_power"] = sensor.Value;
                        break;
                    case SensorType.Clock when sensor.Name.Contains("Core #1"):
                        // Get first core clock as representative
                        if (!metrics.ContainsKey("cpu_clock"))
                            metrics["cpu_clock"] = sensor.Value;
                        break;
                }
            }
            
            // Also try updating sub-hardware (some CPUs expose cores separately)
            foreach (var subHardware in _cpu.SubHardware)
            {
                subHardware.Update();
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

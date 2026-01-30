using LibreHardwareMonitor.Hardware;

namespace HardwareMonitor.Services.Providers;

/// <summary>
/// GPU metrics provider using LibreHardwareMonitor + NVML fallback
/// </summary>
public class GpuMetricProvider : IMetricProvider
{
    private readonly Computer _computer;
    private IHardware? _gpu;
    private IntPtr _nvmlDevice;
    private bool _useNvml;
    
    public string Name => "GPU";
    public bool IsAvailable => _gpu != null || _useNvml;
    public string? LastError { get; private set; }
    
    public GpuMetricProvider(Computer computer)
    {
        _computer = computer;
    }
    
    public bool Initialize()
    {
        try
        {
            // Try to find GPU in LibreHardwareMonitor
            _gpu = _computer.Hardware.FirstOrDefault(h => 
                h.HardwareType == HardwareType.GpuNvidia || 
                h.HardwareType == HardwareType.GpuAmd ||
                h.HardwareType == HardwareType.GpuIntel);
            
            // Initialize NVML for NVIDIA GPUs
            if (NvmlWrapper.Initialize())
            {
                _nvmlDevice = NvmlWrapper.GetDeviceHandle(0);
                _useNvml = _nvmlDevice != IntPtr.Zero;
            }
            
            if (_gpu == null && !_useNvml)
            {
                LastError = "No GPU detected";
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
        
        // Try NVML first for NVIDIA GPUs (more accurate VRAM reporting)
        if (_useNvml)
        {
            metrics["gpu_usage"] = NvmlWrapper.GetGpuUtilization(_nvmlDevice);
            metrics["gpu_temp"] = NvmlWrapper.GetTemperature(_nvmlDevice);
            metrics["gpu_clock"] = NvmlWrapper.GetCoreClock(_nvmlDevice);
            metrics["gpu_mem_clock"] = NvmlWrapper.GetMemoryClock(_nvmlDevice);
            metrics["gpu_power"] = NvmlWrapper.GetPowerUsage(_nvmlDevice);
            metrics["gpu_fan"] = NvmlWrapper.GetFanSpeed(_nvmlDevice);
            
            var (usedGb, totalGb) = NvmlWrapper.GetMemoryInfo(_nvmlDevice);
            metrics["gpu_vram_used"] = usedGb;
            metrics["gpu_vram_total"] = totalGb;
        }
        
        // Use LibreHardwareMonitor for any missing values or non-NVIDIA GPUs
        if (_gpu != null)
        {
            try
            {
                _gpu.Update();
                
                foreach (var sensor in _gpu.Sensors)
                {
                    switch (sensor.SensorType)
                    {
                        case SensorType.Load when sensor.Name.Contains("GPU Core"):
                            metrics.TryAdd("gpu_usage", sensor.Value);
                            break;
                        case SensorType.Temperature when sensor.Name.Contains("GPU Core"):
                            metrics.TryAdd("gpu_temp", sensor.Value);
                            break;
                        case SensorType.Clock when sensor.Name.Contains("GPU Core"):
                            metrics.TryAdd("gpu_clock", sensor.Value);
                            break;
                        case SensorType.Clock when sensor.Name.Contains("GPU Memory"):
                            metrics.TryAdd("gpu_mem_clock", sensor.Value);
                            break;
                        case SensorType.SmallData when sensor.Name.Contains("GPU Memory Used"):
                            // LibreHardwareMonitor reports in MB, convert to GB
                            metrics.TryAdd("gpu_vram_used", sensor.Value / 1024f);
                            break;
                        case SensorType.SmallData when sensor.Name.Contains("GPU Memory Total"):
                            metrics.TryAdd("gpu_vram_total", sensor.Value / 1024f);
                            break;
                        case SensorType.Power when sensor.Name.Contains("GPU Package") || sensor.Name.Contains("GPU Power"):
                            metrics.TryAdd("gpu_power", sensor.Value);
                            break;
                        case SensorType.Control when sensor.Name.Contains("GPU Fan"):
                            metrics.TryAdd("gpu_fan", sensor.Value);
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
            }
        }
        
        return metrics;
    }
    
    public void Dispose()
    {
        if (_useNvml)
        {
            NvmlWrapper.Shutdown();
        }
    }
}

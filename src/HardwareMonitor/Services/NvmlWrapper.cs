using System.Runtime.InteropServices;

namespace HardwareMonitor.Services;

/// <summary>
/// P/Invoke wrapper for NVIDIA NVML library
/// </summary>
public static class NvmlWrapper
{
    private const string NVML_LIBRARY = "nvml.dll";
    
    private static bool _isInitialized;
    private static bool _isAvailable;
    private static string? _lastError;
    
    public static bool IsAvailable => _isAvailable;
    public static string? LastError => _lastError;
    
    #region NVML Structures
    
    [StructLayout(LayoutKind.Sequential)]
    public struct NvmlMemory
    {
        public ulong Total;
        public ulong Free;
        public ulong Used;
    }
    
    [StructLayout(LayoutKind.Sequential)]
    public struct NvmlUtilization
    {
        public uint Gpu;
        public uint Memory;
    }
    
    #endregion
    
    #region NVML Functions
    
    [DllImport(NVML_LIBRARY, EntryPoint = "nvmlInit_v2")]
    private static extern int NvmlInit();
    
    [DllImport(NVML_LIBRARY, EntryPoint = "nvmlShutdown")]
    private static extern int NvmlShutdown();
    
    [DllImport(NVML_LIBRARY, EntryPoint = "nvmlDeviceGetCount_v2")]
    private static extern int NvmlDeviceGetCount(out uint deviceCount);
    
    [DllImport(NVML_LIBRARY, EntryPoint = "nvmlDeviceGetHandleByIndex_v2")]
    private static extern int NvmlDeviceGetHandleByIndex(uint index, out IntPtr device);
    
    [DllImport(NVML_LIBRARY, EntryPoint = "nvmlDeviceGetName")]
    private static extern int NvmlDeviceGetName(IntPtr device, [MarshalAs(UnmanagedType.LPStr)] System.Text.StringBuilder name, uint length);
    
    [DllImport(NVML_LIBRARY, EntryPoint = "nvmlDeviceGetTemperature")]
    private static extern int NvmlDeviceGetTemperature(IntPtr device, int sensorType, out uint temp);
    
    [DllImport(NVML_LIBRARY, EntryPoint = "nvmlDeviceGetUtilizationRates")]
    private static extern int NvmlDeviceGetUtilizationRates(IntPtr device, out NvmlUtilization utilization);
    
    [DllImport(NVML_LIBRARY, EntryPoint = "nvmlDeviceGetMemoryInfo")]
    private static extern int NvmlDeviceGetMemoryInfo(IntPtr device, out NvmlMemory memory);
    
    [DllImport(NVML_LIBRARY, EntryPoint = "nvmlDeviceGetPowerUsage")]
    private static extern int NvmlDeviceGetPowerUsage(IntPtr device, out uint power);
    
    [DllImport(NVML_LIBRARY, EntryPoint = "nvmlDeviceGetClockInfo")]
    private static extern int NvmlDeviceGetClockInfo(IntPtr device, int clockType, out uint clock);
    
    [DllImport(NVML_LIBRARY, EntryPoint = "nvmlDeviceGetFanSpeed")]
    private static extern int NvmlDeviceGetFanSpeed(IntPtr device, out uint speed);
    
    #endregion
    
    #region Public API
    
    public static bool Initialize()
    {
        if (_isInitialized) return _isAvailable;
        
        try
        {
            int result = NvmlInit();
            _isAvailable = result == 0;
            _isInitialized = true;
            
            if (!_isAvailable)
            {
                _lastError = $"NVML init failed with code: {result}";
            }
        }
        catch (DllNotFoundException)
        {
            _lastError = "NVML library not found (NVIDIA driver not installed)";
            _isAvailable = false;
            _isInitialized = true;
        }
        catch (Exception ex)
        {
            _lastError = $"NVML init exception: {ex.Message}";
            _isAvailable = false;
            _isInitialized = true;
        }
        
        return _isAvailable;
    }
    
    public static void Shutdown()
    {
        if (_isAvailable && _isInitialized)
        {
            try
            {
                NvmlShutdown();
            }
            catch { }
        }
        _isInitialized = false;
        _isAvailable = false;
    }
    
    public static uint GetDeviceCount()
    {
        if (!_isAvailable) return 0;
        
        try
        {
            if (NvmlDeviceGetCount(out uint count) == 0)
                return count;
        }
        catch { }
        return 0;
    }
    
    public static IntPtr GetDeviceHandle(uint index = 0)
    {
        if (!_isAvailable) return IntPtr.Zero;
        
        try
        {
            if (NvmlDeviceGetHandleByIndex(index, out IntPtr device) == 0)
                return device;
        }
        catch { }
        return IntPtr.Zero;
    }
    
    public static string? GetDeviceName(IntPtr device)
    {
        if (device == IntPtr.Zero) return null;
        
        try
        {
            var name = new System.Text.StringBuilder(256);
            if (NvmlDeviceGetName(device, name, 256) == 0)
                return name.ToString();
        }
        catch { }
        return null;
    }
    
    public static float? GetTemperature(IntPtr device)
    {
        if (device == IntPtr.Zero) return null;
        
        try
        {
            // 0 = NVML_TEMPERATURE_GPU
            if (NvmlDeviceGetTemperature(device, 0, out uint temp) == 0)
                return temp;
        }
        catch { }
        return null;
    }
    
    public static float? GetGpuUtilization(IntPtr device)
    {
        if (device == IntPtr.Zero) return null;
        
        try
        {
            if (NvmlDeviceGetUtilizationRates(device, out NvmlUtilization util) == 0)
                return util.Gpu;
        }
        catch { }
        return null;
    }
    
    public static (float? UsedGb, float? TotalGb) GetMemoryInfo(IntPtr device)
    {
        if (device == IntPtr.Zero) return (null, null);
        
        try
        {
            if (NvmlDeviceGetMemoryInfo(device, out NvmlMemory mem) == 0)
            {
                float usedGb = mem.Used / (1024f * 1024f * 1024f);
                float totalGb = mem.Total / (1024f * 1024f * 1024f);
                return (usedGb, totalGb);
            }
        }
        catch { }
        return (null, null);
    }
    
    public static float? GetPowerUsage(IntPtr device)
    {
        if (device == IntPtr.Zero) return null;
        
        try
        {
            // Returns milliwatts
            if (NvmlDeviceGetPowerUsage(device, out uint power) == 0)
                return power / 1000f;
        }
        catch { }
        return null;
    }
    
    public static float? GetCoreClock(IntPtr device)
    {
        if (device == IntPtr.Zero) return null;
        
        try
        {
            // 0 = NVML_CLOCK_GRAPHICS
            if (NvmlDeviceGetClockInfo(device, 0, out uint clock) == 0)
                return clock;
        }
        catch { }
        return null;
    }
    
    public static float? GetMemoryClock(IntPtr device)
    {
        if (device == IntPtr.Zero) return null;
        
        try
        {
            // 1 = NVML_CLOCK_MEM
            if (NvmlDeviceGetClockInfo(device, 1, out uint clock) == 0)
                return clock;
        }
        catch { }
        return null;
    }
    
    public static float? GetFanSpeed(IntPtr device)
    {
        if (device == IntPtr.Zero) return null;
        
        try
        {
            if (NvmlDeviceGetFanSpeed(device, out uint speed) == 0)
                return speed;
        }
        catch { }
        return null;
    }
    
    #endregion
}

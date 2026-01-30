using System.Net.NetworkInformation;

namespace HardwareMonitor.Services.Providers;

/// <summary>
/// Network metrics provider using .NET NetworkInterface
/// </summary>
public class NetworkMetricProvider : IMetricProvider
{
    private NetworkInterface? _activeInterface;
    private long _lastBytesReceived;
    private long _lastBytesSent;
    private DateTime _lastUpdate;
    
    public string Name => "Network";
    public bool IsAvailable => _activeInterface != null;
    public string? LastError { get; private set; }
    
    public bool Initialize()
    {
        try
        {
            // Find the most active network interface
            var interfaces = NetworkInterface.GetAllNetworkInterfaces()
                .Where(n => n.OperationalStatus == OperationalStatus.Up &&
                           n.NetworkInterfaceType != NetworkInterfaceType.Loopback &&
                           n.NetworkInterfaceType != NetworkInterfaceType.Tunnel)
                .ToList();
            
            // Prefer Ethernet or Wi-Fi
            _activeInterface = interfaces.FirstOrDefault(n => 
                n.NetworkInterfaceType == NetworkInterfaceType.Ethernet ||
                n.NetworkInterfaceType == NetworkInterfaceType.Wireless80211) 
                ?? interfaces.FirstOrDefault();
            
            if (_activeInterface == null)
            {
                LastError = "No active network interface found";
                return false;
            }
            
            // Initialize baseline
            var stats = _activeInterface.GetIPv4Statistics();
            _lastBytesReceived = stats.BytesReceived;
            _lastBytesSent = stats.BytesSent;
            _lastUpdate = DateTime.UtcNow;
            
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
        
        if (_activeInterface == null) return metrics;
        
        try
        {
            var stats = _activeInterface.GetIPv4Statistics();
            var now = DateTime.UtcNow;
            var elapsed = (now - _lastUpdate).TotalSeconds;
            
            if (elapsed > 0.1) // Avoid division by very small numbers
            {
                long bytesReceived = stats.BytesReceived - _lastBytesReceived;
                long bytesSent = stats.BytesSent - _lastBytesSent;
                
                // Convert to Mbps (megabits per second)
                metrics["net_down"] = (float)((bytesReceived * 8) / elapsed / 1_000_000);
                metrics["net_up"] = (float)((bytesSent * 8) / elapsed / 1_000_000);
                
                _lastBytesReceived = stats.BytesReceived;
                _lastBytesSent = stats.BytesSent;
                _lastUpdate = now;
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
        // Nothing to dispose
    }
}

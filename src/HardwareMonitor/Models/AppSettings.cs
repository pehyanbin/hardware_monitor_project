using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace HardwareMonitor.Models;

public enum OverlayStyle
{
    SingleLine,
    MultiLine,
    WidgetBlocks
}

/// <summary>
/// Application settings persisted to JSON with INotifyPropertyChanged support
/// </summary>
public class AppSettings : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    
    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
    
    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }
    
    // General Settings
    private bool _startWithWindows = false;
    public bool StartWithWindows 
    { 
        get => _startWithWindows; 
        set => SetProperty(ref _startWithWindows, value); 
    }
    
    private bool _minimizeToTray = true;
    public bool MinimizeToTray 
    { 
        get => _minimizeToTray; 
        set => SetProperty(ref _minimizeToTray, value); 
    }
    
    private bool _startMinimized = false;
    public bool StartMinimized 
    { 
        get => _startMinimized; 
        set => SetProperty(ref _startMinimized, value); 
    }
    
    private int _refreshRateMs = 500;
    public int RefreshRateMs 
    { 
        get => _refreshRateMs; 
        set => SetProperty(ref _refreshRateMs, value); 
    }
    
    // Overlay Settings
    private bool _overlayEnabled = true;
    public bool OverlayEnabled 
    { 
        get => _overlayEnabled; 
        set => SetProperty(ref _overlayEnabled, value); 
    }
    
    private OverlayStyle _overlayStyle = OverlayStyle.MultiLine;
    public OverlayStyle OverlayStyle 
    { 
        get => _overlayStyle; 
        set => SetProperty(ref _overlayStyle, value); 
    }
    
    private double _overlayX = 50;
    public double OverlayX 
    { 
        get => _overlayX; 
        set => SetProperty(ref _overlayX, value); 
    }
    
    private double _overlayY = 50;
    public double OverlayY 
    { 
        get => _overlayY; 
        set => SetProperty(ref _overlayY, value); 
    }
    
    private int _overlayMonitorIndex = 0;
    public int OverlayMonitorIndex 
    { 
        get => _overlayMonitorIndex; 
        set => SetProperty(ref _overlayMonitorIndex, value); 
    }
    
    private double _overlayScale = 1.0;
    public double OverlayScale 
    { 
        get => _overlayScale; 
        set => SetProperty(ref _overlayScale, value); 
    }
    
    private double _overlayOpacity = 0.85;
    public double OverlayOpacity 
    { 
        get => _overlayOpacity; 
        set => SetProperty(ref _overlayOpacity, value); 
    }
    
    private bool _overlayClickThrough = false;
    public bool OverlayClickThrough 
    { 
        get => _overlayClickThrough; 
        set => SetProperty(ref _overlayClickThrough, value); 
    }
    
    // Font Settings
    private string _fontFamily = "Segoe UI";
    public string FontFamily 
    { 
        get => _fontFamily; 
        set => SetProperty(ref _fontFamily, value); 
    }
    
    private double _fontSize = 14;
    public double FontSize 
    { 
        get => _fontSize; 
        set => SetProperty(ref _fontSize, value); 
    }
    
    private string _textColor = "#FFFFFF";
    public string TextColor 
    { 
        get => _textColor; 
        set => SetProperty(ref _textColor, value); 
    }
    
    private string _backgroundColor = "#1E1E1E";
    public string BackgroundColor 
    { 
        get => _backgroundColor; 
        set => SetProperty(ref _backgroundColor, value); 
    }
    
    private string _accentColor = "#00D4FF";
    public string AccentColor 
    { 
        get => _accentColor; 
        set => SetProperty(ref _accentColor, value); 
    }
    
    private double _lineSpacing = 4;
    public double LineSpacing 
    { 
        get => _lineSpacing; 
        set => SetProperty(ref _lineSpacing, value); 
    }
    
    // Hotkeys (stored as key combinations like "Ctrl+Shift+O")
    private string _hotkeyToggleOverlay = "Ctrl+Shift+O";
    public string HotkeyToggleOverlay 
    { 
        get => _hotkeyToggleOverlay; 
        set => SetProperty(ref _hotkeyToggleOverlay, value); 
    }
    
    private string _hotkeyToggleClickThrough = "Ctrl+Shift+C";
    public string HotkeyToggleClickThrough 
    { 
        get => _hotkeyToggleClickThrough; 
        set => SetProperty(ref _hotkeyToggleClickThrough, value); 
    }
    
    private string _hotkeyToggleCompact = "Ctrl+Shift+M";
    public string HotkeyToggleCompact 
    { 
        get => _hotkeyToggleCompact; 
        set => SetProperty(ref _hotkeyToggleCompact, value); 
    }
    
    // Enabled metrics (by ID)
    public List<string> EnabledMetrics { get; set; } = new()
    {
        "cpu_usage", "cpu_temp", "ram_percent", "gpu_usage", "gpu_temp", "gpu_vram_used"
    };
    
    // Metric display order (by ID)
    public List<string> MetricOrder { get; set; } = new()
    {
        "cpu_usage", "cpu_temp", "cpu_clock", "cpu_power",
        "ram_used", "ram_percent",
        "gpu_usage", "gpu_temp", "gpu_clock", "gpu_vram_used", "gpu_power", "gpu_fan",
        "disk_read", "disk_write",
        "net_up", "net_down"
    };
}

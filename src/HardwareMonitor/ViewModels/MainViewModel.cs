using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using HardwareMonitor.Helpers;
using HardwareMonitor.Models;
using HardwareMonitor.Services;

namespace HardwareMonitor.ViewModels;

/// <summary>
/// Main ViewModel coordinating all app functionality
/// </summary>
public class MainViewModel : ViewModelBase, IDisposable
{
    private readonly HardwareMonitorService _monitorService;
    private readonly SettingsService _settingsService;
    private readonly HotkeyManager _hotkeyManager;
    
    // Settings shortcuts
    public AppSettings Settings => _settingsService.Settings;
    
    // Dashboard data
    private MetricSnapshot _currentSnapshot = new();
    public MetricSnapshot CurrentSnapshot
    {
        get => _currentSnapshot;
        set => SetProperty(ref _currentSnapshot, value);
    }
    
    private ObservableCollection<MetricItem> _metricItems = new();
    public ObservableCollection<MetricItem> MetricItems
    {
        get => _metricItems;
        set => SetProperty(ref _metricItems, value);
    }
    
    // Overlay settings
    private ObservableCollection<MetricDisplayItem> _overlayMetrics = new();
    public ObservableCollection<MetricDisplayItem> OverlayMetrics
    {
        get => _overlayMetrics;
        set => SetProperty(ref _overlayMetrics, value);
    }
    
    // Multi-monitor
    private ObservableCollection<MonitorInfo> _monitors = new();
    public ObservableCollection<MonitorInfo> Monitors
    {
        get => _monitors;
        set => SetProperty(ref _monitors, value);
    }
    
    private MonitorInfo? _selectedMonitor;
    public MonitorInfo? SelectedMonitor
    {
        get => _selectedMonitor;
        set
        {
            if (SetProperty(ref _selectedMonitor, value) && value != null)
            {
                Settings.OverlayMonitorIndex = Monitors.IndexOf(value);
                _settingsService.Save();
            }
        }
    }
    
    // Overlay visibility
    private bool _isOverlayVisible = true;
    public bool IsOverlayVisible
    {
        get => _isOverlayVisible;
        set => SetProperty(ref _isOverlayVisible, value);
    }
    
    // Provider status
    private ObservableCollection<ProviderStatusItem> _providerStatus = new();
    public ObservableCollection<ProviderStatusItem> ProviderStatus
    {
        get => _providerStatus;
        set => SetProperty(ref _providerStatus, value);
    }
    
    // Admin status
    private bool _isAdmin;
    public bool IsAdmin
    {
        get => _isAdmin;
        set => SetProperty(ref _isAdmin, value);
    }
    
    // Commands
    public ICommand ToggleOverlayCommand { get; }
    public ICommand ToggleClickThroughCommand { get; }
    public ICommand RefreshMonitorsCommand { get; }
    public ICommand MoveMetricUpCommand { get; }
    public ICommand MoveMetricDownCommand { get; }
    public ICommand RestartAsAdminCommand { get; }
    public ICommand SaveSettingsCommand { get; }
    
    public MainViewModel()
    {
        _settingsService = new SettingsService();
        _settingsService.Load();
        
        _monitorService = new HardwareMonitorService();
        _hotkeyManager = new HotkeyManager();
        
        // Initialize commands
        ToggleOverlayCommand = new RelayCommand(ToggleOverlay);
        ToggleClickThroughCommand = new RelayCommand(ToggleClickThrough);
        RefreshMonitorsCommand = new RelayCommand(RefreshMonitors);
        MoveMetricUpCommand = new RelayCommand(MoveMetricUp);
        MoveMetricDownCommand = new RelayCommand(MoveMetricDown);
        RestartAsAdminCommand = new RelayCommand(RestartAsAdmin);
        SaveSettingsCommand = new RelayCommand(SaveSettings);
        
        // Check admin status
        IsAdmin = new System.Security.Principal.WindowsPrincipal(
            System.Security.Principal.WindowsIdentity.GetCurrent()
        ).IsInRole(System.Security.Principal.WindowsBuiltInRole.Administrator);
        
        // Initialize overlay metrics
        InitializeOverlayMetrics();
        
        // Refresh monitors
        RefreshMonitors();
        
        // Subscribe to updates
        _monitorService.SnapshotUpdated += OnSnapshotUpdated;
    }
    
    public void Initialize(Window mainWindow)
    {
        // Initialize hotkeys
        _hotkeyManager.Initialize(mainWindow);
        RegisterHotkeys();
        
        // Apply startup settings
        if (Settings.StartWithWindows != StartupManager.IsRegistered)
        {
            if (Settings.StartWithWindows)
                StartupManager.Register();
            else
                StartupManager.Unregister();
        }
        
        // Start monitoring
        _monitorService.Start(Settings.RefreshRateMs);
        
        // Update provider status
        UpdateProviderStatus();
    }
    
    private void InitializeOverlayMetrics()
    {
        var allMetrics = new[]
        {
            ("cpu_usage", "CPU", "Usage"),
            ("cpu_temp", "CPU", "Temperature"),
            ("cpu_clock", "CPU", "Clock"),
            ("cpu_power", "CPU", "Power"),
            ("ram_used", "RAM", "Used"),
            ("ram_percent", "RAM", "Usage %"),
            ("gpu_usage", "GPU", "Usage"),
            ("gpu_temp", "GPU", "Temperature"),
            ("gpu_clock", "GPU", "Clock"),
            ("gpu_vram_used", "GPU", "VRAM Used"),
            ("gpu_power", "GPU", "Power"),
            ("gpu_fan", "GPU", "Fan"),
            ("disk_read", "Disk", "Read"),
            ("disk_write", "Disk", "Write"),
            ("net_up", "Network", "Upload"),
            ("net_down", "Network", "Download")
        };
        
        var items = new List<MetricDisplayItem>();
        int order = 0;
        
        foreach (var (id, category, name) in allMetrics)
        {
            var orderIndex = Settings.MetricOrder.IndexOf(id);
            items.Add(new MetricDisplayItem
            {
                Id = id,
                Category = category,
                Name = name,
                IsEnabled = Settings.EnabledMetrics.Contains(id),
                DisplayOrder = orderIndex >= 0 ? orderIndex : order
            });
            order++;
        }
        
        OverlayMetrics = new ObservableCollection<MetricDisplayItem>(
            items.OrderBy(m => m.DisplayOrder));
    }
    
    private void RegisterHotkeys()
    {
        _hotkeyManager.RegisterHotkey(Settings.HotkeyToggleOverlay, () =>
        {
            Application.Current.Dispatcher.Invoke(ToggleOverlay);
        });
        
        _hotkeyManager.RegisterHotkey(Settings.HotkeyToggleClickThrough, () =>
        {
            Application.Current.Dispatcher.Invoke(ToggleClickThrough);
        });
    }
    
    private void OnSnapshotUpdated(MetricSnapshot snapshot)
    {
        Application.Current?.Dispatcher?.Invoke(() =>
        {
            CurrentSnapshot = snapshot;
            
            var items = snapshot.ToMetricItems();
            MetricItems.Clear();
            foreach (var item in items)
            {
                MetricItems.Add(item);
            }
        });
    }
    
    private void UpdateProviderStatus()
    {
        var status = _monitorService.GetProviderStatus();
        ProviderStatus.Clear();
        foreach (var kvp in status)
        {
            ProviderStatus.Add(new ProviderStatusItem
            {
                Name = kvp.Key,
                IsAvailable = kvp.Value
            });
        }
    }
    
    private void ToggleOverlay()
    {
        IsOverlayVisible = !IsOverlayVisible;
        Settings.OverlayEnabled = IsOverlayVisible;
        _settingsService.Save();
    }
    
    private void ToggleClickThrough()
    {
        Settings.OverlayClickThrough = !Settings.OverlayClickThrough;
        _settingsService.Save();
    }
    
    private void RefreshMonitors()
    {
        var monitors = Win32Helper.GetMonitors();
        Monitors.Clear();
        foreach (var monitor in monitors)
        {
            Monitors.Add(monitor);
        }
        
        if (Monitors.Count > Settings.OverlayMonitorIndex)
        {
            SelectedMonitor = Monitors[Settings.OverlayMonitorIndex];
        }
        else if (Monitors.Count > 0)
        {
            SelectedMonitor = Monitors[0];
        }
    }
    
    private void MoveMetricUp(object? param)
    {
        if (param is MetricDisplayItem item)
        {
            int index = OverlayMetrics.IndexOf(item);
            if (index > 0)
            {
                OverlayMetrics.Move(index, index - 1);
                UpdateMetricOrder();
            }
        }
    }
    
    private void MoveMetricDown(object? param)
    {
        if (param is MetricDisplayItem item)
        {
            int index = OverlayMetrics.IndexOf(item);
            if (index >= 0 && index < OverlayMetrics.Count - 1)
            {
                OverlayMetrics.Move(index, index + 1);
                UpdateMetricOrder();
            }
        }
    }
    
    private void UpdateMetricOrder()
    {
        Settings.MetricOrder = OverlayMetrics.Select(m => m.Id).ToList();
        Settings.EnabledMetrics = OverlayMetrics.Where(m => m.IsEnabled).Select(m => m.Id).ToList();
        _settingsService.Save();
    }
    
    private void RestartAsAdmin()
    {
        var exePath = Environment.ProcessPath;
        if (string.IsNullOrEmpty(exePath)) return;
        
        var startInfo = new System.Diagnostics.ProcessStartInfo
        {
            FileName = exePath,
            UseShellExecute = true,
            Verb = "runas"
        };
        
        try
        {
            System.Diagnostics.Process.Start(startInfo);
            Application.Current.Shutdown();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Failed to restart as admin: {ex.Message}");
        }
    }
    
    private void SaveSettings()
    {
        UpdateMetricOrder();
        
        // Update startup registration
        if (Settings.StartWithWindows)
            StartupManager.Register();
        else
            StartupManager.Unregister();
        
        // Update refresh rate
        _monitorService.SetRefreshRate(Settings.RefreshRateMs);
        
        _settingsService.Save();
    }
    
    public void SetRefreshRate(int ms)
    {
        Settings.RefreshRateMs = ms;
        _monitorService.SetRefreshRate(ms);
        _settingsService.Save();
    }
    
    public void Dispose()
    {
        _monitorService.SnapshotUpdated -= OnSnapshotUpdated;
        _monitorService.Dispose();
        _hotkeyManager.Dispose();
        _settingsService.Save();
    }
}

public class MetricDisplayItem : ViewModelBase
{
    public string Id { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    
    private bool _isEnabled;
    public bool IsEnabled
    {
        get => _isEnabled;
        set => SetProperty(ref _isEnabled, value);
    }
    
    public int DisplayOrder { get; set; }
    
    public string DisplayName => $"{Category} - {Name}";
}

public class ProviderStatusItem
{
    public string Name { get; set; } = string.Empty;
    public bool IsAvailable { get; set; }
    public string Status => IsAvailable ? "Active" : "Unavailable";
}

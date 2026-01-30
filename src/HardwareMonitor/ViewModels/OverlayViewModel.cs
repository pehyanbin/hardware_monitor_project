using System.Collections.ObjectModel;
using System.Windows;
using HardwareMonitor.Models;
using HardwareMonitor.Services;

namespace HardwareMonitor.ViewModels;

/// <summary>
/// ViewModel for the overlay window
/// </summary>
public class OverlayViewModel : ViewModelBase
{
    private readonly MainViewModel _mainViewModel;
    
    public AppSettings Settings => _mainViewModel.Settings;
    
    public ObservableCollection<OverlayMetricItem> DisplayedMetrics { get; } = new();
    
    private OverlayStyle _currentStyle;
    public OverlayStyle CurrentStyle
    {
        get => _currentStyle;
        set => SetProperty(ref _currentStyle, value);
    }
    
    public OverlayViewModel(MainViewModel mainViewModel)
    {
        _mainViewModel = mainViewModel;
        _currentStyle = Settings.OverlayStyle;
        
        // Subscribe to snapshot updates
        _mainViewModel.PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == nameof(MainViewModel.CurrentSnapshot))
            {
                UpdateDisplayedMetrics();
            }
        };
    }
    
    public void UpdateDisplayedMetrics()
    {
        Application.Current?.Dispatcher?.Invoke(() =>
        {
            var snapshot = _mainViewModel.CurrentSnapshot;
            var enabledIds = new HashSet<string>(Settings.EnabledMetrics);
            var metricItems = snapshot.ToMetricItems();
            
            DisplayedMetrics.Clear();
            
            foreach (var orderedId in Settings.MetricOrder)
            {
                if (!enabledIds.Contains(orderedId)) continue;
                
                var metric = metricItems.FirstOrDefault(m => m.Id == orderedId);
                if (metric == null) continue;
                
                DisplayedMetrics.Add(new OverlayMetricItem
                {
                    Name = metric.Name,
                    Value = metric.FormattedValue,
                    Category = metric.Category
                });
            }
        });
    }
}

public class OverlayMetricItem
{
    public string Name { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string DisplayText => $"{Name}: {Value}";
}

using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using HardwareMonitor.Helpers;
using HardwareMonitor.Models;
using HardwareMonitor.ViewModels;

namespace HardwareMonitor.Views;

/// <summary>
/// Overlay window code-behind
/// </summary>
public partial class OverlayWindow : Window
{
    private readonly MainViewModel _mainViewModel;
    private readonly OverlayViewModel _viewModel;
    
    public OverlayWindow(MainViewModel mainViewModel)
    {
        InitializeComponent();
        
        _mainViewModel = mainViewModel;
        _viewModel = new OverlayViewModel(mainViewModel);
        DataContext = _viewModel;
        
        Loaded += OnLoaded;
        
        // Apply initial settings
        ApplySettings();
    }
    
    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        // Set as tool window (no taskbar, no alt-tab)
        Win32Helper.SetWindowToolWindow(this);
        
        // Apply position from settings
        ApplyPosition();
        
        // Apply click-through if enabled
        UpdateClickThrough();
        
        // Update style
        UpdateStyle();
        
        // Subscribe to setting changes on the Settings object itself
        _mainViewModel.Settings.PropertyChanged += OnSettingsPropertyChanged;
    }
    
    private void OnSettingsPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        Dispatcher.Invoke(() =>
        {
            switch (e.PropertyName)
            {
                case nameof(AppSettings.OverlayOpacity):
                case nameof(AppSettings.BackgroundColor):
                case nameof(AppSettings.TextColor):
                case nameof(AppSettings.FontFamily):
                case nameof(AppSettings.FontSize):
                case nameof(AppSettings.OverlayScale):
                    ApplySettings();
                    break;
                    
                case nameof(AppSettings.OverlayClickThrough):
                    UpdateClickThrough();
                    break;
                    
                case nameof(AppSettings.OverlayX):
                case nameof(AppSettings.OverlayY):
                case nameof(AppSettings.OverlayMonitorIndex):
                    ApplyPosition();
                    break;
                    
                case nameof(AppSettings.OverlayStyle):
                    UpdateStyle();
                    break;
            }
        });
    }
    
    private void ApplySettings()
    {
        var settings = _mainViewModel.Settings;
        
        // Apply colors
        try
        {
            var bgColor = (Color)ColorConverter.ConvertFromString(settings.BackgroundColor);
            bgColor.A = (byte)(settings.OverlayOpacity * 255);
            BackgroundBrush.Color = bgColor;
            
            var textColor = (Color)ColorConverter.ConvertFromString(settings.TextColor);
            Foreground = new SolidColorBrush(textColor);
        }
        catch { }
        
        // Apply font
        try
        {
            FontFamily = new FontFamily(settings.FontFamily);
            FontSize = settings.FontSize;
        }
        catch { }
        
        // Apply scale
        LayoutTransform = new ScaleTransform(settings.OverlayScale, settings.OverlayScale);
    }
    
    private void ApplyPosition()
    {
        var settings = _mainViewModel.Settings;
        var monitors = Win32Helper.GetMonitors();
        
        if (monitors.Count > settings.OverlayMonitorIndex)
        {
            var monitor = monitors[settings.OverlayMonitorIndex];
            Left = monitor.Left + settings.OverlayX;
            Top = monitor.Top + settings.OverlayY;
        }
        else
        {
            Left = settings.OverlayX;
            Top = settings.OverlayY;
        }
    }
    
    private void UpdateClickThrough()
    {
        Win32Helper.SetWindowClickThrough(this, _mainViewModel.Settings.OverlayClickThrough);
    }
    
    public void UpdateStyle()
    {
        var style = _mainViewModel.Settings.OverlayStyle;
        
        // Get the items panel
        var panel = FindVisualChild<StackPanel>(MetricsItemsControl);
        
        switch (style)
        {
            case OverlayStyle.SingleLine:
                MetricsItemsControl.ItemTemplate = (DataTemplate)Resources["SingleLineTemplate"];
                if (panel != null) panel.Orientation = Orientation.Horizontal;
                break;
                
            case OverlayStyle.MultiLine:
                MetricsItemsControl.ItemTemplate = (DataTemplate)Resources["MultiLineTemplate"];
                if (panel != null) panel.Orientation = Orientation.Vertical;
                break;
                
            case OverlayStyle.WidgetBlocks:
                MetricsItemsControl.ItemTemplate = (DataTemplate)Resources["WidgetBlockTemplate"];
                // Use wrap panel for widget blocks
                MetricsItemsControl.ItemsPanel = new ItemsPanelTemplate(
                    new FrameworkElementFactory(typeof(WrapPanel)));
                break;
        }
        
        // Force update
        _viewModel.UpdateDisplayedMetrics();
    }
    
    private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (!_mainViewModel.Settings.OverlayClickThrough)
        {
            DragMove();
            
            // Save new position
            var monitors = Win32Helper.GetMonitors();
            var settings = _mainViewModel.Settings;
            
            if (monitors.Count > settings.OverlayMonitorIndex)
            {
                var monitor = monitors[settings.OverlayMonitorIndex];
                settings.OverlayX = Left - monitor.Left;
                settings.OverlayY = Top - monitor.Top;
            }
            else
            {
                settings.OverlayX = Left;
                settings.OverlayY = Top;
            }
        }
    }
    
    private static T? FindVisualChild<T>(DependencyObject parent) where T : DependencyObject
    {
        if (parent == null) return null;
        
        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is T result) return result;
            
            var descendant = FindVisualChild<T>(child);
            if (descendant != null) return descendant;
        }
        
        return null;
    }
}

using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using HardwareMonitor.Models;
using HardwareMonitor.ViewModels;

namespace HardwareMonitor.Views;

/// <summary>
/// Main window code-behind
/// </summary>
public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;
    private OverlayWindow? _overlayWindow;
    
    public MainWindow()
    {
        InitializeComponent();
        
        _viewModel = new MainViewModel();
        DataContext = _viewModel;
        
        Loaded += OnLoaded;
        Closing += OnClosing;
        StateChanged += OnStateChanged;
        
        // Set initial combo box selection
        OverlayStyleCombo.SelectedIndex = (int)_viewModel.Settings.OverlayStyle;
    }
    
    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        _viewModel.Initialize(this);
        
        // Create overlay window
        _overlayWindow = new OverlayWindow(_viewModel);
        _overlayWindow.Show();
        
        // Bind overlay visibility
        _viewModel.PropertyChanged += (s, args) =>
        {
            if (args.PropertyName == nameof(MainViewModel.IsOverlayVisible))
            {
                if (_viewModel.IsOverlayVisible)
                    _overlayWindow?.Show();
                else
                    _overlayWindow?.Hide();
            }
        };
        
        // Handle start minimized
        if (_viewModel.Settings.StartMinimized)
        {
            WindowState = WindowState.Minimized;
            if (_viewModel.Settings.MinimizeToTray)
            {
                Hide();
            }
        }
    }
    
    private void OnStateChanged(object? sender, EventArgs e)
    {
        if (WindowState == WindowState.Minimized && _viewModel.Settings.MinimizeToTray)
        {
            Hide();
        }
    }
    
    private void OnClosing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        _overlayWindow?.Close();
        _viewModel.Dispose();
        TrayIcon.Dispose();
    }
    
    private void ShowWindow_Click(object sender, RoutedEventArgs e)
    {
        Show();
        WindowState = WindowState.Normal;
        Activate();
    }
    
    private void Exit_Click(object sender, RoutedEventArgs e)
    {
        Application.Current.Shutdown();
    }
    
    private void RefreshRate_Click(object sender, RoutedEventArgs e)
    {
        if (sender is RadioButton rb && rb.Tag is string tagStr && int.TryParse(tagStr, out int ms))
        {
            _viewModel.SetRefreshRate(ms);
        }
    }
    
    private void OverlayStyle_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (sender is ComboBox cb && _viewModel != null)
        {
            _viewModel.Settings.OverlayStyle = (OverlayStyle)cb.SelectedIndex;
            _overlayWindow?.UpdateStyle();
        }
    }
}

/// <summary>
/// Converter for refresh rate radio button selection
/// </summary>
public class RefreshRateConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is int currentRate && parameter is string paramStr && int.TryParse(paramStr, out int targetRate))
        {
            return currentRate == targetRate;
        }
        return false;
    }
    
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is bool isChecked && isChecked && parameter is string paramStr && int.TryParse(paramStr, out int rate))
        {
            return rate;
        }
        return Binding.DoNothing;
    }
}

/// <summary>
/// Converter for provider status color
/// </summary>
public class StatusColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is bool isAvailable)
        {
            return isAvailable 
                ? new SolidColorBrush(Color.FromRgb(76, 175, 80))  // Green
                : new SolidColorBrush(Color.FromRgb(244, 67, 54)); // Red
        }
        return new SolidColorBrush(Colors.Gray);
    }
    
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

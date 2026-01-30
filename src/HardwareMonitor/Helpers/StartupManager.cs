using Microsoft.Win32;

namespace HardwareMonitor.Helpers;

/// <summary>
/// Manages Windows startup registration
/// </summary>
public static class StartupManager
{
    private const string AppName = "HardwareMonitor";
    private const string RegistryKey = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";
    
    public static bool IsRegistered
    {
        get
        {
            using var key = Registry.CurrentUser.OpenSubKey(RegistryKey, false);
            return key?.GetValue(AppName) != null;
        }
    }
    
    public static void Register()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(RegistryKey, true);
            var exePath = Environment.ProcessPath;
            if (key != null && !string.IsNullOrEmpty(exePath))
            {
                key.SetValue(AppName, $"\"{exePath}\"");
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Failed to register startup: {ex.Message}");
        }
    }
    
    public static void Unregister()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(RegistryKey, true);
            if (key?.GetValue(AppName) != null)
            {
                key.DeleteValue(AppName);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Failed to unregister startup: {ex.Message}");
        }
    }
}

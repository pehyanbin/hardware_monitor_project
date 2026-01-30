using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;

namespace HardwareMonitor.Helpers;

/// <summary>
/// Global hotkey manager using Win32 RegisterHotKey
/// </summary>
public class HotkeyManager : IDisposable
{
    #region P/Invoke
    
    [DllImport("user32.dll")]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);
    
    [DllImport("user32.dll")]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);
    
    private const int WM_HOTKEY = 0x0312;
    
    // Modifier flags
    private const uint MOD_ALT = 0x0001;
    private const uint MOD_CONTROL = 0x0002;
    private const uint MOD_SHIFT = 0x0004;
    private const uint MOD_WIN = 0x0008;
    private const uint MOD_NOREPEAT = 0x4000;
    
    #endregion
    
    private readonly Dictionary<int, Action> _hotkeyActions = new();
    private HwndSource? _hwndSource;
    private int _nextId = 1;
    
    public void Initialize(Window window)
    {
        var handle = new WindowInteropHelper(window).Handle;
        _hwndSource = HwndSource.FromHwnd(handle);
        _hwndSource?.AddHook(WndProc);
    }
    
    public int RegisterHotkey(string hotkeyString, Action action)
    {
        if (_hwndSource == null) return -1;
        
        if (!TryParseHotkey(hotkeyString, out uint modifiers, out uint vk))
            return -1;
        
        int id = _nextId++;
        
        if (RegisterHotKey(_hwndSource.Handle, id, modifiers | MOD_NOREPEAT, vk))
        {
            _hotkeyActions[id] = action;
            return id;
        }
        
        return -1;
    }
    
    public void UnregisterHotkey(int id)
    {
        if (_hwndSource == null || id < 0) return;
        
        UnregisterHotKey(_hwndSource.Handle, id);
        _hotkeyActions.Remove(id);
    }
    
    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == WM_HOTKEY)
        {
            int id = wParam.ToInt32();
            if (_hotkeyActions.TryGetValue(id, out var action))
            {
                action?.Invoke();
                handled = true;
            }
        }
        return IntPtr.Zero;
    }
    
    private static bool TryParseHotkey(string hotkeyString, out uint modifiers, out uint vk)
    {
        modifiers = 0;
        vk = 0;
        
        if (string.IsNullOrWhiteSpace(hotkeyString)) return false;
        
        var parts = hotkeyString.Split('+');
        
        foreach (var part in parts)
        {
            var trimmed = part.Trim().ToUpperInvariant();
            
            switch (trimmed)
            {
                case "CTRL":
                case "CONTROL":
                    modifiers |= MOD_CONTROL;
                    break;
                case "ALT":
                    modifiers |= MOD_ALT;
                    break;
                case "SHIFT":
                    modifiers |= MOD_SHIFT;
                    break;
                case "WIN":
                case "WINDOWS":
                    modifiers |= MOD_WIN;
                    break;
                default:
                    // Try to parse as a key
                    if (Enum.TryParse<Key>(trimmed, true, out var key))
                    {
                        vk = (uint)KeyInterop.VirtualKeyFromKey(key);
                    }
                    else if (trimmed.Length == 1)
                    {
                        // Single character
                        vk = (uint)char.ToUpperInvariant(trimmed[0]);
                    }
                    break;
            }
        }
        
        return vk != 0;
    }
    
    public void Dispose()
    {
        if (_hwndSource != null)
        {
            foreach (var id in _hotkeyActions.Keys)
            {
                UnregisterHotKey(_hwndSource.Handle, id);
            }
            _hotkeyActions.Clear();
            _hwndSource.RemoveHook(WndProc);
        }
    }
}

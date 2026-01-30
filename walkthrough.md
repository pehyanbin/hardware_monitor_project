# Hardware Monitor - Walkthrough

## Summary

Successfully built a Windows PC Hardware Performance Monitor with an in-game overlay using:
- **.NET 8** with **WPF** for UI
- **LibreHardwareMonitor** for hardware sensor data
- **NVML** (P/Invoke) for enhanced NVIDIA GPU metrics

---

## Project Structure

```
hardware_monitor_project/
├── HardwareMonitor.sln
├── README.md
└── src/HardwareMonitor/
    ├── Models/
    │   ├── MetricSnapshot.cs    # Immutable snapshot of all metrics
    │   ├── MetricItem.cs        # Individual display metric
    │   └── AppSettings.cs       # Persisted settings model
    ├── Services/
    │   ├── IHardwareMonitorService.cs
    │   ├── HardwareMonitorService.cs  # Main polling service
    │   ├── SettingsService.cs         # JSON persistence
    │   ├── NvmlWrapper.cs             # NVIDIA P/Invoke
    │   └── Providers/
    │       ├── CpuMetricProvider.cs
    │       ├── GpuMetricProvider.cs
    │       ├── RamMetricProvider.cs
    │       ├── DiskMetricProvider.cs
    │       └── NetworkMetricProvider.cs
    ├── ViewModels/
    │   ├── MainViewModel.cs
    │   └── OverlayViewModel.cs
    ├── Views/
    │   ├── MainWindow.xaml(.cs)
    │   └── OverlayWindow.xaml(.cs)
    └── Helpers/
        ├── Win32Helper.cs      # Click-through, multi-monitor
        ├── HotkeyManager.cs    # Global hotkeys
        └── StartupManager.cs   # Registry startup
```

---

## Key Features Implemented

| Feature | Details |
|---------|---------|
| **Dashboard** | Real-time display of CPU, GPU, RAM, Disk, Network metrics |
| **Overlay Window** | Transparent, always-on-top, draggable |
| **Overlay Styles** | Single-line, Multi-line, Widget Blocks |
| **Click-through** | WS_EX_TRANSPARENT via Win32 P/Invoke |
| **Multi-monitor** | EnumDisplayMonitors for monitor selection |
| **System Tray** | Minimize to tray, restore on double-click |
| **Start with Windows** | Registry-based autostart |
| **Global Hotkeys** | RegisterHotKey for overlay toggle |
| **Settings Persistence** | JSON file in %AppData% |
| **Admin Detection** | Prompts to restart as admin if needed |

---

## How to Build & Run

```powershell
cd c:\Users\pehya\Downloads\hardware_monitor_project

# Build
dotnet build src\HardwareMonitor\HardwareMonitor.csproj

# Run (recommend running as Administrator)
dotnet run --project src\HardwareMonitor\HardwareMonitor.csproj
```

> [!IMPORTANT]
> Run as **Administrator** for full sensor access. Without admin rights, some metrics may show N/A.

---

## Verification

### Build Status: ✅ Successful

```
Build succeeded.
    0 Error(s)
```

### Manual Testing Checklist

- [ ] Dashboard shows live metrics
- [ ] Overlay window appears on top
- [ ] Overlay can be dragged
- [ ] Click-through mode works
- [ ] Hotkeys toggle overlay
- [ ] Settings persist after restart
- [ ] System tray icon appears when minimized
- [ ] Start with Windows option works

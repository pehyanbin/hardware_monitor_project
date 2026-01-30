# Hardware Monitor

A Windows hardware performance monitor with a real-time in-game overlay, similar to HWiNFO + NVIDIA overlay.

![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4)
![WPF](https://img.shields.io/badge/UI-WPF-0078D6)
![Windows](https://img.shields.io/badge/Platform-Windows%2010%2F11-0078D6)

## Features

### 📊 Dashboard
- Real-time monitoring of CPU, GPU, RAM, Disk, and Network metrics
- Beautiful dark-themed UI with modern design
- Provider status diagnostics

### 🎮 In-Game Overlay
- Transparent, always-on-top overlay window
- Three display styles:
  - **Single Line** - Compact horizontal display
  - **Multi Line** - Vertical list format
  - **Widget Blocks** - Individual metric cards
- Customizable appearance (font, colors, opacity, scale)
- Click-through mode for uninterrupted gaming
- Draggable positioning
- Multi-monitor support

### ⚙️ Settings
- Select which metrics to display
- Reorder overlay metrics
- Configurable refresh rates (250ms / 500ms / 1000ms)
- Global hotkeys for overlay control
- Start with Windows option
- Minimize to system tray

## Requirements

- Windows 10/11
- .NET 8.0 Runtime
- **Administrator privileges** (required for hardware sensor access)
- NVIDIA drivers (optional, for enhanced GPU metrics via NVML)

## Building from Source

```powershell
# Clone or download the project
cd hardware_monitor_project

# Restore and build
dotnet build src/HardwareMonitor/HardwareMonitor.csproj

# Run the application
dotnet run --project src/HardwareMonitor/HardwareMonitor.csproj
```

## Running

### Important: Run as Administrator

LibreHardwareMonitor requires administrator privileges to read hardware sensors. If not running as admin:
- A warning banner will appear in the app
- Click "Restart as Admin" to elevate privileges
- Some sensors may show "N/A" without admin rights

### Quick Start

1. Launch the application (as Administrator)
2. The dashboard will display all detected hardware metrics
3. The overlay window will appear on your primary monitor
4. Use the **Overlay Settings** tab to customize appearance
5. Minimize to tray when gaming

### Hotkeys (Default)

| Hotkey | Action |
|--------|--------|
| `Ctrl+Shift+O` | Toggle overlay visibility |
| `Ctrl+Shift+C` | Toggle click-through mode |
| `Ctrl+Shift+M` | Toggle compact mode |

## Monitored Metrics

| Category | Metrics |
|----------|---------|
| **CPU** | Usage %, Temperature, Clock Speed, Power |
| **GPU** | Usage %, Temperature, Core Clock, VRAM Used/Total, Power, Fan Speed |
| **RAM** | Used GB, Usage % |
| **Disk** | Read/Write MB/s |
| **Network** | Upload/Download Mbps |

## Architecture

The application follows MVVM architecture with clean separation of concerns:

```
HardwareMonitor/
├── Models/          # Data models (MetricSnapshot, AppSettings)
├── Services/        # Hardware monitoring services
│   └── Providers/   # Individual metric providers (CPU, GPU, RAM, etc.)
├── ViewModels/      # MVVM ViewModels
├── Views/           # WPF Views (MainWindow, OverlayWindow)
├── Helpers/         # Win32 helpers, Hotkey manager, Startup manager
└── Resources/       # Styles and icons
```

### Data Sources

1. **LibreHardwareMonitor** - Primary source for CPU, GPU, RAM sensors
2. **NVML** (NVIDIA Management Library) - Enhanced NVIDIA GPU metrics via P/Invoke
3. **Performance Counters** - Disk I/O throughput
4. **.NET NetworkInterface** - Network throughput

## Configuration

Settings are stored in:
```
%AppData%\HardwareMonitor\settings.json
```

## Roadmap

- [ ] FPS counter (via ETW, without injection)
- [ ] Historical graphs for metrics
- [ ] Skinning/themes support
- [ ] CSV logging to disk
- [ ] Alert thresholds (temperature warnings)
- [ ] AMD ADLX integration
- [ ] Portable mode (settings in app directory)

## License

This project uses [LibreHardwareMonitorLib](https://github.com/LibreHardwareMonitor/LibreHardwareMonitor) which is licensed under MPL 2.0.

## Acknowledgments

- [LibreHardwareMonitor](https://github.com/LibreHardwareMonitor/LibreHardwareMonitor) - Hardware sensor library
- [Hardcodet NotifyIcon](https://github.com/hardcodet/wpf-notifyicon) - System tray support
- [NVIDIA NVML](https://developer.nvidia.com/nvidia-management-library-nvml) - GPU monitoring

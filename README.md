# OMNIA - Gaming Command Center

![OMNIA Logo](https://via.placeholder.com/800x200/6366F1/FFFFFF?text=OMNIA+Gaming+Hub)

A professional desktop application for PC gamers built with **C# + .NET 8 + WPF**. OMNIA provides an all-in-one solution for managing games, mods, performance optimization, and hardware monitoring.

## Features

### 🏠 Dashboard
- Real-time hardware stats overview
- Recently played games
- Quick action buttons for common tasks
- System performance score

### 🎮 Game Library
- Unified launcher for all your games
- Automatic detection from Steam, Epic Games, GOG, etc.
- Beautiful grid view with game covers
- Track playtime and launch games directly

### 🔧 Mod Assistant
- Browse and discover popular mods
- Install and manage mods for multiple games
- Enable/disable mods on the fly
- Automatic mod updates

### ⚡ Performance Optimizer
- Real-time FPS and frame time monitoring
- Auto-configure graphics settings
- System optimization recommendations
- Background app management

### 💻 Hardware Monitor
- Real-time CPU, GPU, RAM monitoring
- Temperature tracking with alerts
- Fan speed monitoring
- Storage usage overview
- Live performance graphs

### ⚙️ Settings
- Customizable themes and accent colors
- Platform integration management
- Performance tuning options
- Notification preferences

## Technology Stack

- **Framework**: .NET 8
- **UI Framework**: WPF (Windows Presentation Foundation)
- **Architecture**: MVVM (Model-View-ViewModel)
- **Hardware Monitoring**: LibreHardwareMonitor
- **Database**: SQLite
- **API Integration**: Steam API, Epic Games API
- **Language**: C#
- **UI Design**: XAML

## Prerequisites

- Windows 10/11
- Visual Studio 2022 or later
- .NET 8 SDK
- 4GB RAM minimum (8GB recommended)

## Getting Started

### 1. Clone or Download

```bash
cd C:\Users\YourUsername\Desktop
# Project is already in OMNIA folder
```

### 2. Open in Visual Studio

1. Launch **Visual Studio 2022**
2. Click **"Open a project or solution"**
3. Navigate to: `C:\Users\thebr\OneDrive\Desktop\OMNIA\OMNIA.sln`
4. Click **"Open"**

### 3. Restore NuGet Packages

Visual Studio will automatically restore packages. If not:
- Right-click solution in Solution Explorer
- Select **"Restore NuGet Packages"**

### 4. Build the Project

- Press `Ctrl + Shift + B` or
- Click **Build → Build Solution**

### 5. Run the Application

- Press `F5` to run with debugging or
- Press `Ctrl + F5` to run without debugging

## Project Structure

```
OMNIA/
├── OMNIA/
│   ├── App.xaml              # Application entry point
│   ├── App.xaml.cs
│   ├── Models/               # Data models
│   ├── ViewModels/           # MVVM ViewModels
│   ├── Views/                # UI Pages
│   │   ├── MainWindow.xaml   # Main window with navigation
│   │   ├── DashboardView.xaml
│   │   ├── GameLibraryView.xaml
│   │   ├── ModAssistantView.xaml
│   │   ├── PerformanceView.xaml
│   │   ├── HardwareView.xaml
│   │   └── SettingsView.xaml
│   ├── Services/             # Business logic & APIs
│   ├── Utils/                # Helper classes
│   └── Resources/
│       └── Styles/           # UI themes & styles
│           ├── Colors.xaml
│           ├── Buttons.xaml
│           ├── TextStyles.xaml
│           └── Cards.xaml
└── OMNIA.sln                 # Solution file
```

## UI/UX Design

### Color Palette

- **Background**: `#0F0F0F` (Dark)
- **Secondary**: `#1A1A1A`
- **Accent Primary**: `#6366F1` (Indigo)
- **Accent Secondary**: `#8B5CF6` (Purple)
- **Success**: `#10B981` (Green)
- **Warning**: `#F59E0B` (Amber)
- **Error**: `#EF4444` (Red)

### Design Philosophy

- **Modern & Clean**: Inspired by Discord, Steam, and modern gaming UIs
- **Dark Theme**: Optimized for long gaming sessions
- **Interactive**: Smooth animations and hover effects
- **Responsive**: Adapts to different window sizes
- **Accessible**: Clear typography and high contrast

## Next Steps (Backend Integration)

### Phase 1: Core Services
- [ ] Implement hardware monitoring with LibreHardwareMonitor
- [ ] Create game detection service (Steam/Epic/GOG)
- [ ] Set up SQLite database for local storage

### Phase 2: API Integration
- [ ] Steam API integration
- [ ] Epic Games Store integration
- [ ] Nexus Mods API for mod management

### Phase 3: Features
- [ ] Real-time hardware graphs
- [ ] Game launcher functionality
- [ ] Mod installation system
- [ ] Performance optimization algorithms

### Phase 4: Polish
- [ ] Animations and transitions
- [ ] Settings persistence
- [ ] System tray integration
- [ ] Auto-update system

## Contributing

This is a personal project, but suggestions and feedback are welcome!

## License

All rights reserved.

## Credits

Built with ❤️ for the gaming community.

---

**Version**: 1.0.0 (UI Preview)
**Last Updated**: November 24, 2025

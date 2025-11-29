using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace OMNIA.Models
{
    /// <summary>
    /// Real-time system performance metrics for gaming
    /// </summary>
    public class SystemPerformanceInfo : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        // CPU Metrics
        private double _cpuUsage;
        public double CpuUsage
        {
            get => _cpuUsage;
            set { _cpuUsage = value; OnPropertyChanged(); OnPropertyChanged(nameof(CpuUsageFormatted)); OnPropertyChanged(nameof(CpuStatusColor)); }
        }
        public string CpuUsageFormatted => $"{CpuUsage:F0}%";
        public string CpuStatusColor => CpuUsage > 90 ? "#F44336" : CpuUsage > 70 ? "#FF9800" : "#4CAF50";

        private double _cpuTemperature;
        public double CpuTemperature
        {
            get => _cpuTemperature;
            set { _cpuTemperature = value; OnPropertyChanged(); OnPropertyChanged(nameof(CpuTemperatureFormatted)); OnPropertyChanged(nameof(CpuTempStatusColor)); }
        }
        public string CpuTemperatureFormatted => $"{CpuTemperature:F0}°C";
        public string CpuTempStatusColor => CpuTemperature > 85 ? "#F44336" : CpuTemperature > 70 ? "#FF9800" : "#4CAF50";

        private double _cpuClockSpeed;
        public double CpuClockSpeed
        {
            get => _cpuClockSpeed;
            set { _cpuClockSpeed = value; OnPropertyChanged(); OnPropertyChanged(nameof(CpuClockSpeedFormatted)); }
        }
        public string CpuClockSpeedFormatted => $"{CpuClockSpeed / 1000:F2} GHz";

        private string _cpuName = "Unknown CPU";
        public string CpuName
        {
            get => _cpuName;
            set { _cpuName = value; OnPropertyChanged(); }
        }

        private int _cpuCores;
        public int CpuCores
        {
            get => _cpuCores;
            set { _cpuCores = value; OnPropertyChanged(); }
        }

        private int _cpuThreads;
        public int CpuThreads
        {
            get => _cpuThreads;
            set { _cpuThreads = value; OnPropertyChanged(); }
        }

        // GPU Metrics
        private double _gpuUsage;
        public double GpuUsage
        {
            get => _gpuUsage;
            set { _gpuUsage = value; OnPropertyChanged(); OnPropertyChanged(nameof(GpuUsageFormatted)); OnPropertyChanged(nameof(GpuStatusColor)); }
        }
        public string GpuUsageFormatted => $"{GpuUsage:F0}%";
        public string GpuStatusColor => GpuUsage > 95 ? "#F44336" : GpuUsage > 80 ? "#FF9800" : "#4CAF50";

        private double _gpuTemperature;
        public double GpuTemperature
        {
            get => _gpuTemperature;
            set { _gpuTemperature = value; OnPropertyChanged(); OnPropertyChanged(nameof(GpuTemperatureFormatted)); OnPropertyChanged(nameof(GpuTempStatusColor)); }
        }
        public string GpuTemperatureFormatted => $"{GpuTemperature:F0}°C";
        public string GpuTempStatusColor => GpuTemperature > 85 ? "#F44336" : GpuTemperature > 75 ? "#FF9800" : "#4CAF50";

        private double _gpuMemoryUsage;
        public double GpuMemoryUsage
        {
            get => _gpuMemoryUsage;
            set { _gpuMemoryUsage = value; OnPropertyChanged(); OnPropertyChanged(nameof(GpuMemoryUsageFormatted)); }
        }
        public string GpuMemoryUsageFormatted => $"{GpuMemoryUsage:F0}%";

        private double _gpuMemoryUsed;
        public double GpuMemoryUsed
        {
            get => _gpuMemoryUsed;
            set { _gpuMemoryUsed = value; OnPropertyChanged(); OnPropertyChanged(nameof(GpuMemoryUsedFormatted)); }
        }
        public string GpuMemoryUsedFormatted => $"{GpuMemoryUsed / 1024:F1} GB";

        private double _gpuMemoryTotal;
        public double GpuMemoryTotal
        {
            get => _gpuMemoryTotal;
            set { _gpuMemoryTotal = value; OnPropertyChanged(); OnPropertyChanged(nameof(GpuMemoryTotalFormatted)); }
        }
        public string GpuMemoryTotalFormatted => $"{GpuMemoryTotal / 1024:F0} GB";

        private string _gpuName = "Unknown GPU";
        public string GpuName
        {
            get => _gpuName;
            set { _gpuName = value; OnPropertyChanged(); }
        }

        private double _gpuClockSpeed;
        public double GpuClockSpeed
        {
            get => _gpuClockSpeed;
            set { _gpuClockSpeed = value; OnPropertyChanged(); OnPropertyChanged(nameof(GpuClockSpeedFormatted)); }
        }
        public string GpuClockSpeedFormatted => $"{GpuClockSpeed:F0} MHz";

        // RAM Metrics
        private double _ramUsage;
        public double RamUsage
        {
            get => _ramUsage;
            set { _ramUsage = value; OnPropertyChanged(); OnPropertyChanged(nameof(RamUsageFormatted)); OnPropertyChanged(nameof(RamStatusColor)); }
        }
        public string RamUsageFormatted => $"{RamUsage:F0}%";
        public string RamStatusColor => RamUsage > 90 ? "#F44336" : RamUsage > 75 ? "#FF9800" : "#4CAF50";

        private double _ramUsed;
        public double RamUsed
        {
            get => _ramUsed;
            set { _ramUsed = value; OnPropertyChanged(); OnPropertyChanged(nameof(RamUsedFormatted)); }
        }
        public string RamUsedFormatted => $"{RamUsed / 1024:F1} GB";

        private double _ramTotal;
        public double RamTotal
        {
            get => _ramTotal;
            set { _ramTotal = value; OnPropertyChanged(); OnPropertyChanged(nameof(RamTotalFormatted)); }
        }
        public string RamTotalFormatted => $"{RamTotal / 1024:F0} GB";

        private double _ramAvailable;
        public double RamAvailable
        {
            get => _ramAvailable;
            set { _ramAvailable = value; OnPropertyChanged(); OnPropertyChanged(nameof(RamAvailableFormatted)); }
        }
        public string RamAvailableFormatted => $"{RamAvailable / 1024:F1} GB available";

        // Network Metrics
        private int _networkLatency;
        public int NetworkLatency
        {
            get => _networkLatency;
            set { _networkLatency = value; OnPropertyChanged(); OnPropertyChanged(nameof(NetworkLatencyFormatted)); OnPropertyChanged(nameof(NetworkStatusColor)); }
        }
        public string NetworkLatencyFormatted => $"{NetworkLatency} ms";
        public string NetworkStatusColor => NetworkLatency > 100 ? "#F44336" : NetworkLatency > 50 ? "#FF9800" : "#4CAF50";

        private double _downloadSpeed;
        public double DownloadSpeed
        {
            get => _downloadSpeed;
            set { _downloadSpeed = value; OnPropertyChanged(); OnPropertyChanged(nameof(DownloadSpeedFormatted)); }
        }
        public string DownloadSpeedFormatted => $"{DownloadSpeed:F2} MB/s";

        private double _uploadSpeed;
        public double UploadSpeed
        {
            get => _uploadSpeed;
            set { _uploadSpeed = value; OnPropertyChanged(); OnPropertyChanged(nameof(UploadSpeedFormatted)); }
        }
        public string UploadSpeedFormatted => $"{UploadSpeed:F2} MB/s";

        // Performance Score (0-100)
        private int _performanceScore;
        public int PerformanceScore
        {
            get => _performanceScore;
            set { _performanceScore = value; OnPropertyChanged(); OnPropertyChanged(nameof(PerformanceScoreColor)); OnPropertyChanged(nameof(PerformanceRating)); }
        }

        public string PerformanceScoreColor
        {
            get
            {
                if (PerformanceScore >= 80) return "#4CAF50"; // Green - Excellent
                if (PerformanceScore >= 60) return "#8BC34A"; // Light Green - Good
                if (PerformanceScore >= 40) return "#FF9800"; // Orange - Fair
                return "#F44336"; // Red - Poor
            }
        }

        public string PerformanceRating
        {
            get
            {
                if (PerformanceScore >= 90) return "Exceptional";
                if (PerformanceScore >= 80) return "Excellent";
                if (PerformanceScore >= 70) return "Very Good";
                if (PerformanceScore >= 60) return "Good";
                if (PerformanceScore >= 50) return "Fair";
                if (PerformanceScore >= 40) return "Needs Optimization";
                return "Poor";
            }
        }

        // Bottleneck Detection
        private string _bottleneck = "None";
        public string Bottleneck
        {
            get => _bottleneck;
            set { _bottleneck = value; OnPropertyChanged(); OnPropertyChanged(nameof(HasBottleneck)); }
        }
        public bool HasBottleneck => Bottleneck != "None" && !string.IsNullOrEmpty(Bottleneck);

        // Game Mode Status
        private bool _isGameModeEnabled;
        public bool IsGameModeEnabled
        {
            get => _isGameModeEnabled;
            set { _isGameModeEnabled = value; OnPropertyChanged(); OnPropertyChanged(nameof(GameModeStatusText)); }
        }
        public string GameModeStatusText => IsGameModeEnabled ? "Game Mode Active" : "Game Mode Disabled";

        // Power Plan
        private string _currentPowerPlan = "Balanced";
        public string CurrentPowerPlan
        {
            get => _currentPowerPlan;
            set { _currentPowerPlan = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsHighPerformance)); }
        }
        public bool IsHighPerformance => CurrentPowerPlan.Contains("High") || CurrentPowerPlan.Contains("Ultimate");
    }

    /// <summary>
    /// Historical performance data point for graphs
    /// </summary>
    public class PerformanceDataPoint
    {
        public DateTime Timestamp { get; set; }
        public double CpuUsage { get; set; }
        public double GpuUsage { get; set; }
        public double RamUsage { get; set; }
        public double CpuTemp { get; set; }
        public double GpuTemp { get; set; }
    }

    /// <summary>
    /// Background process info for optimization
    /// </summary>
    public class BackgroundProcessInfo : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        public int ProcessId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public double CpuUsage { get; set; }
        public double MemoryUsageMB { get; set; }
        public string MemoryFormatted => $"{MemoryUsageMB:F0} MB";
        public string CpuFormatted => $"{CpuUsage:F1}%";
        public bool IsSystemProcess { get; set; }
        public bool IsGamingRelated { get; set; }
        public string Impact { get; set; } = "Low"; // Low, Medium, High
        public string ImpactColor => Impact == "High" ? "#F44336" : Impact == "Medium" ? "#FF9800" : "#4CAF50";

        private bool _isSuspended;
        public bool IsSuspended
        {
            get => _isSuspended;
            set { _isSuspended = value; OnPropertyChanged(); }
        }
    }

    /// <summary>
    /// Optimization recommendation
    /// </summary>
    public class OptimizationRecommendation : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Icon { get; set; } = "!";
        public string Category { get; set; } = "General"; // Performance, Memory, Graphics, Network, Storage
        public string Priority { get; set; } = "Medium"; // Low, Medium, High, Critical
        public string PriorityColor => Priority switch
        {
            "Critical" => "#F44336",
            "High" => "#FF9800",
            "Medium" => "#2196F3",
            _ => "#4CAF50"
        };
        public int PotentialGain { get; set; } // Estimated % improvement
        public string PotentialGainText => $"+{PotentialGain}% potential improvement";

        private bool _isApplied;
        public bool IsApplied
        {
            get => _isApplied;
            set { _isApplied = value; OnPropertyChanged(); OnPropertyChanged(nameof(StatusText)); OnPropertyChanged(nameof(StatusIcon)); }
        }
        public string StatusText => IsApplied ? "Applied" : "Not Applied";
        public string StatusIcon => IsApplied ? "checkmark" : "arrow_forward";

        private bool _isApplying;
        public bool IsApplying
        {
            get => _isApplying;
            set { _isApplying = value; OnPropertyChanged(); }
        }

        public Action? ApplyAction { get; set; }
    }

    /// <summary>
    /// Gaming optimization profile
    /// </summary>
    public class GamingProfile : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        public string Name { get; set; } = "Default";
        public string Description { get; set; } = string.Empty;

        private bool _isActive;
        public bool IsActive
        {
            get => _isActive;
            set { _isActive = value; OnPropertyChanged(); }
        }

        // Settings
        public bool KillBackgroundApps { get; set; } = true;
        public bool EnableHighPerformance { get; set; } = true;
        public bool DisableNotifications { get; set; } = true;
        public bool CleanMemory { get; set; } = true;
        public bool DisableFullscreenOptimizations { get; set; } = true;
        public bool PrioritizeGaming { get; set; } = true;
        public int TargetProcessPriority { get; set; } = 3; // High

        // Processes to suspend
        public List<string> ProcessesToSuspend { get; set; } = new();

        // Services to stop
        public List<string> ServicesToStop { get; set; } = new();
    }

    /// <summary>
    /// One-click optimization result
    /// </summary>
    public class OptimizationResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public int ProcessesClosed { get; set; }
        public double MemoryFreedMB { get; set; }
        public string MemoryFreedFormatted => $"{MemoryFreedMB:F0} MB freed";
        public int OptimizationsApplied { get; set; }
        public List<string> Actions { get; set; } = new();
        public int EstimatedPerformanceGain { get; set; }
    }

    /// <summary>
    /// Gaming session performance stats
    /// </summary>
    public class GamingSessionStats : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        public DateTime SessionStart { get; set; }
        public TimeSpan Duration => DateTime.Now - SessionStart;
        public string DurationFormatted => $"{Duration.Hours:D2}:{Duration.Minutes:D2}:{Duration.Seconds:D2}";

        private double _averageCpuUsage;
        public double AverageCpuUsage
        {
            get => _averageCpuUsage;
            set { _averageCpuUsage = value; OnPropertyChanged(); }
        }

        private double _averageGpuUsage;
        public double AverageGpuUsage
        {
            get => _averageGpuUsage;
            set { _averageGpuUsage = value; OnPropertyChanged(); }
        }

        private double _peakCpuTemp;
        public double PeakCpuTemp
        {
            get => _peakCpuTemp;
            set { _peakCpuTemp = value; OnPropertyChanged(); }
        }

        private double _peakGpuTemp;
        public double PeakGpuTemp
        {
            get => _peakGpuTemp;
            set { _peakGpuTemp = value; OnPropertyChanged(); }
        }

        private double _averageRamUsage;
        public double AverageRamUsage
        {
            get => _averageRamUsage;
            set { _averageRamUsage = value; OnPropertyChanged(); }
        }

        public int TotalDataPoints { get; set; }
    }
}

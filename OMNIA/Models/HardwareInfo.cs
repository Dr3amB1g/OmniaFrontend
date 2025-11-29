using System.Collections.Generic;

namespace OMNIA.Models
{
    public class CpuInfo
    {
        public string Name { get; set; } = string.Empty;
        public int CoreCount { get; set; }
        public int ThreadCount { get; set; }
        public double Usage { get; set; }
        public double Temperature { get; set; }
        public double ClockSpeed { get; set; }

        // Task Manager additional details
        public double BaseSpeed { get; set; }
        public int Processes { get; set; }
        public int Threads { get; set; }
        public int Handles { get; set; }
        public string Uptime { get; set; } = string.Empty;
        public bool VirtualizationEnabled { get; set; }
        public string L1Cache { get; set; } = string.Empty;
        public string L2Cache { get; set; } = string.Empty;
        public string L3Cache { get; set; } = string.Empty;
        public int Sockets { get; set; }
        public int LogicalProcessors { get; set; }
    }

    public class GpuInfo
    {
        public string Name { get; set; } = string.Empty;
        public double Usage { get; set; }
        public double Temperature { get; set; }
        public double ClockSpeed { get; set; }
        public double MemoryUsed { get; set; }
        public double MemoryTotal { get; set; }
        public double MemoryUsagePercent => MemoryTotal > 0 ? (MemoryUsed / MemoryTotal) * 100 : 0;

        // Task Manager additional details
        public double DedicatedMemoryUsed { get; set; }
        public double DedicatedMemoryTotal { get; set; }
        public double SharedMemoryUsed { get; set; }
        public double SharedMemoryTotal { get; set; }
        public double Engine3DUsage { get; set; }
        public double EngineCopyUsage { get; set; }
        public double EngineVideoDecodeUsage { get; set; }
        public double EngineVideoEncodeUsage { get; set; }
        public string DriverVersion { get; set; } = string.Empty;
        public string DirectXVersion { get; set; } = string.Empty;
    }

    public class MemoryInfo
    {
        public double TotalGB { get; set; }
        public double UsedGB { get; set; }
        public double AvailableGB { get; set; }
        public double UsagePercent { get; set; }

        // Task Manager additional details
        public double CommittedGB { get; set; }
        public double CommittedLimitGB { get; set; }
        public double CachedGB { get; set; }
        public double PagedPoolGB { get; set; }
        public double NonPagedPoolGB { get; set; }
        public int SpeedMHz { get; set; }
        public int SlotsUsed { get; set; }
        public string FormFactor { get; set; } = string.Empty;
        public double HardwareReservedGB { get; set; }
        public double InUseCompressedGB { get; set; }
    }

    public class StorageInfo
    {
        public string Name { get; set; } = string.Empty;
        public string DriveLetter { get; set; } = string.Empty;
        public double TotalGB { get; set; }
        public double UsedGB { get; set; }
        public double FreeGB { get; set; }
        public double UsagePercent { get; set; }
        public string DriveType { get; set; } = string.Empty;

        // Task Manager additional details
        public double ActiveTimePercent { get; set; }
        public double ReadSpeedMBps { get; set; }
        public double WriteSpeedMBps { get; set; }
        public double ResponseTimeMs { get; set; }
        public bool IsSSD { get; set; }
        public string MediaType { get; set; } = string.Empty;
    }

    public class FanInfo
    {
        public string Name { get; set; } = string.Empty;
        public double RPM { get; set; }
    }

    public class NetworkInfo
    {
        public string AdapterName { get; set; } = string.Empty;
        public string ConnectionType { get; set; } = string.Empty;
        public string SSID { get; set; } = string.Empty;
        public string IPv4Address { get; set; } = string.Empty;
        public string IPv6Address { get; set; } = string.Empty;
        public int LinkSpeedMbps { get; set; }
        public int SignalStrength { get; set; }
        public double SendThroughputMbps { get; set; }
        public double ReceiveThroughputMbps { get; set; }
    }

    public class SystemInfo
    {
        public string PCName { get; set; } = string.Empty;
        public string Manufacturer { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string OSName { get; set; } = string.Empty;
        public string OSVersion { get; set; } = string.Empty;
        public string OSArchitecture { get; set; } = string.Empty;
        public string OSBuildNumber { get; set; } = string.Empty;
        public string MotherboardManufacturer { get; set; } = string.Empty;
        public string MotherboardProduct { get; set; } = string.Empty;
        public double TotalPhysicalMemoryGB { get; set; }
        public int RAMSlotsUsed { get; set; }
        public int RAMSlotsTotal { get; set; }
        public List<string> RAMModules { get; set; } = new List<string>();
        public List<string> StorageDevices { get; set; } = new List<string>();
        public string BIOSVersion { get; set; } = string.Empty;
        public string CPUCache { get; set; } = string.Empty;
        public int CPUMaxClockSpeed { get; set; }
        public string CPUSocket { get; set; } = string.Empty;
        public string NetworkAdapter { get; set; } = string.Empty;
        public string GPUDriverVersion { get; set; } = string.Empty;
    }
}

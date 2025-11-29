namespace OMNIA.Models
{
    public class NetworkPerformanceInfo
    {
        public double DownloadSpeed { get; set; } // Mbps
        public double UploadSpeed { get; set; } // Mbps
        public int PingLatency { get; set; } // ms
        public double PacketLoss { get; set; } // percentage
        public string ConnectionQuality { get; set; } = "Unknown";
        public string Server { get; set; } = string.Empty;
        public bool IsTestRunning { get; set; }
        public string Status { get; set; } = "Ready";
    }
}

using System;

namespace OMNIA.Models
{
    public enum AccessoryType
    {
        Mouse,
        Keyboard,
        Headset,
        Webcam,
        Microphone,
        Controller,
        Monitor,
        Speakers,
        Other
    }

    public class AccessoryInfo
    {
        public string Name { get; set; } = string.Empty;
        public AccessoryType Type { get; set; }
        public string TypeName => Type.ToString();
        public string Manufacturer { get; set; } = string.Empty;
        public string DeviceId { get; set; } = string.Empty;
        public bool IsConnected { get; set; }
        public string ConnectionType { get; set; } = string.Empty; // USB, Bluetooth, Wireless, etc.
        public string Status => IsConnected ? "Connected" : "Disconnected";

        // Additional info
        public string Driver { get; set; } = string.Empty;
        public DateTime? LastConnected { get; set; }

        // Icon based on type
        public string Icon => Type switch
        {
            AccessoryType.Mouse => "🖱️",
            AccessoryType.Keyboard => "⌨️",
            AccessoryType.Headset => "🎧",
            AccessoryType.Webcam => "📷",
            AccessoryType.Microphone => "🎤",
            AccessoryType.Controller => "🎮",
            AccessoryType.Monitor => "🖥️",
            AccessoryType.Speakers => "🔊",
            _ => "🔌"
        };
    }
}

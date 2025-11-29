using System;
using System.IO;
using System.Windows;
using Newtonsoft.Json;

namespace OMNIA.Services
{
    public class WindowSettingsService
    {
        private static readonly string AppDataPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "OMNIA"
        );
        private static readonly string SettingsFilePath = Path.Combine(AppDataPath, "window_settings.json");

        public WindowSettingsService()
        {
            if (!Directory.Exists(AppDataPath))
            {
                Directory.CreateDirectory(AppDataPath);
            }
        }

        public WindowSettings Load()
        {
            try
            {
                if (!File.Exists(SettingsFilePath))
                {
                    return GetDefaultSettings();
                }

                var json = File.ReadAllText(SettingsFilePath);
                var settings = JsonConvert.DeserializeObject<WindowSettings>(json);

                if (settings == null)
                {
                    return GetDefaultSettings();
                }

                // Validate that the window position is still valid (monitor might have changed)
                if (!IsPositionValid(settings))
                {
                    settings.Left = null;
                    settings.Top = null;
                }

                return settings;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading window settings: {ex.Message}");
                return GetDefaultSettings();
            }
        }

        public void Save(WindowSettings settings)
        {
            try
            {
                var json = JsonConvert.SerializeObject(settings, Formatting.Indented);
                File.WriteAllText(SettingsFilePath, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving window settings: {ex.Message}");
            }
        }

        public void SaveFromWindow(Window window)
        {
            var settings = new WindowSettings
            {
                IsMaximized = window.WindowState == WindowState.Maximized
            };

            // Only save position/size when not maximized
            if (window.WindowState == WindowState.Normal)
            {
                settings.Left = window.Left;
                settings.Top = window.Top;
                settings.Width = window.Width;
                settings.Height = window.Height;
            }
            else
            {
                // When maximized, save the RestoreBounds for when user restores
                settings.Left = window.RestoreBounds.Left;
                settings.Top = window.RestoreBounds.Top;
                settings.Width = window.RestoreBounds.Width;
                settings.Height = window.RestoreBounds.Height;
            }

            Save(settings);
        }

        public void ApplyToWindow(Window window)
        {
            var settings = Load();

            // Apply size first
            if (settings.Width.HasValue && settings.Height.HasValue)
            {
                window.Width = settings.Width.Value;
                window.Height = settings.Height.Value;
            }

            // Apply position
            if (settings.Left.HasValue && settings.Top.HasValue)
            {
                window.WindowStartupLocation = WindowStartupLocation.Manual;
                window.Left = settings.Left.Value;
                window.Top = settings.Top.Value;
            }

            // Apply maximized state after position/size
            if (settings.IsMaximized)
            {
                window.WindowState = WindowState.Maximized;
            }
        }

        private bool IsPositionValid(WindowSettings settings)
        {
            if (!settings.Left.HasValue || !settings.Top.HasValue)
                return true;

            // Check if the position is within any screen bounds
            var left = settings.Left.Value;
            var top = settings.Top.Value;
            var width = settings.Width ?? 800;
            var height = settings.Height ?? 600;

            // Get virtual screen bounds (all monitors combined)
            var virtualLeft = SystemParameters.VirtualScreenLeft;
            var virtualTop = SystemParameters.VirtualScreenTop;
            var virtualWidth = SystemParameters.VirtualScreenWidth;
            var virtualHeight = SystemParameters.VirtualScreenHeight;

            // Check if at least part of the window would be visible
            return left + width > virtualLeft &&
                   left < virtualLeft + virtualWidth &&
                   top + height > virtualTop &&
                   top < virtualTop + virtualHeight;
        }

        private WindowSettings GetDefaultSettings()
        {
            return new WindowSettings
            {
                Width = 1600,
                Height = 900,
                Left = null,
                Top = null,
                IsMaximized = false
            };
        }
    }

    public class WindowSettings
    {
        public double? Width { get; set; }
        public double? Height { get; set; }
        public double? Left { get; set; }
        public double? Top { get; set; }
        public bool IsMaximized { get; set; }
    }
}

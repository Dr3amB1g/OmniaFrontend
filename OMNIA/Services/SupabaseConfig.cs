using System;
using System.IO;
using Newtonsoft.Json;

namespace OMNIA.Services
{
    /// <summary>
    /// Configuration for Supabase backend connection
    /// Loads settings from appsettings.json for security
    /// </summary>
    public static class SupabaseConfig
    {
        private static AppSettings? _settings;
        private static bool _initialized = false;

        static SupabaseConfig()
        {
            LoadSettings();
        }

        private static void LoadSettings()
        {
            if (_initialized) return;

            try
            {
                // Try to load from app directory first
                var configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");

                if (!File.Exists(configPath))
                {
                    // Fall back to working directory
                    configPath = "appsettings.json";
                }

                if (File.Exists(configPath))
                {
                    var json = File.ReadAllText(configPath);
                    _settings = JsonConvert.DeserializeObject<AppSettings>(json);
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("WARNING: appsettings.json not found. Please copy appsettings.template.json to appsettings.json and add your Supabase credentials.");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading config: {ex.Message}");
            }

            _initialized = true;
        }

        public static string ProjectUrl => _settings?.Supabase?.ProjectUrl ?? throw new InvalidOperationException("Supabase ProjectUrl not configured. Please check appsettings.json");
        public static string AnonKey => _settings?.Supabase?.AnonKey ?? throw new InvalidOperationException("Supabase AnonKey not configured. Please check appsettings.json");

        // API Endpoints
        public static string AuthUrl => $"{ProjectUrl}/auth/v1";
        public static string RestUrl => $"{ProjectUrl}/rest/v1";
        public static string StorageUrl => $"{ProjectUrl}/storage/v1";
        public static string FunctionsUrl => $"{ProjectUrl}/functions/v1";

        // Current app version (update this with each release)
        public static string CurrentAppVersion => _settings?.App?.Version ?? "1.0.0";
    }

    // Configuration model classes
    internal class AppSettings
    {
        public SupabaseSettings? Supabase { get; set; }
        public AppInfo? App { get; set; }
    }

    internal class SupabaseSettings
    {
        public string? ProjectUrl { get; set; }
        public string? AnonKey { get; set; }
    }

    internal class AppInfo
    {
        public string? Version { get; set; }
    }
}

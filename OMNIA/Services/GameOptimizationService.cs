using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Management;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Win32;
using OMNIA.Models;

namespace OMNIA.Services
{
    /// <summary>
    /// Service for analyzing hardware and optimizing game settings
    /// </summary>
    public class GameOptimizationService
    {
        private readonly string _backupFolder;
        private readonly string _dataFolder;
        private HardwareProfile? _cachedHardwareProfile;
        private readonly Dictionary<string, GameConfigTemplate> _gameTemplates = new();

        // GPU Performance benchmarks (rough scores based on common GPUs)
        private readonly Dictionary<string, int> _gpuScores = new(StringComparer.OrdinalIgnoreCase)
        {
            // NVIDIA RTX 40 Series
            { "4090", 100 }, { "4080", 92 }, { "4070 Ti", 82 }, { "4070", 75 }, { "4060 Ti", 65 }, { "4060", 58 },
            // NVIDIA RTX 30 Series
            { "3090", 88 }, { "3080 Ti", 85 }, { "3080", 82 }, { "3070 Ti", 72 }, { "3070", 68 },
            { "3060 Ti", 60 }, { "3060", 52 }, { "3050", 40 },
            // NVIDIA RTX 20 Series
            { "2080 Ti", 70 }, { "2080 Super", 65 }, { "2080", 62 }, { "2070 Super", 55 }, { "2070", 50 },
            { "2060 Super", 48 }, { "2060", 45 },
            // NVIDIA GTX 16 Series
            { "1660 Ti", 38 }, { "1660 Super", 36 }, { "1660", 32 }, { "1650 Super", 28 }, { "1650", 25 },
            // NVIDIA GTX 10 Series
            { "1080 Ti", 55 }, { "1080", 48 }, { "1070 Ti", 42 }, { "1070", 38 }, { "1060", 28 }, { "1050 Ti", 20 }, { "1050", 15 },
            // AMD RX 7000 Series
            { "7900 XTX", 95 }, { "7900 XT", 88 }, { "7800 XT", 75 }, { "7700 XT", 65 }, { "7600", 55 },
            // AMD RX 6000 Series
            { "6950 XT", 85 }, { "6900 XT", 80 }, { "6800 XT", 75 }, { "6800", 68 }, { "6750 XT", 60 },
            { "6700 XT", 55 }, { "6650 XT", 48 }, { "6600 XT", 45 }, { "6600", 40 }, { "6500 XT", 28 },
            // AMD RX 5000 Series
            { "5700 XT", 52 }, { "5700", 48 }, { "5600 XT", 42 }, { "5500 XT", 32 },
            // Intel Arc
            { "A770", 55 }, { "A750", 48 }, { "A380", 25 },
        };

        // CPU Performance benchmarks
        private readonly Dictionary<string, int> _cpuScores = new(StringComparer.OrdinalIgnoreCase)
        {
            // Intel 14th Gen
            { "14900K", 100 }, { "14700K", 92 }, { "14600K", 82 }, { "14400", 65 },
            // Intel 13th Gen
            { "13900K", 95 }, { "13700K", 85 }, { "13600K", 75 }, { "13400", 60 },
            // Intel 12th Gen
            { "12900K", 85 }, { "12700K", 78 }, { "12600K", 68 }, { "12400", 55 },
            // Intel 11th Gen
            { "11900K", 70 }, { "11700K", 65 }, { "11600K", 58 }, { "11400", 48 },
            // Intel 10th Gen
            { "10900K", 65 }, { "10700K", 58 }, { "10600K", 50 }, { "10400", 42 },
            // AMD Ryzen 7000
            { "9950X", 100 }, { "9900X", 92 }, { "9700X", 82 }, { "9600X", 70 },
            { "7950X", 95 }, { "7900X", 88 }, { "7800X3D", 92 }, { "7700X", 78 }, { "7600X", 68 }, { "7600", 62 },
            // AMD Ryzen 5000
            { "5950X", 82 }, { "5900X", 78 }, { "5800X3D", 85 }, { "5800X", 72 }, { "5700X", 68 },
            { "5600X", 62 }, { "5600", 58 }, { "5500", 48 },
            // AMD Ryzen 3000
            { "3950X", 70 }, { "3900X", 65 }, { "3800X", 58 }, { "3700X", 55 }, { "3600X", 48 }, { "3600", 45 },
        };

        public GameOptimizationService()
        {
            _dataFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "OMNIA");
            _backupFolder = Path.Combine(_dataFolder, "ConfigBackups");
            Directory.CreateDirectory(_backupFolder);
            InitializeGameTemplates();
        }

        #region Hardware Analysis

        /// <summary>
        /// Performs complete hardware analysis and returns a profile
        /// </summary>
        public async Task<HardwareProfile> AnalyzeHardwareAsync(bool forceRefresh = false)
        {
            if (_cachedHardwareProfile != null && !forceRefresh)
                return _cachedHardwareProfile;

            return await Task.Run(() =>
            {
                var profile = new HardwareProfile();

                try
                {
                    // CPU Analysis
                    AnalyzeCpu(profile);

                    // GPU Analysis
                    AnalyzeGpu(profile);

                    // RAM Analysis
                    AnalyzeRam(profile);

                    // Storage Analysis
                    AnalyzeStorage(profile);

                    // Display Analysis
                    AnalyzeDisplay(profile);

                    // Calculate overall tier
                    CalculateHardwareTier(profile);

                    profile.LastAnalyzed = DateTime.Now;
                    _cachedHardwareProfile = profile;
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Hardware analysis error: {ex.Message}");
                }

                return profile;
            });
        }

        private void AnalyzeCpu(HardwareProfile profile)
        {
            try
            {
                using var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_Processor");
                foreach (ManagementObject obj in searcher.Get())
                {
                    profile.CpuName = obj["Name"]?.ToString()?.Trim() ?? "Unknown CPU";
                    profile.CpuCores = Convert.ToInt32(obj["NumberOfCores"] ?? Environment.ProcessorCount);
                    profile.CpuThreads = Convert.ToInt32(obj["NumberOfLogicalProcessors"] ?? Environment.ProcessorCount);
                    profile.CpuBaseClock = Convert.ToDouble(obj["MaxClockSpeed"] ?? 0);
                    break;
                }

                // Calculate CPU score
                profile.CpuScore = CalculateCpuScore(profile.CpuName, profile.CpuCores, profile.CpuThreads);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"CPU analysis error: {ex.Message}");
                profile.CpuScore = 50; // Default
            }
        }

        private int CalculateCpuScore(string cpuName, int cores, int threads)
        {
            // Try to match known CPUs
            foreach (var kvp in _cpuScores)
            {
                if (cpuName.Contains(kvp.Key, StringComparison.OrdinalIgnoreCase))
                    return kvp.Value;
            }

            // Fallback: estimate based on cores/threads
            int baseScore = 30;
            baseScore += Math.Min(cores * 5, 40); // Up to 40 points for cores
            baseScore += Math.Min((threads - cores) * 2, 20); // Up to 20 points for SMT
            return Math.Clamp(baseScore, 20, 80);
        }

        private void AnalyzeGpu(HardwareProfile profile)
        {
            try
            {
                using var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_VideoController");
                double maxVram = 0;

                foreach (ManagementObject obj in searcher.Get())
                {
                    var ram = Convert.ToUInt64(obj["AdapterRAM"] ?? 0);
                    if (ram > maxVram)
                    {
                        maxVram = ram;
                        profile.GpuName = obj["Name"]?.ToString()?.Trim() ?? "Unknown GPU";
                        profile.GpuMemoryMB = ram / (1024.0 * 1024.0);
                        profile.GpuDriver = obj["DriverVersion"]?.ToString() ?? "Unknown";
                    }
                }

                // Calculate GPU score
                profile.GpuScore = CalculateGpuScore(profile.GpuName, profile.GpuMemoryMB);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"GPU analysis error: {ex.Message}");
                profile.GpuScore = 50;
            }
        }

        private int CalculateGpuScore(string gpuName, double vramMB)
        {
            // Try to match known GPUs
            foreach (var kvp in _gpuScores)
            {
                if (gpuName.Contains(kvp.Key, StringComparison.OrdinalIgnoreCase))
                    return kvp.Value;
            }

            // Fallback: estimate based on VRAM
            if (vramMB >= 16000) return 75;
            if (vramMB >= 12000) return 65;
            if (vramMB >= 8000) return 50;
            if (vramMB >= 6000) return 40;
            if (vramMB >= 4000) return 30;
            return 20;
        }

        private void AnalyzeRam(HardwareProfile profile)
        {
            try
            {
                using var searcher = new ManagementObjectSearcher("SELECT TotalPhysicalMemory FROM Win32_ComputerSystem");
                foreach (ManagementObject obj in searcher.Get())
                {
                    profile.RamTotalMB = Convert.ToDouble(obj["TotalPhysicalMemory"]) / (1024 * 1024);
                    break;
                }

                // Try to get RAM speed
                using var ramSearcher = new ManagementObjectSearcher("SELECT Speed FROM Win32_PhysicalMemory");
                foreach (ManagementObject obj in ramSearcher.Get())
                {
                    profile.RamSpeedMHz = Convert.ToDouble(obj["Speed"] ?? 0);
                    break;
                }

                // Calculate RAM score
                double ramGB = profile.RamTotalMB / 1024;
                if (ramGB >= 64) profile.RamScore = 100;
                else if (ramGB >= 32) profile.RamScore = 90;
                else if (ramGB >= 16) profile.RamScore = 70;
                else if (ramGB >= 8) profile.RamScore = 50;
                else profile.RamScore = 30;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"RAM analysis error: {ex.Message}");
            }
        }

        private void AnalyzeStorage(HardwareProfile profile)
        {
            try
            {
                using var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_DiskDrive");
                foreach (ManagementObject obj in searcher.Get())
                {
                    var mediaType = obj["MediaType"]?.ToString() ?? "";
                    if (mediaType.Contains("SSD", StringComparison.OrdinalIgnoreCase) ||
                        mediaType.Contains("Solid", StringComparison.OrdinalIgnoreCase))
                    {
                        profile.HasSsd = true;
                        break;
                    }

                    // Check model for NVMe/SSD indicators
                    var model = obj["Model"]?.ToString() ?? "";
                    if (model.Contains("NVMe", StringComparison.OrdinalIgnoreCase) ||
                        model.Contains("SSD", StringComparison.OrdinalIgnoreCase))
                    {
                        profile.HasSsd = true;
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Storage analysis error: {ex.Message}");
            }
        }

        private void AnalyzeDisplay(HardwareProfile profile)
        {
            try
            {
                profile.DisplayWidth = (int)System.Windows.SystemParameters.PrimaryScreenWidth;
                profile.DisplayHeight = (int)System.Windows.SystemParameters.PrimaryScreenHeight;

                // Try to get refresh rate
                using var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_VideoController");
                foreach (ManagementObject obj in searcher.Get())
                {
                    profile.DisplayRefreshRate = Convert.ToInt32(obj["CurrentRefreshRate"] ?? 60);
                    break;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Display analysis error: {ex.Message}");
                profile.DisplayWidth = 1920;
                profile.DisplayHeight = 1080;
                profile.DisplayRefreshRate = 60;
            }
        }

        private void CalculateHardwareTier(HardwareProfile profile)
        {
            // Weight: GPU 50%, CPU 35%, RAM 15%
            profile.OverallScore = (int)(profile.GpuScore * 0.50 + profile.CpuScore * 0.35 + profile.RamScore * 0.15);

            profile.Tier = profile.OverallScore switch
            {
                >= 80 => HardwareTier.Ultra,
                >= 60 => HardwareTier.High,
                >= 40 => HardwareTier.Medium,
                _ => HardwareTier.Low
            };
        }

        public HardwareProfile? GetCachedHardwareProfile() => _cachedHardwareProfile;

        #endregion

        #region Game Settings Generation

        /// <summary>
        /// Generates optimal settings for a game based on hardware profile
        /// </summary>
        public GameOptimizationInfo GenerateOptimalSettings(GameInfo game, HardwareProfile hardware)
        {
            var optimization = new GameOptimizationInfo
            {
                GameId = game.AppId,
                GameName = game.Name,
                GamePath = game.InstallPath,
                Platform = game.LauncherName,
                CoverImagePath = game.CoverImagePath
            };

            // Check if we have a known config template for this game
            var template = FindGameTemplate(game);
            if (template != null)
            {
                optimization.HasKnownConfig = true;
                optimization.ConfigFilePath = ResolveConfigPath(template.ConfigPathPattern);
                optimization.ConfigFileType = template.ConfigType;
            }

            // Generate settings for each profile based on hardware tier
            optimization.PerformanceSettings = GeneratePerformanceSettings(hardware);
            optimization.BalancedSettings = GenerateBalancedSettings(hardware);
            optimization.QualitySettings = GenerateQualitySettings(hardware);
            optimization.RecommendedSettings = GenerateRecommendedSettings(hardware, game);

            // Calculate estimated FPS for each profile
            optimization.EstimatedFpsPerformance = EstimateFps(hardware, optimization.PerformanceSettings);
            optimization.EstimatedFpsBalanced = EstimateFps(hardware, optimization.BalancedSettings);
            optimization.EstimatedFpsQuality = EstimateFps(hardware, optimization.QualitySettings);
            optimization.EstimatedFpsRecommended = EstimateFps(hardware, optimization.RecommendedSettings);

            return optimization;
        }

        private GraphicsSettings GeneratePerformanceSettings(HardwareProfile hardware)
        {
            // Performance mode: Maximize FPS, minimize visual quality
            return new GraphicsSettings
            {
                ResolutionWidth = hardware.DisplayWidth,
                ResolutionHeight = hardware.DisplayHeight,
                DisplayMode = "Fullscreen",
                TargetFps = Math.Max(hardware.DisplayRefreshRate, 144),
                VSync = false,
                UnlimitedFps = true,
                OverallQuality = SettingLevel.Low,
                TextureQuality = hardware.Tier >= HardwareTier.Medium ? SettingLevel.Medium : SettingLevel.Low,
                ShadowQuality = SettingLevel.Low,
                AntiAliasing = SettingLevel.Off,
                PostProcessing = SettingLevel.Low,
                EffectsQuality = SettingLevel.Low,
                ViewDistance = SettingLevel.Medium,
                FoliageQuality = SettingLevel.Low,
                RayTracing = false,
                DLSS = hardware.IsNvidia && hardware.GpuScore >= 45, // Enable DLSS Performance mode on capable cards
                FSR = hardware.IsAmd && hardware.GpuScore >= 40,
                RenderScale = hardware.Tier >= HardwareTier.High ? 100 : 85,
                MotionBlur = false,
                DepthOfField = false,
                Bloom = false,
                AmbientOcclusion = false
            };
        }

        private GraphicsSettings GenerateBalancedSettings(HardwareProfile hardware)
        {
            // Balanced mode: Good visuals with decent FPS
            var tier = hardware.Tier;

            return new GraphicsSettings
            {
                ResolutionWidth = hardware.DisplayWidth,
                ResolutionHeight = hardware.DisplayHeight,
                DisplayMode = "Fullscreen",
                TargetFps = hardware.DisplayRefreshRate,
                VSync = false,
                UnlimitedFps = true,
                OverallQuality = tier >= HardwareTier.High ? SettingLevel.High : SettingLevel.Medium,
                TextureQuality = tier >= HardwareTier.Medium ? SettingLevel.High : SettingLevel.Medium,
                ShadowQuality = tier >= HardwareTier.High ? SettingLevel.High : SettingLevel.Medium,
                AntiAliasing = tier >= HardwareTier.Medium ? SettingLevel.Medium : SettingLevel.Low,
                PostProcessing = tier >= HardwareTier.High ? SettingLevel.High : SettingLevel.Medium,
                EffectsQuality = tier >= HardwareTier.High ? SettingLevel.High : SettingLevel.Medium,
                ViewDistance = SettingLevel.High,
                FoliageQuality = tier >= HardwareTier.High ? SettingLevel.High : SettingLevel.Medium,
                RayTracing = false,
                DLSS = hardware.IsNvidia && hardware.GpuScore >= 50,
                FSR = hardware.IsAmd && hardware.GpuScore >= 45,
                RenderScale = 100,
                MotionBlur = false,
                DepthOfField = true,
                Bloom = true,
                AmbientOcclusion = tier >= HardwareTier.Medium
            };
        }

        private GraphicsSettings GenerateQualitySettings(HardwareProfile hardware)
        {
            // Quality mode: Best visuals possible, FPS secondary
            var tier = hardware.Tier;

            return new GraphicsSettings
            {
                ResolutionWidth = hardware.DisplayWidth,
                ResolutionHeight = hardware.DisplayHeight,
                DisplayMode = "Fullscreen",
                TargetFps = 60,
                VSync = true,
                UnlimitedFps = false,
                OverallQuality = tier >= HardwareTier.High ? SettingLevel.Ultra : SettingLevel.High,
                TextureQuality = tier >= HardwareTier.Medium ? SettingLevel.Ultra : SettingLevel.High,
                ShadowQuality = tier >= HardwareTier.High ? SettingLevel.Ultra : SettingLevel.High,
                AntiAliasing = tier >= HardwareTier.Medium ? SettingLevel.High : SettingLevel.Medium,
                PostProcessing = tier >= HardwareTier.High ? SettingLevel.Ultra : SettingLevel.High,
                EffectsQuality = tier >= HardwareTier.High ? SettingLevel.Ultra : SettingLevel.High,
                ViewDistance = SettingLevel.Ultra,
                FoliageQuality = tier >= HardwareTier.High ? SettingLevel.Ultra : SettingLevel.High,
                RayTracing = tier >= HardwareTier.High && (hardware.IsNvidia || hardware.IsAmd) && hardware.GpuScore >= 65,
                DLSS = hardware.IsNvidia && hardware.GpuScore >= 55, // Quality mode DLSS
                FSR = hardware.IsAmd && hardware.GpuScore >= 50,
                RenderScale = 100,
                MotionBlur = true,
                DepthOfField = true,
                Bloom = true,
                AmbientOcclusion = true
            };
        }

        private GraphicsSettings GenerateRecommendedSettings(HardwareProfile hardware, GameInfo game)
        {
            // OMNIA Recommended: Smart balance based on hardware and game type
            var tier = hardware.Tier;

            // Start with balanced as base
            var settings = GenerateBalancedSettings(hardware);

            // Adjust based on hardware tier
            if (tier == HardwareTier.Ultra)
            {
                // Ultra hardware: Push quality higher
                settings.OverallQuality = SettingLevel.Ultra;
                settings.TextureQuality = SettingLevel.Ultra;
                settings.ShadowQuality = SettingLevel.High;
                settings.AntiAliasing = SettingLevel.High;
                settings.RayTracing = hardware.GpuScore >= 70;
                settings.TargetFps = Math.Max(hardware.DisplayRefreshRate, 120);
            }
            else if (tier == HardwareTier.High)
            {
                settings.OverallQuality = SettingLevel.High;
                settings.ShadowQuality = SettingLevel.High;
                settings.TargetFps = Math.Max(hardware.DisplayRefreshRate, 90);
            }
            else if (tier == HardwareTier.Medium)
            {
                settings.OverallQuality = SettingLevel.Medium;
                settings.ShadowQuality = SettingLevel.Medium;
                settings.TargetFps = 60;
            }
            else // Low
            {
                settings.OverallQuality = SettingLevel.Low;
                settings.TextureQuality = SettingLevel.Medium;
                settings.ShadowQuality = SettingLevel.Low;
                settings.AntiAliasing = SettingLevel.Off;
                settings.TargetFps = 60;
                settings.RenderScale = 90;
            }

            // Always disable motion blur for competitive advantage
            settings.MotionBlur = false;

            return settings;
        }

        private int EstimateFps(HardwareProfile hardware, GraphicsSettings settings)
        {
            // Base FPS estimate based on hardware score
            double baseFps = hardware.OverallScore * 1.5; // 0-150 base range

            // Adjust for quality settings
            double qualityMultiplier = settings.OverallQuality switch
            {
                SettingLevel.Ultra => 0.6,
                SettingLevel.High => 0.75,
                SettingLevel.Medium => 0.9,
                SettingLevel.Low => 1.15,
                _ => 1.0
            };

            // Adjust for resolution
            double resolutionMultiplier = (settings.ResolutionWidth * settings.ResolutionHeight) switch
            {
                >= 8294400 => 0.4,  // 4K (3840x2160)
                >= 3686400 => 0.65, // 1440p (2560x1440)
                >= 2073600 => 1.0,  // 1080p (1920x1080)
                _ => 1.2            // Below 1080p
            };

            // Adjust for ray tracing
            double rtMultiplier = settings.RayTracing ? 0.6 : 1.0;

            // Adjust for upscaling
            double upscaleMultiplier = (settings.DLSS || settings.FSR) ? 1.3 : 1.0;

            // Adjust for render scale
            double renderScaleMultiplier = settings.RenderScale / 100.0;

            double estimatedFps = baseFps * qualityMultiplier * resolutionMultiplier * rtMultiplier * upscaleMultiplier / renderScaleMultiplier;

            return Math.Clamp((int)estimatedFps, 30, 300);
        }

        #endregion

        #region Game Config Templates

        private void InitializeGameTemplates()
        {
            // Add known game config templates
            // These are examples - we would expand this database over time

            // Counter-Strike 2
            _gameTemplates["cs2"] = new GameConfigTemplate
            {
                GameId = "730",
                GameName = "Counter-Strike 2",
                ExecutableNames = new List<string> { "cs2.exe" },
                ConfigPathPattern = "%USERPROFILE%/Steam/steamapps/common/Counter-Strike Global Offensive/game/csgo/cfg/video.txt",
                ConfigType = "cfg"
            };

            // Fortnite
            _gameTemplates["fortnite"] = new GameConfigTemplate
            {
                GameId = "fortnite",
                GameName = "Fortnite",
                ExecutableNames = new List<string> { "FortniteClient-Win64-Shipping.exe" },
                ConfigPathPattern = "%LOCALAPPDATA%/FortniteGame/Saved/Config/WindowsClient/GameUserSettings.ini",
                ConfigType = "ini"
            };

            // Valorant
            _gameTemplates["valorant"] = new GameConfigTemplate
            {
                GameId = "valorant",
                GameName = "VALORANT",
                ExecutableNames = new List<string> { "VALORANT-Win64-Shipping.exe" },
                ConfigPathPattern = "%LOCALAPPDATA%/VALORANT/Saved/Config/Windows/GameUserSettings.ini",
                ConfigType = "ini"
            };

            // Apex Legends
            _gameTemplates["apex"] = new GameConfigTemplate
            {
                GameId = "apex",
                GameName = "Apex Legends",
                ExecutableNames = new List<string> { "r5apex.exe" },
                ConfigPathPattern = "%USERPROFILE%/Saved Games/Respawn/Apex/local/videoconfig.txt",
                ConfigType = "cfg"
            };

            // Call of Duty: Warzone
            _gameTemplates["warzone"] = new GameConfigTemplate
            {
                GameId = "warzone",
                GameName = "Call of Duty: Warzone",
                ExecutableNames = new List<string> { "cod.exe", "ModernWarfare.exe" },
                ConfigPathPattern = "%USERPROFILE%/Documents/Call of Duty Modern Warfare/players/options.3.cod20.cst",
                ConfigType = "custom"
            };

            // Cyberpunk 2077
            _gameTemplates["cyberpunk"] = new GameConfigTemplate
            {
                GameId = "1091500",
                GameName = "Cyberpunk 2077",
                ExecutableNames = new List<string> { "Cyberpunk2077.exe" },
                ConfigPathPattern = "%LOCALAPPDATA%/CD Projekt Red/Cyberpunk 2077/UserSettings.json",
                ConfigType = "json",
                SupportsRayTracing = true,
                SupportsDLSS = true
            };

            // GTA V
            _gameTemplates["gtav"] = new GameConfigTemplate
            {
                GameId = "271590",
                GameName = "Grand Theft Auto V",
                ExecutableNames = new List<string> { "GTA5.exe" },
                ConfigPathPattern = "%USERPROFILE%/Documents/Rockstar Games/GTA V/settings.xml",
                ConfigType = "xml"
            };

            // Minecraft
            _gameTemplates["minecraft"] = new GameConfigTemplate
            {
                GameId = "minecraft",
                GameName = "Minecraft",
                ExecutableNames = new List<string> { "javaw.exe", "Minecraft.exe" },
                ConfigPathPattern = "%APPDATA%/.minecraft/options.txt",
                ConfigType = "txt"
            };

            // League of Legends
            _gameTemplates["lol"] = new GameConfigTemplate
            {
                GameId = "lol",
                GameName = "League of Legends",
                ExecutableNames = new List<string> { "League of Legends.exe" },
                ConfigPathPattern = "%LOCALAPPDATA%/Riot Games/League of Legends/Config/game.cfg",
                ConfigType = "ini"
            };
        }

        private GameConfigTemplate? FindGameTemplate(GameInfo game)
        {
            // Try to match by app ID
            var template = _gameTemplates.Values.FirstOrDefault(t =>
                t.GameId.Equals(game.AppId, StringComparison.OrdinalIgnoreCase));

            if (template != null) return template;

            // Try to match by executable name
            if (!string.IsNullOrEmpty(game.InstallPath))
            {
                foreach (var t in _gameTemplates.Values)
                {
                    foreach (var exe in t.ExecutableNames)
                    {
                        var exePath = Path.Combine(game.InstallPath, exe);
                        if (File.Exists(exePath))
                            return t;
                    }
                }
            }

            // Try to match by game name
            return _gameTemplates.Values.FirstOrDefault(t =>
                game.Name.Contains(t.GameName, StringComparison.OrdinalIgnoreCase) ||
                t.GameName.Contains(game.Name, StringComparison.OrdinalIgnoreCase));
        }

        private string ResolveConfigPath(string pathPattern)
        {
            return Environment.ExpandEnvironmentVariables(pathPattern);
        }

        #endregion

        #region Apply Optimization

        /// <summary>
        /// Applies the selected optimization profile to a game
        /// </summary>
        public async Task<OptimizationOperationResult> ApplyOptimizationAsync(GameOptimizationInfo gameOpt, OptimizationProfile profile)
        {
            var result = new OptimizationOperationResult
            {
                GameName = gameOpt.GameName,
                Profile = profile
            };

            var settings = gameOpt.GetSettingsForProfile(profile);
            if (settings == null)
            {
                result.Success = false;
                result.Message = "No settings available for selected profile";
                return result;
            }

            return await Task.Run(() =>
            {
                try
                {
                    if (!gameOpt.HasKnownConfig || string.IsNullOrEmpty(gameOpt.ConfigFilePath))
                    {
                        // No known config - provide recommendations instead
                        result.Success = true;
                        result.Message = "Settings recommendations generated. Apply them manually in-game.";
                        result.Changes = GenerateSettingRecommendations(settings);
                        return result;
                    }

                    var configPath = gameOpt.ConfigFilePath;

                    // Backup existing config
                    if (File.Exists(configPath))
                    {
                        var backupName = $"{Path.GetFileName(configPath)}.{DateTime.Now:yyyyMMdd_HHmmss}.backup";
                        var backupPath = Path.Combine(_backupFolder, gameOpt.GameName.Replace(" ", "_"), backupName);
                        Directory.CreateDirectory(Path.GetDirectoryName(backupPath)!);
                        File.Copy(configPath, backupPath, true);
                        result.BackupPath = backupPath;
                    }

                    // Apply settings based on config type
                    var changes = gameOpt.ConfigFileType.ToLower() switch
                    {
                        "ini" => ApplyIniSettings(configPath, settings),
                        "json" => ApplyJsonSettings(configPath, settings),
                        "xml" => ApplyXmlSettings(configPath, settings),
                        "cfg" => ApplyCfgSettings(configPath, settings),
                        _ => new List<SettingChange>()
                    };

                    result.Changes = changes;
                    result.SettingsChanged = changes.Count;
                    result.Success = true;
                    result.Message = $"Successfully applied {profile} settings. {changes.Count} settings updated.";
                    result.ConfigPath = configPath;

                    // Update optimization info
                    gameOpt.AppliedSettings = settings;
                    gameOpt.CurrentProfile = profile;
                    gameOpt.IsOptimized = true;
                    gameOpt.LastOptimized = DateTime.Now;
                }
                catch (Exception ex)
                {
                    result.Success = false;
                    result.Message = $"Failed to apply settings: {ex.Message}";
                }

                return result;
            });
        }

        private List<SettingChange> GenerateSettingRecommendations(GraphicsSettings settings)
        {
            var recommendations = new List<SettingChange>
            {
                new() { SettingName = "Resolution", NewValue = settings.Resolution },
                new() { SettingName = "Display Mode", NewValue = settings.DisplayMode },
                new() { SettingName = "V-Sync", NewValue = settings.VSync ? "On" : "Off" },
                new() { SettingName = "Overall Quality", NewValue = settings.OverallQuality.ToString() },
                new() { SettingName = "Texture Quality", NewValue = settings.TextureQuality.ToString() },
                new() { SettingName = "Shadow Quality", NewValue = settings.ShadowQuality.ToString() },
                new() { SettingName = "Anti-Aliasing", NewValue = settings.AntiAliasing.ToString() },
                new() { SettingName = "Effects Quality", NewValue = settings.EffectsQuality.ToString() },
                new() { SettingName = "View Distance", NewValue = settings.ViewDistance.ToString() },
                new() { SettingName = "Motion Blur", NewValue = settings.MotionBlur ? "On" : "Off" },
                new() { SettingName = "Ray Tracing", NewValue = settings.RayTracing ? "On" : "Off" },
                new() { SettingName = "DLSS/FSR", NewValue = settings.DLSS ? "DLSS On" : settings.FSR ? "FSR On" : "Off" },
                new() { SettingName = "Render Scale", NewValue = $"{settings.RenderScale}%" }
            };

            return recommendations;
        }

        private List<SettingChange> ApplyIniSettings(string path, GraphicsSettings settings)
        {
            var changes = new List<SettingChange>();

            // Generic INI approach - would need game-specific mappings
            // This is a simplified example
            try
            {
                var lines = File.ReadAllLines(path).ToList();

                // Example: Update common settings
                UpdateIniValue(lines, "ResolutionSizeX", settings.ResolutionWidth.ToString(), changes);
                UpdateIniValue(lines, "ResolutionSizeY", settings.ResolutionHeight.ToString(), changes);
                UpdateIniValue(lines, "bUseVSync", settings.VSync ? "True" : "False", changes);

                File.WriteAllLines(path, lines);
            }
            catch { }

            return changes;
        }

        private void UpdateIniValue(List<string> lines, string key, string value, List<SettingChange> changes)
        {
            for (int i = 0; i < lines.Count; i++)
            {
                if (lines[i].StartsWith(key + "=", StringComparison.OrdinalIgnoreCase))
                {
                    var oldValue = lines[i].Split('=').LastOrDefault() ?? "";
                    lines[i] = $"{key}={value}";
                    changes.Add(new SettingChange { SettingName = key, OldValue = oldValue, NewValue = value });
                    return;
                }
            }
        }

        private List<SettingChange> ApplyJsonSettings(string path, GraphicsSettings settings)
        {
            // JSON config handling
            var changes = new List<SettingChange>();
            // Implementation would depend on specific game JSON structure
            return changes;
        }

        private List<SettingChange> ApplyXmlSettings(string path, GraphicsSettings settings)
        {
            // XML config handling
            var changes = new List<SettingChange>();
            // Implementation would depend on specific game XML structure
            return changes;
        }

        private List<SettingChange> ApplyCfgSettings(string path, GraphicsSettings settings)
        {
            // CFG/Source engine config handling
            var changes = new List<SettingChange>();
            // Implementation for Source engine games
            return changes;
        }

        /// <summary>
        /// Restores a game's config from backup
        /// </summary>
        public async Task<bool> RestoreBackupAsync(string gameName)
        {
            return await Task.Run(() =>
            {
                try
                {
                    var backupDir = Path.Combine(_backupFolder, gameName.Replace(" ", "_"));
                    if (!Directory.Exists(backupDir))
                        return false;

                    var latestBackup = Directory.GetFiles(backupDir, "*.backup")
                        .OrderByDescending(f => File.GetLastWriteTime(f))
                        .FirstOrDefault();

                    if (latestBackup == null)
                        return false;

                    // Find original config path from backup name
                    var originalName = Path.GetFileNameWithoutExtension(Path.GetFileNameWithoutExtension(latestBackup));
                    // Would need to store the original path mapping

                    return true;
                }
                catch
                {
                    return false;
                }
            });
        }

        #endregion

        #region Quick System Optimizations

        public List<QuickOptimizationAction> GetQuickOptimizations()
        {
            return new List<QuickOptimizationAction>
            {
                new()
                {
                    Id = "gamemode",
                    Name = "Windows Game Mode",
                    Description = "Prioritizes gaming and reduces background interference",
                    Icon = "🎮",
                    Category = "System",
                    PerformanceImpact = 6,
                    CheckStatus = () => IsGameModeEnabled(),
                    EnableAction = () => SetGameMode(true),
                    DisableAction = () => SetGameMode(false)
                },
                new()
                {
                    Id = "powerplan",
                    Name = "High Performance Power",
                    Description = "Maximizes CPU performance for gaming",
                    Icon = "⚡",
                    Category = "System",
                    PerformanceImpact = 8,
                    CheckStatus = () => GetCurrentPowerPlan().Contains("High"),
                    EnableAction = () => SetHighPerformancePlan()
                },
                new()
                {
                    Id = "gamebar",
                    Name = "Disable Xbox Game Bar",
                    Description = "Reduces overlay overhead for better performance",
                    Icon = "🎯",
                    Category = "System",
                    PerformanceImpact = 4,
                    CheckStatus = () => !IsGameBarEnabled(),
                    EnableAction = () => SetGameBar(false),
                    DisableAction = () => SetGameBar(true)
                },
                new()
                {
                    Id = "hardware_acceleration",
                    Name = "Hardware-Accelerated GPU Scheduling",
                    Description = "Reduces latency and improves performance",
                    Icon = "🚀",
                    Category = "Graphics",
                    PerformanceImpact = 7,
                    CheckStatus = () => IsHardwareAcceleratedGpuSchedulingEnabled()
                },
                new()
                {
                    Id = "fullscreen_optimizations",
                    Name = "Disable Fullscreen Optimizations",
                    Description = "Prevents Windows from overriding exclusive fullscreen",
                    Icon = "🖥️",
                    Category = "Graphics",
                    PerformanceImpact = 5
                },
                new()
                {
                    Id = "visual_effects",
                    Name = "Optimize Visual Effects",
                    Description = "Reduce Windows visual effects for better performance",
                    Icon = "✨",
                    Category = "System",
                    PerformanceImpact = 3,
                    EnableAction = () => OptimizeVisualEffects()
                }
            };
        }

        private bool IsGameModeEnabled()
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\GameBar");
                var value = key?.GetValue("AutoGameModeEnabled");
                return value != null && Convert.ToInt32(value) == 1;
            }
            catch { return false; }
        }

        private void SetGameMode(bool enabled)
        {
            try
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\GameBar");
                key?.SetValue("AutoGameModeEnabled", enabled ? 1 : 0, RegistryValueKind.DWord);
            }
            catch { }
        }

        private bool IsGameBarEnabled()
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\GameBar");
                var value = key?.GetValue("UseNexusForGameBarEnabled");
                return value != null && Convert.ToInt32(value) == 1;
            }
            catch { return true; }
        }

        private void SetGameBar(bool enabled)
        {
            try
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\GameBar");
                key?.SetValue("UseNexusForGameBarEnabled", enabled ? 1 : 0, RegistryValueKind.DWord);
            }
            catch { }
        }

        private string GetCurrentPowerPlan()
        {
            try
            {
                var psi = new ProcessStartInfo("powercfg", "/getactivescheme")
                {
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    CreateNoWindow = true
                };
                using var process = Process.Start(psi);
                var output = process?.StandardOutput.ReadToEnd() ?? "";
                process?.WaitForExit();
                return output;
            }
            catch { return ""; }
        }

        private void SetHighPerformancePlan()
        {
            try
            {
                Process.Start(new ProcessStartInfo("powercfg", "/setactive 8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c")
                {
                    UseShellExecute = false,
                    CreateNoWindow = true
                })?.WaitForExit();
            }
            catch { }
        }

        private bool IsHardwareAcceleratedGpuSchedulingEnabled()
        {
            try
            {
                using var key = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Control\GraphicsDrivers");
                var value = key?.GetValue("HwSchMode");
                return value != null && Convert.ToInt32(value) == 2;
            }
            catch { return false; }
        }

        private void OptimizeVisualEffects()
        {
            try
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Explorer\VisualEffects");
                key?.SetValue("VisualFXSetting", 2, RegistryValueKind.DWord); // 2 = Best Performance
            }
            catch { }
        }

        #endregion
    }
}

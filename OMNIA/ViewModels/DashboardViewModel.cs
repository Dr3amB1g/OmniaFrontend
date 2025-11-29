using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Microsoft.Win32;
using OMNIA.Models;
using OMNIA.Services;
using OMNIA.Utils;

namespace OMNIA.ViewModels
{
    public class DashboardViewModel : ViewModelBase, IDisposable
    {
        private readonly HardwareMonitorService _hardwareService;
        private readonly GameLibraryService _gameLibraryService;
        private readonly GamePlayHistoryService _playHistoryService;
        private readonly WebShortcutsService _webShortcutsService;
        private readonly DispatcherTimer _updateTimer;

        // CPU Stats
        private double _cpuUsage;
        public double CpuUsage
        {
            get => _cpuUsage;
            set => SetProperty(ref _cpuUsage, value);
        }

        private string _cpuUsageText = "0%";
        public string CpuUsageText
        {
            get => _cpuUsageText;
            set => SetProperty(ref _cpuUsageText, value);
        }

        // GPU Stats
        private double _gpuUsage;
        public double GpuUsage
        {
            get => _gpuUsage;
            set => SetProperty(ref _gpuUsage, value);
        }

        private string _gpuUsageText = "0%";
        public string GpuUsageText
        {
            get => _gpuUsageText;
            set => SetProperty(ref _gpuUsageText, value);
        }

        // RAM Stats
        private double _ramUsagePercent;
        public double RamUsagePercent
        {
            get => _ramUsagePercent;
            set => SetProperty(ref _ramUsagePercent, value);
        }

        private string _ramUsageText = "0 GB";
        public string RamUsageText
        {
            get => _ramUsageText;
            set => SetProperty(ref _ramUsageText, value);
        }

        // Temperature
        private double _cpuTemperature;
        public double CpuTemperature
        {
            get => _cpuTemperature;
            set => SetProperty(ref _cpuTemperature, value);
        }

        private string _cpuTempText = "0°C";
        public string CpuTempText
        {
            get => _cpuTempText;
            set => SetProperty(ref _cpuTempText, value);
        }

        // Gaming Platform Detection
        public bool IsSteamInstalled { get; private set; }
        public bool IsEpicInstalled { get; private set; }
        public bool IsGogInstalled { get; private set; }
        public bool IsXboxInstalled { get; private set; }
        public bool IsOriginInstalled { get; private set; }
        public bool IsUbisoftInstalled { get; private set; }
        public bool IsBattleNetInstalled { get; private set; }
        public bool IsRockstarInstalled { get; private set; }
        public bool IsAmazonGamesInstalled { get; private set; }
        public bool IsItchInstalled { get; private set; }
        public bool IsRiotClientInstalled { get; private set; }
        public bool IsParadoxInstalled { get; private set; }
        public bool IsHumbleInstalled { get; private set; }

        // Communication Apps Detection
        public bool IsDiscordInstalled { get; private set; }
        public bool IsTeamSpeakInstalled { get; private set; }
        public bool IsGuildedInstalled { get; private set; }
        public bool IsVentriloInstalled { get; private set; }
        public bool IsMumbleInstalled { get; private set; }

        // Streaming & Recording Apps Detection
        public bool IsOBSInstalled { get; private set; }
        public bool IsStreamlabsInstalled { get; private set; }
        public bool IsShadowPlayInstalled { get; private set; }
        public bool IsMedalInstalled { get; private set; }
        public bool IsXboxGameBarInstalled { get; private set; }

        // Gaming Utilities Detection
        public bool IsMSIAfterburnerInstalled { get; private set; }
        public bool IsGeForceExperienceInstalled { get; private set; }
        public bool IsAMDAdrenalinInstalled { get; private set; }
        public bool IsRazerCortexInstalled { get; private set; }
        public bool IsRTSSInstalled { get; private set; }

        // Platform Filter Toggle
        private bool _showAllPlatforms = false;
        public bool ShowAllPlatforms
        {
            get => _showAllPlatforms;
            set => SetProperty(ref _showAllPlatforms, value);
        }

        // Communication filter toggle
        private bool _showAllCommunication = false;
        public bool ShowAllCommunication
        {
            get => _showAllCommunication;
            set => SetProperty(ref _showAllCommunication, value);
        }

        // Streaming filter toggle
        private bool _showAllStreaming = false;
        public bool ShowAllStreaming
        {
            get => _showAllStreaming;
            set => SetProperty(ref _showAllStreaming, value);
        }

        // Utilities filter toggle
        private bool _showAllUtilities = false;
        public bool ShowAllUtilities
        {
            get => _showAllUtilities;
            set => SetProperty(ref _showAllUtilities, value);
        }

        // Platform Launch Commands
        public ICommand TogglePlatformFilterCommand { get; }
        public ICommand ToggleCommunicationFilterCommand { get; }
        public ICommand ToggleStreamingFilterCommand { get; }
        public ICommand ToggleUtilitiesFilterCommand { get; }
        public ICommand LaunchSteamCommand { get; }
        public ICommand LaunchEpicCommand { get; }
        public ICommand LaunchGOGCommand { get; }
        public ICommand LaunchXboxCommand { get; }
        public ICommand LaunchOriginCommand { get; }
        public ICommand LaunchUbisoftCommand { get; }
        public ICommand LaunchBattleNetCommand { get; }
        public ICommand LaunchRockstarCommand { get; }
        public ICommand LaunchAmazonGamesCommand { get; }
        public ICommand LaunchItchCommand { get; }
        public ICommand LaunchRiotClientCommand { get; }
        public ICommand LaunchParadoxCommand { get; }
        public ICommand LaunchHumbleCommand { get; }

        // Communication App Launch Commands
        public ICommand LaunchDiscordCommand { get; }
        public ICommand LaunchTeamSpeakCommand { get; }
        public ICommand LaunchGuildedCommand { get; }
        public ICommand LaunchVentriloCommand { get; }
        public ICommand LaunchMumbleCommand { get; }

        // Streaming & Recording Launch Commands
        public ICommand LaunchOBSCommand { get; }
        public ICommand LaunchStreamlabsCommand { get; }
        public ICommand LaunchShadowPlayCommand { get; }
        public ICommand LaunchMedalCommand { get; }
        public ICommand LaunchXboxGameBarCommand { get; }

        // Gaming Utilities Launch Commands
        public ICommand LaunchMSIAfterburnerCommand { get; }
        public ICommand LaunchGeForceExperienceCommand { get; }
        public ICommand LaunchAMDAdrenalinCommand { get; }
        public ICommand LaunchRazerCortexCommand { get; }
        public ICommand LaunchRTSSCommand { get; }

        // Web Shortcuts Commands
        public ICommand OpenTwitchCommand { get; }
        public ICommand OpenYouTubeGamingCommand { get; }
        public ICommand OpenKickCommand { get; }
        public ICommand EditWebShortcutsCommand { get; }

        // Recently Played Games
        public ObservableCollection<GameInfo> RecentlyPlayedGames { get; } = new ObservableCollection<GameInfo>();
        public ICommand LaunchGameCommand { get; }

        // Web Shortcuts
        public ObservableCollection<WebShortcut> WebShortcuts { get; } = new ObservableCollection<WebShortcut>();
        public ICommand OpenWebShortcutCommand { get; }

        public DashboardViewModel()
        {
            _hardwareService = new HardwareMonitorService();
            _hardwareService.Initialize();

            _gameLibraryService = new GameLibraryService();
            _playHistoryService = new GamePlayHistoryService();
            _webShortcutsService = new WebShortcutsService();
            DetectGamingPlatforms();
            LoadWebShortcuts();

            // Initialize launch commands
            LaunchSteamCommand = new RelayCommand(_ => LaunchPlatform("Steam"));
            LaunchEpicCommand = new RelayCommand(_ => LaunchPlatform("Epic"));
            LaunchGOGCommand = new RelayCommand(_ => LaunchPlatform("GOG"));
            LaunchXboxCommand = new RelayCommand(_ => LaunchPlatform("Xbox"));
            LaunchOriginCommand = new RelayCommand(_ => LaunchPlatform("Origin"));
            LaunchUbisoftCommand = new RelayCommand(_ => LaunchPlatform("Ubisoft"));
            LaunchBattleNetCommand = new RelayCommand(_ => LaunchPlatform("BattleNet"));
            LaunchRockstarCommand = new RelayCommand(_ => LaunchPlatform("Rockstar"));
            LaunchAmazonGamesCommand = new RelayCommand(_ => LaunchPlatform("AmazonGames"));
            LaunchItchCommand = new RelayCommand(_ => LaunchPlatform("Itch"));
            LaunchRiotClientCommand = new RelayCommand(_ => LaunchPlatform("RiotClient"));
            LaunchParadoxCommand = new RelayCommand(_ => LaunchPlatform("Paradox"));
            LaunchHumbleCommand = new RelayCommand(_ => LaunchPlatform("Humble"));

            // Initialize communication app commands
            LaunchDiscordCommand = new RelayCommand(_ => LaunchApp("Discord"));
            LaunchTeamSpeakCommand = new RelayCommand(_ => LaunchApp("TeamSpeak"));
            LaunchGuildedCommand = new RelayCommand(_ => LaunchApp("Guilded"));
            LaunchVentriloCommand = new RelayCommand(_ => LaunchApp("Ventrilo"));
            LaunchMumbleCommand = new RelayCommand(_ => LaunchApp("Mumble"));

            // Initialize streaming & recording commands
            LaunchOBSCommand = new RelayCommand(_ => LaunchApp("OBS"));
            LaunchStreamlabsCommand = new RelayCommand(_ => LaunchApp("Streamlabs"));
            LaunchShadowPlayCommand = new RelayCommand(_ => LaunchApp("ShadowPlay"));
            LaunchMedalCommand = new RelayCommand(_ => LaunchApp("Medal"));
            LaunchXboxGameBarCommand = new RelayCommand(_ => LaunchApp("XboxGameBar"));

            // Initialize gaming utilities commands
            LaunchMSIAfterburnerCommand = new RelayCommand(_ => LaunchApp("MSIAfterburner"));
            LaunchGeForceExperienceCommand = new RelayCommand(_ => LaunchApp("GeForceExperience"));
            LaunchAMDAdrenalinCommand = new RelayCommand(_ => LaunchApp("AMDAdrenalin"));
            LaunchRazerCortexCommand = new RelayCommand(_ => LaunchApp("RazerCortex"));
            LaunchRTSSCommand = new RelayCommand(_ => LaunchApp("RTSS"));

            // Initialize web shortcuts commands
            OpenTwitchCommand = new RelayCommand(_ => OpenUrl("https://www.twitch.tv"));
            OpenYouTubeGamingCommand = new RelayCommand(_ => OpenUrl("https://www.youtube.com/gaming"));
            OpenKickCommand = new RelayCommand(_ => OpenUrl("https://kick.com"));
            EditWebShortcutsCommand = new RelayCommand(_ => EditWebShortcuts());
            OpenWebShortcutCommand = new RelayCommand(OpenWebShortcut);

            // Initialize toggle filter commands
            TogglePlatformFilterCommand = new RelayCommand(_ => ShowAllPlatforms = !ShowAllPlatforms);
            ToggleCommunicationFilterCommand = new RelayCommand(_ => ShowAllCommunication = !ShowAllCommunication);
            ToggleStreamingFilterCommand = new RelayCommand(_ => ShowAllStreaming = !ShowAllStreaming);
            ToggleUtilitiesFilterCommand = new RelayCommand(_ => ShowAllUtilities = !ShowAllUtilities);

            // Initialize game launch command
            LaunchGameCommand = new RelayCommand(LaunchGame);

            // Load recently played games
            LoadRecentlyPlayedGames();

            // Subscribe to game launch events to update recently played immediately
            GameLaunchEventService.Instance.GameLaunched += (s, e) =>
            {
                // Use Dispatcher to ensure UI thread access
                System.Windows.Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                {
                    // Add a small delay to ensure the play history file is saved
                    var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(500) };
                    timer.Tick += (ts, te) =>
                    {
                        timer.Stop();
                        LoadRecentlyPlayedGames();
                    };
                    timer.Start();
                }));
            };

            // Initial update
            UpdateStats();

            // Setup timer for updates every 2 seconds (lighter than hardware page)
            _updateTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(2)
            };
            _updateTimer.Tick += (s, e) => UpdateStats();
            _updateTimer.Start();

            // Setup timer for refreshing recently played games every 10 seconds
            var recentlyPlayedTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(10)
            };
            recentlyPlayedTimer.Tick += (s, e) => LoadRecentlyPlayedGames();
            recentlyPlayedTimer.Start();
        }

        private void UpdateStats()
        {
            try
            {
                // Update CPU
                var cpuInfo = _hardwareService.GetCpuInfo();
                CpuUsage = Math.Round(cpuInfo.Usage, 0);
                CpuUsageText = $"{CpuUsage:F0}%";
                CpuTemperature = Math.Round(cpuInfo.Temperature, 0);
                CpuTempText = $"{CpuTemperature:F0}°C";

                // Update GPU
                var gpuInfo = _hardwareService.GetGpuInfo();
                GpuUsage = Math.Round(gpuInfo.Usage, 0);
                GpuUsageText = $"{GpuUsage:F0}%";

                // Update RAM
                var memoryInfo = _hardwareService.GetMemoryInfo();
                RamUsagePercent = Math.Round(memoryInfo.UsagePercent, 0);
                RamUsageText = $"{memoryInfo.UsedGB:F1} GB";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Dashboard monitoring error: {ex.Message}");
            }
        }

        private void DetectGamingPlatforms()
        {
            try
            {
                var steamService = new SteamLibraryService();
                var epicService = new EpicGamesService();
                var gogService = new GOGLibraryService();
                var xboxService = new XboxLibraryService();
                var originService = new OriginLibraryService();
                var ubisoftService = new UbisoftLibraryService();

                IsSteamInstalled = steamService.IsSteamInstalled();
                IsEpicInstalled = epicService.IsEpicInstalled();
                IsGogInstalled = gogService.IsGOGInstalled();
                IsXboxInstalled = xboxService.IsXboxInstalled();
                IsOriginInstalled = originService.IsOriginInstalled();
                IsUbisoftInstalled = ubisoftService.IsUbisoftInstalled();

                // Detect Battle.net
                IsBattleNetInstalled = CheckBattleNetInstalled();

                // Detect Rockstar Games Launcher
                IsRockstarInstalled = CheckRockstarInstalled();

                // Detect Amazon Games
                IsAmazonGamesInstalled = CheckAmazonGamesInstalled();

                // Detect Itch.io
                IsItchInstalled = CheckItchInstalled();

                // Detect Riot Client
                IsRiotClientInstalled = CheckRiotClientInstalled();

                // Detect Paradox Launcher
                IsParadoxInstalled = CheckParadoxInstalled();

                // Detect Humble App
                IsHumbleInstalled = CheckHumbleInstalled();

                // Detect Communication Apps
                IsDiscordInstalled = CheckDiscordInstalled();
                IsTeamSpeakInstalled = CheckTeamSpeakInstalled();
                IsGuildedInstalled = CheckGuildedInstalled();
                IsVentriloInstalled = CheckVentriloInstalled();
                IsMumbleInstalled = CheckMumbleInstalled();

                // Detect Streaming & Recording Apps
                IsOBSInstalled = CheckOBSInstalled();
                IsStreamlabsInstalled = CheckStreamlabsInstalled();
                IsShadowPlayInstalled = CheckShadowPlayInstalled();
                IsMedalInstalled = CheckMedalInstalled();
                IsXboxGameBarInstalled = true; // Built into Windows 10/11

                // Detect Gaming Utilities
                IsMSIAfterburnerInstalled = CheckMSIAfterburnerInstalled();
                IsGeForceExperienceInstalled = CheckGeForceExperienceInstalled();
                IsAMDAdrenalinInstalled = CheckAMDAdrenalinInstalled();
                IsRazerCortexInstalled = CheckRazerCortexInstalled();
                IsRTSSInstalled = CheckRTSSInstalled();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Platform detection error: {ex.Message}");
            }
        }

        private bool CheckBattleNetInstalled()
        {
            try
            {
                using var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\Blizzard Entertainment\Battle.net") ??
                               Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Blizzard Entertainment\Battle.net");
                return key != null;
            }
            catch { return false; }
        }

        private bool CheckRockstarInstalled()
        {
            try
            {
                using var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\Rockstar Games\Launcher") ??
                               Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Rockstar Games\Launcher");
                return key != null;
            }
            catch { return false; }
        }

        private bool CheckAmazonGamesInstalled()
        {
            try
            {
                var amazonPath = @"C:\Users\" + Environment.UserName + @"\AppData\Local\Amazon Games\App\Amazon Games.exe";
                return System.IO.File.Exists(amazonPath);
            }
            catch { return false; }
        }

        private bool CheckItchInstalled()
        {
            try
            {
                var itchPath = @"C:\Users\" + Environment.UserName + @"\AppData\Local\itch\itch.exe";
                return System.IO.File.Exists(itchPath);
            }
            catch { return false; }
        }

        private bool CheckRiotClientInstalled()
        {
            try
            {
                using var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\Riot Games\Riot Client") ??
                               Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Riot Games\Riot Client");
                if (key != null) return true;

                // Fallback: Check common install path
                var riotPath = @"C:\Riot Games\Riot Client\RiotClientServices.exe";
                return System.IO.File.Exists(riotPath);
            }
            catch { return false; }
        }

        private bool CheckParadoxInstalled()
        {
            try
            {
                using var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\Paradox Interactive\Paradox Launcher") ??
                               Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Paradox Interactive\Paradox Launcher");
                return key != null;
            }
            catch { return false; }
        }

        private bool CheckHumbleInstalled()
        {
            try
            {
                var humblePath = @"C:\Users\" + Environment.UserName + @"\AppData\Local\Programs\Humble\Humble App.exe";
                return System.IO.File.Exists(humblePath);
            }
            catch { return false; }
        }

        private void LaunchPlatform(string platform)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"Attempting to launch {platform}");
                string? executablePath = null;

                switch (platform)
                {
                    case "Steam":
                        // Get Steam path from registry
                        using (var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\Valve\Steam") ??
                                        Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Valve\Steam"))
                        {
                            if (key != null)
                            {
                                var installPath = key.GetValue("InstallPath") as string;
                                if (!string.IsNullOrEmpty(installPath))
                                {
                                    executablePath = System.IO.Path.Combine(installPath, "steam.exe");
                                    System.Diagnostics.Debug.WriteLine($"Found Steam at: {executablePath}");
                                }
                            }
                        }
                        break;

                    case "Epic":
                        // Launch Epic Games Launcher using protocol
                        System.Diagnostics.Debug.WriteLine("Launching Epic Games via protocol");
                        Process.Start(new ProcessStartInfo
                        {
                            FileName = "com.epicgames.launcher://",
                            UseShellExecute = true
                        });
                        return;

                    case "GOG":
                        using (var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\GOG.com\GalaxyClient\paths") ??
                                        Registry.LocalMachine.OpenSubKey(@"SOFTWARE\GOG.com\GalaxyClient\paths"))
                        {
                            if (key != null)
                            {
                                var installPath = key.GetValue("client") as string;
                                if (!string.IsNullOrEmpty(installPath))
                                {
                                    executablePath = System.IO.Path.Combine(installPath, "GalaxyClient.exe");
                                    System.Diagnostics.Debug.WriteLine($"Found GOG at: {executablePath}");
                                }
                            }
                        }
                        break;

                    case "Xbox":
                        // Launch Xbox app using Windows protocol
                        System.Diagnostics.Debug.WriteLine("Launching Xbox via protocol");
                        Process.Start(new ProcessStartInfo
                        {
                            FileName = "msxbox://",
                            UseShellExecute = true
                        });
                        return;

                    case "Origin":
                        using (var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\Origin") ??
                                        Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Origin"))
                        {
                            if (key != null)
                            {
                                var installPath = key.GetValue("ClientPath") as string;
                                if (!string.IsNullOrEmpty(installPath))
                                {
                                    executablePath = installPath;
                                    System.Diagnostics.Debug.WriteLine($"Found Origin at: {executablePath}");
                                }
                            }
                        }
                        // Fallback: Try EA Desktop
                        if (string.IsNullOrEmpty(executablePath))
                        {
                            var eaPath = @"C:\Program Files\Electronic Arts\EA Desktop\EA Desktop\EADesktop.exe";
                            if (System.IO.File.Exists(eaPath))
                            {
                                executablePath = eaPath;
                                System.Diagnostics.Debug.WriteLine($"Found EA Desktop at: {executablePath}");
                            }
                        }
                        break;

                    case "Ubisoft":
                        // Launch Ubisoft Connect using protocol
                        System.Diagnostics.Debug.WriteLine("Launching Ubisoft via protocol");
                        Process.Start(new ProcessStartInfo
                        {
                            FileName = "uplay://",
                            UseShellExecute = true
                        });
                        return;

                    case "BattleNet":
                        using (var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\Blizzard Entertainment\Battle.net\Capabilities") ??
                                        Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Blizzard Entertainment\Battle.net\Capabilities"))
                        {
                            if (key != null)
                            {
                                var installPath = key.GetValue("ApplicationIcon") as string;
                                if (!string.IsNullOrEmpty(installPath))
                                {
                                    executablePath = installPath.Replace("\"", "").Split(',')[0];
                                    System.Diagnostics.Debug.WriteLine($"Found Battle.net at: {executablePath}");
                                }
                            }
                        }
                        // Fallback: Try default path
                        if (string.IsNullOrEmpty(executablePath))
                        {
                            var battleNetPath = @"C:\Program Files (x86)\Battle.net\Battle.net Launcher.exe";
                            if (System.IO.File.Exists(battleNetPath))
                            {
                                executablePath = battleNetPath;
                                System.Diagnostics.Debug.WriteLine($"Found Battle.net at default path: {executablePath}");
                            }
                        }
                        break;

                    case "Rockstar":
                        using (var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\Rockstar Games\Launcher") ??
                                        Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Rockstar Games\Launcher"))
                        {
                            if (key != null)
                            {
                                var installPath = key.GetValue("InstallFolder") as string;
                                if (!string.IsNullOrEmpty(installPath))
                                {
                                    executablePath = System.IO.Path.Combine(installPath, "Launcher.exe");
                                    System.Diagnostics.Debug.WriteLine($"Found Rockstar at: {executablePath}");
                                }
                            }
                        }
                        break;

                    case "AmazonGames":
                        var amazonPath = @"C:\Users\" + Environment.UserName + @"\AppData\Local\Amazon Games\App\Amazon Games.exe";
                        if (System.IO.File.Exists(amazonPath))
                        {
                            executablePath = amazonPath;
                            System.Diagnostics.Debug.WriteLine($"Found Amazon Games at: {executablePath}");
                        }
                        break;

                    case "Itch":
                        var itchPath = @"C:\Users\" + Environment.UserName + @"\AppData\Local\itch\itch.exe";
                        if (System.IO.File.Exists(itchPath))
                        {
                            executablePath = itchPath;
                            System.Diagnostics.Debug.WriteLine($"Found Itch at: {executablePath}");
                        }
                        break;

                    case "RiotClient":
                        // Try registry first
                        using (var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\Riot Games\Riot Client") ??
                                        Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Riot Games\Riot Client"))
                        {
                            if (key != null)
                            {
                                var installPath = key.GetValue("InstallLocation") as string;
                                if (!string.IsNullOrEmpty(installPath))
                                {
                                    executablePath = System.IO.Path.Combine(installPath, "RiotClientServices.exe");
                                    System.Diagnostics.Debug.WriteLine($"Found Riot Client at: {executablePath}");
                                }
                            }
                        }
                        // Fallback: Try default path
                        if (string.IsNullOrEmpty(executablePath))
                        {
                            var riotPath = @"C:\Riot Games\Riot Client\RiotClientServices.exe";
                            if (System.IO.File.Exists(riotPath))
                            {
                                executablePath = riotPath;
                                System.Diagnostics.Debug.WriteLine($"Found Riot Client at default path: {executablePath}");
                            }
                        }
                        break;

                    case "Paradox":
                        using (var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\Paradox Interactive\Paradox Launcher") ??
                                        Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Paradox Interactive\Paradox Launcher"))
                        {
                            if (key != null)
                            {
                                var installPath = key.GetValue("InstallDir") as string;
                                if (!string.IsNullOrEmpty(installPath))
                                {
                                    executablePath = System.IO.Path.Combine(installPath, "Paradox Launcher.exe");
                                    System.Diagnostics.Debug.WriteLine($"Found Paradox at: {executablePath}");
                                }
                            }
                        }
                        break;

                    case "Humble":
                        var humblePath = @"C:\Users\" + Environment.UserName + @"\AppData\Local\Programs\Humble\Humble App.exe";
                        if (System.IO.File.Exists(humblePath))
                        {
                            executablePath = humblePath;
                            System.Diagnostics.Debug.WriteLine($"Found Humble at: {executablePath}");
                        }
                        break;
                }

                // Launch the executable if we found a path
                if (!string.IsNullOrEmpty(executablePath))
                {
                    if (System.IO.File.Exists(executablePath))
                    {
                        System.Diagnostics.Debug.WriteLine($"Launching: {executablePath}");
                        Process.Start(new ProcessStartInfo
                        {
                            FileName = executablePath,
                            UseShellExecute = true
                        });
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine($"File not found: {executablePath}");
                    }
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"No launch path found for {platform}");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to launch {platform}: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
            }
        }

        public void LoadRecentlyPlayedGames()
        {
            try
            {
                // Get all games from the library service
                var allGames = _gameLibraryService.GetAllGames();

                // Get ALL played game IDs from play history, ordered by most recent
                var allPlayedGames = _playHistoryService.GetAllPlayedGames();

                // Clear the collection
                RecentlyPlayedGames.Clear();

                // Find matching games and add them to the collection (up to 3 valid games)
                foreach (var kvp in allPlayedGames)
                {
                    if (RecentlyPlayedGames.Count >= 3)
                        break;

                    var gameId = kvp.Key;
                    var game = allGames.FirstOrDefault(g => GamePlayHistoryService.GetGameKey(g) == gameId);
                    if (game != null)
                    {
                        // Update the LastPlayed property with the tracked time
                        game.LastPlayed = kvp.Value;

                        // Load HORIZONTAL cover image for recently played banner cards
                        // Priority: library_hero.jpg (1920x620) > header.jpg (460x215) > fallback to portrait
                        string? heroImagePath = null;

                        if (!string.IsNullOrEmpty(game.CoverImagePath))
                        {
                            var imageDir = Path.GetDirectoryName(game.CoverImagePath);
                            if (imageDir != null)
                            {
                                // Try library_hero.jpg first (best for banners)
                                var heroPath = Path.Combine(imageDir, "library_hero.jpg");
                                if (File.Exists(heroPath))
                                {
                                    heroImagePath = heroPath;
                                }
                                else
                                {
                                    // Try header.jpg (smaller but still horizontal)
                                    var headerPath = Path.Combine(imageDir, "header.jpg");
                                    if (File.Exists(headerPath))
                                    {
                                        heroImagePath = headerPath;
                                    }
                                    else
                                    {
                                        // Fallback to whatever CoverImagePath we have
                                        heroImagePath = game.CoverImagePath;
                                    }
                                }
                            }
                        }

                        if (!string.IsNullOrEmpty(heroImagePath) && File.Exists(heroImagePath))
                        {
                            try
                            {
                                var bitmap = new BitmapImage();
                                bitmap.BeginInit();
                                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                                bitmap.UriSource = new Uri(heroImagePath, UriKind.Absolute);
                                bitmap.DecodePixelHeight = 320; // Optimize for 160px card height
                                bitmap.EndInit();
                                bitmap.Freeze();
                                game.CoverImage = bitmap;
                            }
                            catch (Exception imgEx)
                            {
                                System.Diagnostics.Debug.WriteLine($"Failed to load hero image for {game.Name}: {imgEx.Message}");
                                game.CoverImage = null;
                            }
                        }

                        RecentlyPlayedGames.Add(game);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to load recently played games: {ex.Message}");
            }
        }

        private void LaunchGame(object? parameter)
        {
            if (parameter is GameInfo game)
            {
                try
                {
                    // Record the game launch in play history
                    var gameKey = GamePlayHistoryService.GetGameKey(game);
                    _playHistoryService.RecordGameLaunch(gameKey, game.Name);

                    // Launch game using its launch command
                    if (!string.IsNullOrEmpty(game.LaunchCommand))
                    {
                        Process.Start(new ProcessStartInfo
                        {
                            FileName = game.LaunchCommand,
                            UseShellExecute = true
                        });

                        // Reload recently played games to reflect the change
                        LoadRecentlyPlayedGames();
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Failed to launch game {game.Name}: {ex.Message}");
                }
            }
        }

        public void Dispose()
        {
            _updateTimer?.Stop();
            _hardwareService?.Dispose();
        }

        private bool CheckDiscordInstalled() => System.IO.File.Exists(@"C:\Users\" + Environment.UserName + @"\AppData\Local\Discord\Update.exe");
        private bool CheckTeamSpeakInstalled() => System.IO.File.Exists(@"C:\Program Files\TeamSpeak 3 Client\ts3client_win64.exe");
        private bool CheckGuildedInstalled() => System.IO.File.Exists(@"C:\Users\" + Environment.UserName + @"\AppData\Local\Programs\Guilded\Guilded.exe");
        private bool CheckVentriloInstalled() => System.IO.File.Exists(@"C:\Program Files (x86)\Ventrilo\Ventrilo.exe");
        private bool CheckMumbleInstalled() => System.IO.File.Exists(@"C:\Program Files\Mumble\mumble.exe");
        private bool CheckOBSInstalled() => System.IO.File.Exists(@"C:\Program Files\obs-studio\bin\64bit\obs64.exe");
        private bool CheckStreamlabsInstalled() => System.IO.File.Exists(@"C:\Program Files\Streamlabs OBS\Streamlabs OBS.exe");
        private bool CheckShadowPlayInstalled() => System.IO.File.Exists(@"C:\Program Files\NVIDIA Corporation\NVIDIA GeForce Experience\NVIDIA GeForce Experience.exe");
        private bool CheckMedalInstalled() => System.IO.File.Exists(@"C:\Users\" + Environment.UserName + @"\AppData\Local\Medal\app\Medal.exe");
        private bool CheckMSIAfterburnerInstalled() => System.IO.File.Exists(@"C:\Program Files (x86)\MSI Afterburner\MSIAfterburner.exe");
        private bool CheckGeForceExperienceInstalled() => System.IO.File.Exists(@"C:\Program Files\NVIDIA Corporation\NVIDIA GeForce Experience\NVIDIA GeForce Experience.exe");
        private bool CheckAMDAdrenalinInstalled() => System.IO.File.Exists(@"C:\Program Files\AMD\CNext\CNext\RadeonSoftware.exe");
        private bool CheckRazerCortexInstalled() => System.IO.File.Exists(@"C:\Program Files (x86)\Razer\Razer Cortex\RazerCortex.exe");
        private bool CheckRTSSInstalled() => System.IO.File.Exists(@"C:\Program Files (x86)\RivaTuner Statistics Server\RTSS.exe");

        private void LaunchApp(string appName)
        {
            try
            {
                if (appName == "XboxGameBar") { Process.Start(new ProcessStartInfo { FileName = "ms-gamebar://", UseShellExecute = true }); return; }
                var paths = new System.Collections.Generic.Dictionary<string, string>
                {
                    ["Discord"] = @"C:\Users\" + Environment.UserName + @"\AppData\Local\Discord\Update.exe",
                    ["TeamSpeak"] = @"C:\Program Files\TeamSpeak 3 Client\ts3client_win64.exe",
                    ["Guilded"] = @"C:\Users\" + Environment.UserName + @"\AppData\Local\Programs\Guilded\Guilded.exe",
                    ["Ventrilo"] = @"C:\Program Files (x86)\Ventrilo\Ventrilo.exe",
                    ["Mumble"] = @"C:\Program Files\Mumble\mumble.exe",
                    ["OBS"] = @"C:\Program Files\obs-studio\bin\64bit\obs64.exe",
                    ["Streamlabs"] = @"C:\Program Files\Streamlabs OBS\Streamlabs OBS.exe",
                    ["ShadowPlay"] = @"C:\Program Files\NVIDIA Corporation\NVIDIA GeForce Experience\NVIDIA GeForce Experience.exe",
                    ["Medal"] = @"C:\Users\" + Environment.UserName + @"\AppData\Local\Medal\app\Medal.exe",
                    ["MSIAfterburner"] = @"C:\Program Files (x86)\MSI Afterburner\MSIAfterburner.exe",
                    ["GeForceExperience"] = @"C:\Program Files\NVIDIA Corporation\NVIDIA GeForce Experience\NVIDIA GeForce Experience.exe",
                    ["AMDAdrenalin"] = @"C:\Program Files\AMD\CNext\CNext\RadeonSoftware.exe",
                    ["RazerCortex"] = @"C:\Program Files (x86)\Razer\Razer Cortex\RazerCortex.exe",
                    ["RTSS"] = @"C:\Program Files (x86)\RivaTuner Statistics Server\RTSS.exe"
                };
                if (paths.TryGetValue(appName, out var path) && System.IO.File.Exists(path))
                {
                    var args = appName == "Discord" ? "--processStart Discord.exe" : "";
                    Process.Start(new ProcessStartInfo { FileName = path, Arguments = args, UseShellExecute = true });
                }
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Failed to launch {appName}: {ex.Message}"); }
        }

        private void OpenUrl(string url)
        {
            try { Process.Start(new ProcessStartInfo { FileName = url, UseShellExecute = true }); }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Failed to open URL {url}: {ex.Message}"); }
        }

        private void EditWebShortcuts()
        {
            var editor = new Views.WebShortcutsEditorWindow();
            editor.Owner = System.Windows.Application.Current.MainWindow;
            if (editor.ShowDialog() == true && editor.WasSaved)
            {
                LoadWebShortcuts();
            }
        }

        private void LoadWebShortcuts()
        {
            WebShortcuts.Clear();
            var shortcuts = _webShortcutsService.LoadShortcuts();
            foreach (var shortcut in shortcuts)
            {
                WebShortcuts.Add(shortcut);
            }
        }

        private void OpenWebShortcut(object? parameter)
        {
            if (parameter is WebShortcut shortcut && !string.IsNullOrEmpty(shortcut.Url))
            {
                OpenUrl(shortcut.Url);
            }
        }
    }
}

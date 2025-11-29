using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using OMNIA.Models;
using OMNIA.Services;
using OMNIA.Utils;

namespace OMNIA.ViewModels
{
    public class PerformanceViewModel : INotifyPropertyChanged, IDisposable
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        private readonly GamingPerformanceService _performanceService;
        private readonly GameOptimizationService _optimizationService;
        private readonly GameLibraryService _libraryService;
        private readonly Dispatcher _dispatcher;
        private readonly Timer _monitoringTimer;
        private bool _isMonitoring;
        private bool _isDisposed;

        #region Properties - Hardware Profile

        private HardwareProfile? _hardwareProfile;
        public HardwareProfile? HardwareProfile
        {
            get => _hardwareProfile;
            set { _hardwareProfile = value; OnPropertyChanged(); OnPropertyChanged(nameof(HasHardwareProfile)); }
        }
        public bool HasHardwareProfile => HardwareProfile != null;

        private bool _isAnalyzingHardware;
        public bool IsAnalyzingHardware
        {
            get => _isAnalyzingHardware;
            set { _isAnalyzingHardware = value; OnPropertyChanged(); }
        }

        #endregion

        #region Properties - Real-time Performance

        private SystemPerformanceInfo _currentPerformance = new();
        public SystemPerformanceInfo CurrentPerformance
        {
            get => _currentPerformance;
            set { _currentPerformance = value; OnPropertyChanged(); }
        }

        private ObservableCollection<PerformanceDataPoint> _performanceHistory = new();
        public ObservableCollection<PerformanceDataPoint> PerformanceHistory
        {
            get => _performanceHistory;
            set { _performanceHistory = value; OnPropertyChanged(); }
        }

        // Live values for graphs
        public ObservableCollection<double> CpuHistory { get; } = new();
        public ObservableCollection<double> GpuHistory { get; } = new();
        public ObservableCollection<double> RamHistory { get; } = new();

        private bool _isMonitoringEnabled = true;
        public bool IsMonitoringEnabled
        {
            get => _isMonitoringEnabled;
            set
            {
                _isMonitoringEnabled = value;
                OnPropertyChanged();
                if (value) StartMonitoring(); else StopMonitoring();
            }
        }

        #endregion

        #region Properties - Game Optimization

        private ObservableCollection<GameOptimizationInfo> _gamesForOptimization = new();
        public ObservableCollection<GameOptimizationInfo> GamesForOptimization
        {
            get => _gamesForOptimization;
            set { _gamesForOptimization = value; OnPropertyChanged(); }
        }

        private GameOptimizationInfo? _selectedGame;
        public GameOptimizationInfo? SelectedGame
        {
            get => _selectedGame;
            set
            {
                _selectedGame = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(HasSelectedGame));
                OnPropertyChanged(nameof(SelectedGameSettings));
                UpdateProfileCards();
            }
        }
        public bool HasSelectedGame => SelectedGame != null;

        public GraphicsSettings? SelectedGameSettings => SelectedGame?.GetSettingsForProfile(SelectedProfile);

        private OptimizationProfile _selectedProfile = OptimizationProfile.Recommended;
        public OptimizationProfile SelectedProfile
        {
            get => _selectedProfile;
            set
            {
                _selectedProfile = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(SelectedGameSettings));
                UpdateProfileCards();
            }
        }

        private ObservableCollection<OptimizationProfileCard> _profileCards = new();
        public ObservableCollection<OptimizationProfileCard> ProfileCards
        {
            get => _profileCards;
            set { _profileCards = value; OnPropertyChanged(); }
        }

        private bool _isOptimizing;
        public bool IsOptimizing
        {
            get => _isOptimizing;
            set { _isOptimizing = value; OnPropertyChanged(); }
        }

        private string _optimizationStatus = string.Empty;
        public string OptimizationStatus
        {
            get => _optimizationStatus;
            set { _optimizationStatus = value; OnPropertyChanged(); }
        }

        #endregion

        #region Properties - Quick Optimizations

        private ObservableCollection<QuickOptimizationAction> _quickOptimizations = new();
        public ObservableCollection<QuickOptimizationAction> QuickOptimizations
        {
            get => _quickOptimizations;
            set { _quickOptimizations = value; OnPropertyChanged(); }
        }

        private ObservableCollection<OptimizationRecommendation> _recommendations = new();
        public ObservableCollection<OptimizationRecommendation> Recommendations
        {
            get => _recommendations;
            set { _recommendations = value; OnPropertyChanged(); }
        }

        private bool _isRunningQuickOptimize;
        public bool IsRunningQuickOptimize
        {
            get => _isRunningQuickOptimize;
            set { _isRunningQuickOptimize = value; OnPropertyChanged(); }
        }

        #endregion

        #region Properties - UI State

        private string _statusText = "Ready to optimize your gaming experience";
        public string StatusText
        {
            get => _statusText;
            set { _statusText = value; OnPropertyChanged(); }
        }

        private int _selectedTabIndex;
        public int SelectedTabIndex
        {
            get => _selectedTabIndex;
            set { _selectedTabIndex = value; OnPropertyChanged(); }
        }

        private bool _showGameOptimizer = true;
        public bool ShowGameOptimizer
        {
            get => _showGameOptimizer;
            set { _showGameOptimizer = value; OnPropertyChanged(); }
        }

        private string _searchText = string.Empty;
        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
                FilterGames();
            }
        }

        #endregion

        #region Commands

        public ICommand AnalyzeHardwareCommand { get; }
        public ICommand RefreshGamesCommand { get; }
        public ICommand SelectGameCommand { get; }
        public ICommand SelectProfileCommand { get; }
        public ICommand OptimizeGameCommand { get; }
        public ICommand OptimizeAllGamesCommand { get; }
        public ICommand QuickOptimizeCommand { get; }
        public ICommand ToggleOptimizationCommand { get; }
        public ICommand ApplyRecommendationCommand { get; }
        public ICommand RestoreDefaultsCommand { get; }
        public ICommand RunBenchmarkCommand { get; }
        public ICommand ToggleMonitoringCommand { get; }

        #endregion

        public PerformanceViewModel()
        {
            _performanceService = new GamingPerformanceService();
            _optimizationService = new GameOptimizationService();
            _libraryService = new GameLibraryService();
            _dispatcher = Application.Current.Dispatcher;

            // Initialize commands
            AnalyzeHardwareCommand = new RelayCommand(async _ => await AnalyzeHardware());
            RefreshGamesCommand = new RelayCommand(async _ => await LoadGamesForOptimization());
            SelectGameCommand = new RelayCommand(param => SelectGame(param as GameOptimizationInfo));
            SelectProfileCommand = new RelayCommand(param => SelectProfile(param));
            OptimizeGameCommand = new RelayCommand(async _ => await OptimizeSelectedGame(), _ => HasSelectedGame);
            OptimizeAllGamesCommand = new RelayCommand(async _ => await OptimizeAllGames());
            QuickOptimizeCommand = new RelayCommand(async _ => await RunQuickOptimization());
            ToggleOptimizationCommand = new RelayCommand(async param => await ToggleQuickOptimization(param as QuickOptimizationAction));
            ApplyRecommendationCommand = new RelayCommand(async param => await ApplyRecommendation(param as OptimizationRecommendation));
            RestoreDefaultsCommand = new RelayCommand(async _ => await RestoreDefaults());
            RunBenchmarkCommand = new RelayCommand(async _ => await RunBenchmark());
            ToggleMonitoringCommand = new RelayCommand(_ => IsMonitoringEnabled = !IsMonitoringEnabled);

            // Initialize profile cards
            InitializeProfileCards();

            // Start monitoring timer (every second)
            _monitoringTimer = new Timer(MonitoringCallback, null, Timeout.Infinite, Timeout.Infinite);

            // Initialize on load
            Task.Run(async () =>
            {
                await Task.Delay(500);
                await Initialize();
            });
        }

        private async Task Initialize()
        {
            await AnalyzeHardware();
            await LoadGamesForOptimization();
            LoadQuickOptimizations();
            StartMonitoring();
        }

        #region Hardware Analysis

        private async Task AnalyzeHardware()
        {
            IsAnalyzingHardware = true;
            StatusText = "Analyzing your hardware...";

            try
            {
                HardwareProfile = await _optimizationService.AnalyzeHardwareAsync(true);
                StatusText = $"Hardware analysis complete - {HardwareProfile.TierName} Gaming System";

                // Refresh recommendations based on new hardware profile
                await UpdateRecommendations();
            }
            catch (Exception ex)
            {
                StatusText = $"Hardware analysis failed: {ex.Message}";
            }
            finally
            {
                IsAnalyzingHardware = false;
            }
        }

        #endregion

        #region Real-time Monitoring

        private void StartMonitoring()
        {
            if (_isMonitoring) return;
            _isMonitoring = true;
            _monitoringTimer.Change(0, 1000); // Start immediately, repeat every second
        }

        private void StopMonitoring()
        {
            _isMonitoring = false;
            _monitoringTimer.Change(Timeout.Infinite, Timeout.Infinite);
        }

        private void MonitoringCallback(object? state)
        {
            if (!_isMonitoring || _isDisposed) return;

            try
            {
                var performance = _performanceService.GetCurrentPerformance();

                _dispatcher.Invoke(() =>
                {
                    CurrentPerformance = performance;

                    // Update history for graphs (keep last 60 samples = 1 minute)
                    CpuHistory.Add(performance.CpuUsage);
                    GpuHistory.Add(performance.GpuUsage);
                    RamHistory.Add(performance.RamUsage);

                    while (CpuHistory.Count > 60) CpuHistory.RemoveAt(0);
                    while (GpuHistory.Count > 60) GpuHistory.RemoveAt(0);
                    while (RamHistory.Count > 60) RamHistory.RemoveAt(0);
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Monitoring error: {ex.Message}");
            }
        }

        #endregion

        #region Game Optimization

        private async Task LoadGamesForOptimization()
        {
            StatusText = "Loading games from library...";

            try
            {
                var games = _libraryService.GetAllGames();
                var hardware = HardwareProfile ?? await _optimizationService.AnalyzeHardwareAsync();

                var optimizations = new List<GameOptimizationInfo>();

                foreach (var game in games.Where(g => !string.IsNullOrEmpty(g.InstallPath)))
                {
                    var opt = _optimizationService.GenerateOptimalSettings(game, hardware);
                    optimizations.Add(opt);
                }

                _dispatcher.Invoke(() =>
                {
                    GamesForOptimization = new ObservableCollection<GameOptimizationInfo>(
                        optimizations.OrderBy(g => g.GameName));

                    StatusText = $"Found {GamesForOptimization.Count} games ready for optimization";
                });
            }
            catch (Exception ex)
            {
                StatusText = $"Failed to load games: {ex.Message}";
            }
        }

        private void FilterGames()
        {
            // Filter is applied through binding with CollectionViewSource
            // This triggers the filter to be re-evaluated
            OnPropertyChanged(nameof(GamesForOptimization));
        }

        private void SelectGame(GameOptimizationInfo? game)
        {
            SelectedGame = game;
            if (game != null)
            {
                StatusText = $"Selected: {game.GameName}";
            }
        }

        private void SelectProfile(object? param)
        {
            if (param is OptimizationProfile profile)
            {
                SelectedProfile = profile;
            }
            else if (param is string profileName && Enum.TryParse<OptimizationProfile>(profileName, out var parsed))
            {
                SelectedProfile = parsed;
            }

            UpdateProfileCards();
        }

        private void InitializeProfileCards()
        {
            ProfileCards = new ObservableCollection<OptimizationProfileCard>
            {
                new()
                {
                    Profile = OptimizationProfile.Performance,
                    Name = "Performance",
                    Description = "Maximum FPS for competitive gaming. Lower visual quality, higher frame rates.",
                    Icon = "⚡",
                    Color = "#F44336",
                    IsSelected = false
                },
                new()
                {
                    Profile = OptimizationProfile.Balanced,
                    Name = "Balanced",
                    Description = "Sweet spot between performance and visuals. Great for most gamers.",
                    Icon = "⚖️",
                    Color = "#2196F3",
                    IsSelected = false
                },
                new()
                {
                    Profile = OptimizationProfile.Quality,
                    Name = "Quality",
                    Description = "Best visual experience. Higher quality settings, lower frame rates.",
                    Icon = "✨",
                    Color = "#9C27B0",
                    IsSelected = false
                },
                new()
                {
                    Profile = OptimizationProfile.Recommended,
                    Name = "OMNIA Recommended",
                    Description = "AI-optimized settings based on your hardware. Best of both worlds.",
                    Icon = "🎯",
                    Color = "#4CAF50",
                    IsSelected = true
                }
            };
        }

        private void UpdateProfileCards()
        {
            foreach (var card in ProfileCards)
            {
                card.IsSelected = card.Profile == SelectedProfile;

                // Update estimated FPS if we have a selected game
                if (SelectedGame != null)
                {
                    card.EstimatedFps = card.Profile switch
                    {
                        OptimizationProfile.Performance => SelectedGame.EstimatedFpsPerformance,
                        OptimizationProfile.Balanced => SelectedGame.EstimatedFpsBalanced,
                        OptimizationProfile.Quality => SelectedGame.EstimatedFpsQuality,
                        OptimizationProfile.Recommended => SelectedGame.EstimatedFpsRecommended,
                        _ => 60
                    };

                    card.QualityLevel = card.Profile switch
                    {
                        OptimizationProfile.Performance => "Low-Medium",
                        OptimizationProfile.Balanced => "Medium-High",
                        OptimizationProfile.Quality => "High-Ultra",
                        OptimizationProfile.Recommended => GetRecommendedQualityLevel(),
                        _ => "Medium"
                    };
                }
            }
        }

        private string GetRecommendedQualityLevel()
        {
            if (HardwareProfile == null) return "Medium";
            return HardwareProfile.Tier switch
            {
                HardwareTier.Ultra => "Ultra",
                HardwareTier.High => "High-Ultra",
                HardwareTier.Medium => "Medium-High",
                HardwareTier.Low => "Low-Medium",
                _ => "Medium"
            };
        }

        private async Task OptimizeSelectedGame()
        {
            if (SelectedGame == null) return;

            IsOptimizing = true;
            OptimizationStatus = $"Optimizing {SelectedGame.GameName}...";
            StatusText = OptimizationStatus;
            SelectedGame.IsOptimizing = true;

            try
            {
                var result = await _optimizationService.ApplyOptimizationAsync(SelectedGame, SelectedProfile);

                if (result.Success)
                {
                    OptimizationStatus = result.Message;
                    StatusText = $"✓ {SelectedGame.GameName} optimized with {SelectedProfile} settings";

                    // Show success message with details
                    var message = $"Successfully optimized {SelectedGame.GameName}!\n\n" +
                                 $"Profile: {SelectedProfile}\n" +
                                 $"Settings changed: {result.SettingsChanged}\n" +
                                 (result.BackupPath != null ? $"Backup saved to: {result.BackupPath}\n" : "") +
                                 $"\nThe game will use these settings next time you play.";

                    MessageBox.Show(message, "Optimization Complete", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    OptimizationStatus = result.Message;
                    StatusText = $"⚠ Optimization info: {result.Message}";

                    // Show recommendations if we couldn't auto-apply
                    if (result.Changes.Any())
                    {
                        var recommendations = string.Join("\n", result.Changes.Select(c => $"• {c.SettingName}: {c.NewValue}"));
                        MessageBox.Show(
                            $"Recommended settings for {SelectedGame.GameName}:\n\n{recommendations}\n\nApply these settings in the game's graphics menu.",
                            "Recommended Settings",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                OptimizationStatus = $"Error: {ex.Message}";
                StatusText = $"✗ Failed to optimize {SelectedGame.GameName}";
            }
            finally
            {
                SelectedGame.IsOptimizing = false;
                IsOptimizing = false;
            }
        }

        private async Task OptimizeAllGames()
        {
            if (!GamesForOptimization.Any()) return;

            var result = MessageBox.Show(
                $"This will optimize {GamesForOptimization.Count} games with the {SelectedProfile} profile.\n\nContinue?",
                "Optimize All Games",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes) return;

            IsOptimizing = true;
            int optimized = 0;
            int failed = 0;

            foreach (var game in GamesForOptimization)
            {
                StatusText = $"Optimizing {game.GameName}... ({optimized + failed + 1}/{GamesForOptimization.Count})";
                game.IsOptimizing = true;

                try
                {
                    var optResult = await _optimizationService.ApplyOptimizationAsync(game, SelectedProfile);
                    if (optResult.Success) optimized++;
                    else failed++;
                }
                catch
                {
                    failed++;
                }
                finally
                {
                    game.IsOptimizing = false;
                }
            }

            IsOptimizing = false;
            StatusText = $"Optimization complete: {optimized} optimized, {failed} need manual configuration";

            MessageBox.Show(
                $"Batch optimization complete!\n\n✓ {optimized} games optimized\n⚠ {failed} games need manual configuration",
                "Batch Optimization Complete",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private async Task RestoreDefaults()
        {
            if (SelectedGame == null) return;

            var result = MessageBox.Show(
                $"Restore {SelectedGame.GameName} to default settings?\n\nThis will remove all OMNIA optimizations.",
                "Restore Defaults",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes) return;

            var success = await _optimizationService.RestoreBackupAsync(SelectedGame.GameName);
            if (success)
            {
                SelectedGame.IsOptimized = false;
                SelectedGame.AppliedSettings = null;
                StatusText = $"Restored {SelectedGame.GameName} to default settings";
            }
            else
            {
                MessageBox.Show("No backup found or restore failed.", "Restore Failed", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        #endregion

        #region Quick Optimizations

        private void LoadQuickOptimizations()
        {
            var optimizations = _optimizationService.GetQuickOptimizations();

            foreach (var opt in optimizations)
            {
                // Check current status
                if (opt.CheckStatus != null)
                {
                    opt.IsEnabled = opt.CheckStatus();
                }
            }

            _dispatcher.Invoke(() =>
            {
                QuickOptimizations = new ObservableCollection<QuickOptimizationAction>(optimizations);
            });
        }

        private async Task ToggleQuickOptimization(QuickOptimizationAction? action)
        {
            if (action == null) return;

            action.IsApplying = true;

            await Task.Run(() =>
            {
                try
                {
                    if (action.IsEnabled && action.DisableAction != null)
                    {
                        action.DisableAction();
                        action.IsEnabled = false;
                    }
                    else if (!action.IsEnabled && action.EnableAction != null)
                    {
                        action.EnableAction();
                        action.IsEnabled = true;
                    }
                }
                catch (Exception ex)
                {
                    _dispatcher.Invoke(() =>
                    {
                        StatusText = $"Failed to toggle {action.Name}: {ex.Message}";
                    });
                }
            });

            action.IsApplying = false;
            StatusText = $"{action.Name} {(action.IsEnabled ? "enabled" : "disabled")}";
        }

        private async Task RunQuickOptimization()
        {
            IsRunningQuickOptimize = true;
            StatusText = "Running quick optimization...";

            try
            {
                var result = await _performanceService.RunQuickOptimization();

                StatusText = result.Message;

                var details = $"Quick Optimization Results:\n\n" +
                             $"• {result.OptimizationsApplied} optimizations applied\n" +
                             $"• {result.ProcessesClosed} background processes closed\n" +
                             $"• {result.MemoryFreedFormatted}\n" +
                             $"• Estimated performance gain: +{result.EstimatedPerformanceGain}%\n\n" +
                             "Actions taken:\n" + string.Join("\n", result.Actions.Select(a => $"• {a}"));

                MessageBox.Show(details, "Quick Optimization Complete", MessageBoxButton.OK, MessageBoxImage.Information);

                // Refresh quick optimizations status
                LoadQuickOptimizations();

                // Refresh recommendations
                await UpdateRecommendations();
            }
            catch (Exception ex)
            {
                StatusText = $"Quick optimization failed: {ex.Message}";
            }
            finally
            {
                IsRunningQuickOptimize = false;
            }
        }

        private async Task UpdateRecommendations()
        {
            await Task.Run(() =>
            {
                var recs = _performanceService.GetRecommendations(CurrentPerformance);

                _dispatcher.Invoke(() =>
                {
                    Recommendations = new ObservableCollection<OptimizationRecommendation>(recs);
                });
            });
        }

        private async Task ApplyRecommendation(OptimizationRecommendation? recommendation)
        {
            if (recommendation == null || recommendation.ApplyAction == null) return;

            recommendation.IsApplying = true;

            await Task.Run(() =>
            {
                try
                {
                    recommendation.ApplyAction();
                    recommendation.IsApplied = true;
                }
                catch (Exception ex)
                {
                    _dispatcher.Invoke(() =>
                    {
                        StatusText = $"Failed to apply: {ex.Message}";
                    });
                }
            });

            recommendation.IsApplying = false;
            StatusText = $"Applied: {recommendation.Title}";

            // Refresh recommendations
            await UpdateRecommendations();
        }

        private async Task RunBenchmark()
        {
            StatusText = "Benchmark feature coming soon!";
            await Task.CompletedTask;
        }

        #endregion

        public void Dispose()
        {
            if (_isDisposed) return;
            _isDisposed = true;

            StopMonitoring();
            _monitoringTimer.Dispose();
            _performanceService.Dispose();
        }
    }
}

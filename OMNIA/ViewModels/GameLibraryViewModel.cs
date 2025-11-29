using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using OMNIA.Models;
using OMNIA.Services;
using OMNIA.Utils;

namespace OMNIA.ViewModels
{
    public class GameLibraryViewModel : ViewModelBase
    {
        private readonly GameLibraryService _gameService;
        private readonly GamePreferencesService _preferencesService;
        private readonly GamePlayHistoryService _playHistoryService;
        private readonly Dispatcher _dispatcher;
        private ObservableCollection<GameInfo> _allGames = new ObservableCollection<GameInfo>();

        public ObservableCollection<GameInfo> Games { get; } = new ObservableCollection<GameInfo>();
        public ObservableCollection<GameGroup> GroupedGames { get; } = new ObservableCollection<GameGroup>();

        private bool _isLoading = true;
        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        private string _statusText = "Loading games...";
        public string StatusText
        {
            get => _statusText;
            set => SetProperty(ref _statusText, value);
        }

        private int _totalGames;
        public int TotalGames
        {
            get => _totalGames;
            set => SetProperty(ref _totalGames, value);
        }

        private GameLauncher? _selectedLauncher = null;
        public GameLauncher? SelectedLauncher
        {
            get => _selectedLauncher;
            set
            {
                if (SetProperty(ref _selectedLauncher, value))
                {
                    FilterGames();
                    UpdateFilterButtonStates();
                }
            }
        }

        private bool _showFavoritesOnly = false;
        public bool ShowFavoritesOnly
        {
            get => _showFavoritesOnly;
            set
            {
                if (SetProperty(ref _showFavoritesOnly, value))
                {
                    FilterGames();
                    UpdateFilterButtonStates();
                }
            }
        }

        // Game Library Filter Toggle
        private bool _showAllGames = false;
        public bool ShowAllGames
        {
            get => _showAllGames;
            set
            {
                if (SetProperty(ref _showAllGames, value))
                {
                    FilterGames();
                }
            }
        }

        // Track which platforms are installed
        public HashSet<GameLauncher> InstalledLaunchers { get; } = new HashSet<GameLauncher>();

        // Platform installation status properties for binding
        public bool IsSteamInstalled => InstalledLaunchers.Contains(GameLauncher.Steam);
        public bool IsEpicInstalled => InstalledLaunchers.Contains(GameLauncher.EpicGames);
        public bool IsGogInstalled => InstalledLaunchers.Contains(GameLauncher.GOG);
        public bool IsXboxInstalled => InstalledLaunchers.Contains(GameLauncher.Xbox);
        public bool IsOriginInstalled => InstalledLaunchers.Contains(GameLauncher.Origin);
        public bool IsUbisoftInstalled => InstalledLaunchers.Contains(GameLauncher.Ubisoft);
        public bool IsBattleNetInstalled => InstalledLaunchers.Contains(GameLauncher.BattleNet);
        public bool IsRockstarInstalled => InstalledLaunchers.Contains(GameLauncher.Rockstar);
        public bool IsRiotClientInstalled => InstalledLaunchers.Contains(GameLauncher.RiotClient);
        public bool IsParadoxInstalled => InstalledLaunchers.Contains(GameLauncher.Paradox);
        public bool IsAmazonGamesInstalled => InstalledLaunchers.Contains(GameLauncher.AmazonGames);
        public bool IsItchInstalled => InstalledLaunchers.Contains(GameLauncher.Itch);
        public bool IsHumbleInstalled => InstalledLaunchers.Contains(GameLauncher.Humble);

        public enum ViewMode
        {
            Grouped,
            Grid,
            List
        }

        private ViewMode _currentViewMode = ViewMode.Grid;
        public ViewMode CurrentViewMode
        {
            get => _currentViewMode;
            set
            {
                if (SetProperty(ref _currentViewMode, value))
                {
                    OnPropertyChanged(nameof(IsGroupedView));
                    OnPropertyChanged(nameof(IsGridView));
                    OnPropertyChanged(nameof(IsListView));
                    OnPropertyChanged(nameof(IsGroupedViewActive));
                    OnPropertyChanged(nameof(IsGridViewActive));
                    OnPropertyChanged(nameof(IsListViewActive));
                }
            }
        }

        public bool IsGroupedView => _currentViewMode == ViewMode.Grouped;
        public bool IsGridView => _currentViewMode == ViewMode.Grid;
        public bool IsListView => _currentViewMode == ViewMode.List;
        public bool IsGroupedViewActive => _currentViewMode == ViewMode.Grouped;
        public bool IsGridViewActive => _currentViewMode == ViewMode.Grid;
        public bool IsListViewActive => _currentViewMode == ViewMode.List;

        // Properties to track active filter button
        public bool IsAllActive => !SelectedLauncher.HasValue && !ShowFavoritesOnly;
        public bool IsFavoritesActive => ShowFavoritesOnly;
        public bool IsSteamActive => SelectedLauncher == GameLauncher.Steam;
        public bool IsEpicActive => SelectedLauncher == GameLauncher.EpicGames;
        public bool IsGogActive => SelectedLauncher == GameLauncher.GOG;
        public bool IsXboxActive => SelectedLauncher == GameLauncher.Xbox;
        public bool IsOriginActive => SelectedLauncher == GameLauncher.Origin;
        public bool IsUbisoftActive => SelectedLauncher == GameLauncher.Ubisoft;
        public bool IsBattleNetActive => SelectedLauncher == GameLauncher.BattleNet;
        public bool IsRockstarActive => SelectedLauncher == GameLauncher.Rockstar;
        public bool IsRiotClientActive => SelectedLauncher == GameLauncher.RiotClient;
        public bool IsParadoxActive => SelectedLauncher == GameLauncher.Paradox;
        public bool IsAmazonGamesActive => SelectedLauncher == GameLauncher.AmazonGames;
        public bool IsItchActive => SelectedLauncher == GameLauncher.Itch;
        public bool IsHumbleActive => SelectedLauncher == GameLauncher.Humble;

        public RelayCommand LaunchGameCommand { get; }
        public RelayCommand FilterCommand { get; }
        public RelayCommand ToggleViewCommand { get; }
        public RelayCommand ToggleFavoriteCommand { get; }
        public RelayCommand ToggleGameFilterCommand { get; }

        public GameLibraryViewModel()
        {
            _gameService = new GameLibraryService();
            _preferencesService = new GamePreferencesService();
            _playHistoryService = new GamePlayHistoryService();
            _dispatcher = Dispatcher.CurrentDispatcher;

            LaunchGameCommand = new RelayCommand(LaunchGame);
            FilterCommand = new RelayCommand(FilterByLauncher);
            ToggleViewCommand = new RelayCommand(ToggleView);
            ToggleFavoriteCommand = new RelayCommand(ToggleFavorite);
            ToggleGameFilterCommand = new RelayCommand(_ => ShowAllGames = !ShowAllGames);

            // Detect installed platforms
            DetectInstalledPlatforms();

            // Load games asynchronously
            Task.Run(() => LoadGames());
        }

        private void ToggleView(object? parameter)
        {
            if (parameter is string viewType)
            {
                CurrentViewMode = viewType switch
                {
                    "Grouped" => ViewMode.Grouped,
                    "Grid" => ViewMode.Grid,
                    "List" => ViewMode.List,
                    _ => ViewMode.Grouped
                };
            }
        }

        private void FilterByLauncher(object? parameter)
        {
            if (parameter is string launcherName)
            {
                if (launcherName == "All")
                {
                    SelectedLauncher = null;
                    ShowFavoritesOnly = false;
                }
                else if (launcherName == "Favorites")
                {
                    SelectedLauncher = null;
                    ShowFavoritesOnly = true;
                }
                else if (Enum.TryParse<GameLauncher>(launcherName, out var launcher))
                {
                    SelectedLauncher = launcher;
                    ShowFavoritesOnly = false;
                }
            }
        }

        private void FilterGames()
        {
            Games.Clear();
            GroupedGames.Clear();

            IEnumerable<GameInfo> filteredGames = _allGames;

            // Filter by installed platforms only when ShowAllGames is FALSE
            if (!ShowAllGames && InstalledLaunchers.Any())
            {
                filteredGames = filteredGames.Where(g => InstalledLaunchers.Contains(g.Launcher));
            }

            // Filter by launcher if selected
            if (SelectedLauncher.HasValue)
            {
                filteredGames = filteredGames.Where(g => g.Launcher == SelectedLauncher.Value);
            }

            // Filter by favorites if selected
            if (ShowFavoritesOnly)
            {
                filteredGames = filteredGames.Where(g => g.IsFavorite);
            }

            // Sort alphabetically by game name
            var sortedGames = filteredGames.OrderBy(g => g.Name).ToList();

            // Group by first letter
            var grouped = sortedGames.GroupBy(g => char.ToUpper(g.Name.FirstOrDefault()).ToString())
                                    .OrderBy(g => g.Key);

            foreach (var group in grouped)
            {
                var gameGroup = new GameGroup
                {
                    Letter = string.IsNullOrEmpty(group.Key) ? "#" : group.Key,
                    Games = group.ToList()
                };
                GroupedGames.Add(gameGroup);
            }

            // Also keep flat list for backward compatibility
            foreach (var game in sortedGames)
            {
                Games.Add(game);
            }

            TotalGames = Games.Count;
            StatusText = SelectedLauncher.HasValue
                ? $"{TotalGames} {SelectedLauncher.Value} games"
                : $"{TotalGames} games found";
        }

        private void UpdateFilterButtonStates()
        {
            OnPropertyChanged(nameof(IsAllActive));
            OnPropertyChanged(nameof(IsFavoritesActive));
            OnPropertyChanged(nameof(IsSteamActive));
            OnPropertyChanged(nameof(IsEpicActive));
            OnPropertyChanged(nameof(IsGogActive));
            OnPropertyChanged(nameof(IsXboxActive));
            OnPropertyChanged(nameof(IsOriginActive));
            OnPropertyChanged(nameof(IsUbisoftActive));
            OnPropertyChanged(nameof(IsBattleNetActive));
            OnPropertyChanged(nameof(IsRockstarActive));
            OnPropertyChanged(nameof(IsRiotClientActive));
            OnPropertyChanged(nameof(IsParadoxActive));
            OnPropertyChanged(nameof(IsAmazonGamesActive));
            OnPropertyChanged(nameof(IsItchActive));
            OnPropertyChanged(nameof(IsHumbleActive));
        }

        private void LoadGames()
        {
            try
            {
                var games = _gameService.GetAllGames();

                // Load saved favorites
                var favoriteGames = _preferencesService.LoadFavorites();

                // Load images on background thread
                foreach (var game in games)
                {
                    // Apply favorite status
                    if (favoriteGames.Contains(game.Name))
                    {
                        game.IsFavorite = true;
                    }

                    // Load cover image if available
                    if (!string.IsNullOrEmpty(game.CoverImagePath) && File.Exists(game.CoverImagePath))
                    {
                        try
                        {
                            var bitmap = new BitmapImage();
                            bitmap.BeginInit();
                            bitmap.CacheOption = BitmapCacheOption.OnLoad;
                            bitmap.UriSource = new Uri(game.CoverImagePath, UriKind.Absolute);
                            bitmap.DecodePixelWidth = 200; // Reduce memory usage
                            bitmap.EndInit();
                            bitmap.Freeze();
                            game.CoverImage = bitmap;
                        }
                        catch (Exception imgEx)
                        {
                            // Use placeholder if image fails to load
                            System.Diagnostics.Debug.WriteLine($"Failed to load image for {game.Name}: {imgEx.Message}");
                            game.CoverImage = null;
                        }
                    }
                }

                _dispatcher.Invoke(() =>
                {
                    _allGames.Clear();
                    Games.Clear();

                    foreach (var game in games)
                    {
                        _allGames.Add(game);
                        Games.Add(game);
                    }

                    TotalGames = Games.Count;
                    StatusText = $"{TotalGames} games found";
                    IsLoading = false;
                });
            }
            catch (Exception ex)
            {
                _dispatcher.Invoke(() =>
                {
                    StatusText = $"Error loading games: {ex.Message}";
                    IsLoading = false;
                });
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

                    // Start monitoring the game process
                    GameProcessMonitoringService.Instance.StartMonitoring(game);

                    // Notify that a game was launched (triggers Dashboard update)
                    GameLaunchEventService.Instance.NotifyGameLaunched();

                    // Launch game using its launch command
                    if (!string.IsNullOrEmpty(game.LaunchCommand))
                    {
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = game.LaunchCommand,
                            UseShellExecute = true
                        });
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Failed to launch game: {ex.Message}");
                }
            }
        }

        private void DetectInstalledPlatforms()
        {
            try
            {
                // Initialize services to detect installed platforms
                var steamService = new SteamLibraryService();
                var epicService = new EpicGamesService();
                var gogService = new GOGLibraryService();
                var xboxService = new XboxLibraryService();
                var originService = new OriginLibraryService();
                var ubisoftService = new UbisoftLibraryService();
                var battleNetService = new BattleNetLibraryService();
                var rockstarService = new RockstarLibraryService();
                var riotService = new RiotLibraryService();

                // Check each platform and add to installed list
                if (steamService.IsSteamInstalled())
                    InstalledLaunchers.Add(GameLauncher.Steam);

                if (epicService.IsEpicInstalled())
                    InstalledLaunchers.Add(GameLauncher.EpicGames);

                if (gogService.IsGOGInstalled())
                    InstalledLaunchers.Add(GameLauncher.GOG);

                if (xboxService.IsXboxInstalled())
                    InstalledLaunchers.Add(GameLauncher.Xbox);

                if (originService.IsOriginInstalled())
                    InstalledLaunchers.Add(GameLauncher.Origin);

                if (ubisoftService.IsUbisoftInstalled())
                    InstalledLaunchers.Add(GameLauncher.Ubisoft);

                // Use proper services for these platforms
                if (battleNetService.IsBattleNetInstalled())
                    InstalledLaunchers.Add(GameLauncher.BattleNet);

                if (rockstarService.IsRockstarInstalled())
                    InstalledLaunchers.Add(GameLauncher.Rockstar);

                if (riotService.IsRiotInstalled())
                    InstalledLaunchers.Add(GameLauncher.RiotClient);

                // Check other platforms (using basic path checking)
                if (Directory.Exists(@"C:\Program Files (x86)\Paradox Interactive") || Directory.Exists(@"C:\Program Files\Paradox Interactive"))
                    InstalledLaunchers.Add(GameLauncher.Paradox);

                if (Directory.Exists(@"C:\Program Files\Amazon Games") || Directory.Exists(@"C:\Users\" + Environment.UserName + @"\AppData\Local\Amazon Games"))
                    InstalledLaunchers.Add(GameLauncher.AmazonGames);

                if (Directory.Exists(@"C:\Users\" + Environment.UserName + @"\AppData\Local\itch") || Directory.Exists(@"C:\Program Files\itch"))
                    InstalledLaunchers.Add(GameLauncher.Itch);

                if (Directory.Exists(@"C:\Program Files\Humble App") || Directory.Exists(@"C:\Users\" + Environment.UserName + @"\AppData\Local\Programs\Humble"))
                    InstalledLaunchers.Add(GameLauncher.Humble);

                // Notify property changes for all platform installation status
                OnPropertyChanged(nameof(IsSteamInstalled));
                OnPropertyChanged(nameof(IsEpicInstalled));
                OnPropertyChanged(nameof(IsGogInstalled));
                OnPropertyChanged(nameof(IsXboxInstalled));
                OnPropertyChanged(nameof(IsOriginInstalled));
                OnPropertyChanged(nameof(IsUbisoftInstalled));
                OnPropertyChanged(nameof(IsBattleNetInstalled));
                OnPropertyChanged(nameof(IsRockstarInstalled));
                OnPropertyChanged(nameof(IsRiotClientInstalled));
                OnPropertyChanged(nameof(IsParadoxInstalled));
                OnPropertyChanged(nameof(IsAmazonGamesInstalled));
                OnPropertyChanged(nameof(IsItchInstalled));
                OnPropertyChanged(nameof(IsHumbleInstalled));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error detecting installed platforms: {ex.Message}");
            }
        }

        private void ToggleFavorite(object? parameter)
        {
            if (parameter is GameInfo game)
            {
                // Toggle the favorite status (GameInfo will handle UI notification)
                game.IsFavorite = !game.IsFavorite;

                // Save the updated favorites to persist across sessions
                _preferencesService.ToggleFavorite(game.Name, game.IsFavorite);
            }
        }
    }
}

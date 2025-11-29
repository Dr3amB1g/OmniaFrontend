using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Threading;
using OMNIA.Models;
using OMNIA.Services;
using OMNIA.Utils;

namespace OMNIA.ViewModels
{
    public class ModAssistantViewModel : ViewModelBase
    {
        private readonly GameLibraryService _gameService;
        private readonly ModManagerDetectionService _modDetectionService;
        private readonly Dispatcher _dispatcher;

        // Collections
        public ObservableCollection<InstalledModManager> ModManagers { get; } = new ObservableCollection<InstalledModManager>();
        public ObservableCollection<GameInfo> Games { get; } = new ObservableCollection<GameInfo>();
        public ObservableCollection<ModInfo> AvailableMods { get; } = new ObservableCollection<ModInfo>();
        public ObservableCollection<ModInfo> InstalledMods { get; } = new ObservableCollection<ModInfo>();
        public ObservableCollection<ModInfo> FilteredMods { get; } = new ObservableCollection<ModInfo>();

        // Loading state
        private bool _isLoading = true;
        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        private string _statusText = "Detecting mod managers...";
        public string StatusText
        {
            get => _statusText;
            set => SetProperty(ref _statusText, value);
        }

        // Selected game
        private GameInfo? _selectedGame;
        public GameInfo? SelectedGame
        {
            get => _selectedGame;
            set
            {
                if (SetProperty(ref _selectedGame, value))
                {
                    OnGameSelected();
                }
            }
        }

        // Selected mod manager
        private InstalledModManager? _selectedModManager;
        public InstalledModManager? SelectedModManager
        {
            get => _selectedModManager;
            set
            {
                if (SetProperty(ref _selectedModManager, value))
                {
                    OnModManagerSelected();
                }
            }
        }

        // Selected category filter
        private ModCategory _selectedCategory = ModCategory.All;
        public ModCategory SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                if (SetProperty(ref _selectedCategory, value))
                {
                    FilterMods();
                }
            }
        }

        // Search text
        private string _searchText = string.Empty;
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                {
                    FilterMods();
                }
            }
        }

        // Stats
        private int _totalModsInstalled;
        public int TotalModsInstalled
        {
            get => _totalModsInstalled;
            set => SetProperty(ref _totalModsInstalled, value);
        }

        private int _enabledModsCount;
        public int EnabledModsCount
        {
            get => _enabledModsCount;
            set => SetProperty(ref _enabledModsCount, value);
        }

        private int _modManagersFound;
        public int ModManagersFound
        {
            get => _modManagersFound;
            set => SetProperty(ref _modManagersFound, value);
        }

        // Warning visibility
        private bool _showBanWarning = true;
        public bool ShowBanWarning
        {
            get => _showBanWarning;
            set => SetProperty(ref _showBanWarning, value);
        }

        // View state
        private bool _showModManagersSection = true;
        public bool ShowModManagersSection
        {
            get => _showModManagersSection;
            set => SetProperty(ref _showModManagersSection, value);
        }

        // Commands
        public RelayCommand RefreshCommand { get; }
        public RelayCommand InstallModCommand { get; }
        public RelayCommand UninstallModCommand { get; }
        public RelayCommand ToggleModCommand { get; }
        public RelayCommand OpenModManagerCommand { get; }
        public RelayCommand OpenModPageCommand { get; }
        public RelayCommand FilterByCategoryCommand { get; }
        public RelayCommand DismissWarningCommand { get; }
        public RelayCommand OpenWorkshopCommand { get; }

        public ModAssistantViewModel()
        {
            _gameService = new GameLibraryService();
            _modDetectionService = new ModManagerDetectionService();
            _dispatcher = Dispatcher.CurrentDispatcher;

            // Initialize commands
            RefreshCommand = new RelayCommand(_ => Task.Run(() => LoadData()));
            InstallModCommand = new RelayCommand(InstallMod);
            UninstallModCommand = new RelayCommand(UninstallMod);
            ToggleModCommand = new RelayCommand(ToggleMod);
            OpenModManagerCommand = new RelayCommand(OpenModManager);
            OpenModPageCommand = new RelayCommand(OpenModPage);
            FilterByCategoryCommand = new RelayCommand(FilterByCategory);
            DismissWarningCommand = new RelayCommand(_ => ShowBanWarning = false);
            OpenWorkshopCommand = new RelayCommand(OpenWorkshop);

            // Load data asynchronously
            Task.Run(() => LoadData());
        }

        private void LoadData()
        {
            try
            {
                _dispatcher.Invoke(() =>
                {
                    IsLoading = true;
                    StatusText = "Detecting mod managers...";
                });

                // Detect installed mod managers
                var managers = _modDetectionService.GetInstalledModManagers();

                _dispatcher.Invoke(() =>
                {
                    ModManagers.Clear();
                    foreach (var manager in managers)
                    {
                        ModManagers.Add(manager);
                    }
                    ModManagersFound = managers.Count;
                    StatusText = "Loading games...";
                });

                // Load games
                var games = _gameService.GetAllGames()
                    .OrderBy(g => g.Name)
                    .ToList();

                _dispatcher.Invoke(() =>
                {
                    Games.Clear();
                    foreach (var game in games)
                    {
                        Games.Add(game);
                    }

                    // Select first game by default
                    if (Games.Count > 0)
                    {
                        SelectedGame = Games[0];
                    }

                    StatusText = $"Found {ModManagersFound} mod managers, {Games.Count} games";
                    IsLoading = false;
                });

                // Load sample/demo mods for UI (in a real app, this would come from APIs)
                LoadSampleMods();
            }
            catch (Exception ex)
            {
                _dispatcher.Invoke(() =>
                {
                    StatusText = $"Error: {ex.Message}";
                    IsLoading = false;
                });
            }
        }

        private void LoadSampleMods()
        {
            // Sample mods to demonstrate UI - in production, these would come from actual APIs
            var sampleMods = new List<ModInfo>
            {
                new ModInfo
                {
                    Id = "1",
                    Name = "Cyber Engine Tweaks",
                    ShortDescription = "Essential scripting framework for modding",
                    Description = "Cyber Engine Tweaks (CET) is a framework to script mods using Lua with access to all game systems.",
                    Author = "yamashi",
                    Version = "1.28.1",
                    Rating = 4.9,
                    DownloadCount = 2_300_000,
                    Category = ModCategory.Utilities,
                    Source = ModManagerType.NexusMods,
                    IconEmoji = "🔧",
                    IconColor = "#FF6B35"
                },
                new ModInfo
                {
                    Id = "2",
                    Name = "HD Reworked Project",
                    ShortDescription = "High-quality texture overhaul",
                    Description = "Complete texture overhaul with 4K/8K textures for all game assets.",
                    Author = "HalkHogan",
                    Version = "3.2.1",
                    Rating = 4.8,
                    DownloadCount = 1_800_000,
                    Category = ModCategory.Graphics,
                    Source = ModManagerType.NexusMods,
                    IconEmoji = "🎨",
                    IconColor = "#8B5CF6"
                },
                new ModInfo
                {
                    Id = "3",
                    Name = "Performance Optimizer",
                    ShortDescription = "Optimize game performance and FPS",
                    Description = "Comprehensive performance optimization mod with configurable settings.",
                    Author = "Performance Team",
                    Version = "2.0.5",
                    Rating = 4.7,
                    DownloadCount = 950_000,
                    Category = ModCategory.Fixes,
                    Source = ModManagerType.NexusMods,
                    IconEmoji = "⚡",
                    IconColor = "#10B981"
                },
                new ModInfo
                {
                    Id = "4",
                    Name = "Better Lighting",
                    ShortDescription = "Enhanced lighting and atmosphere",
                    Description = "Overhauls the game's lighting system for more realistic and immersive visuals.",
                    Author = "LightMaster",
                    Version = "1.5.0",
                    Rating = 4.6,
                    DownloadCount = 720_000,
                    Category = ModCategory.Graphics,
                    Source = ModManagerType.NexusMods,
                    IconEmoji = "🌃",
                    IconColor = "#F59E0B"
                },
                new ModInfo
                {
                    Id = "5",
                    Name = "UI Overhaul",
                    ShortDescription = "Complete user interface redesign",
                    Description = "Modern, clean UI with better readability and customization options.",
                    Author = "UIDesigner",
                    Version = "4.0.0",
                    Rating = 4.5,
                    DownloadCount = 500_000,
                    Category = ModCategory.UI,
                    Source = ModManagerType.NexusMods,
                    IconEmoji = "🖼️",
                    IconColor = "#EC4899"
                },
                new ModInfo
                {
                    Id = "6",
                    Name = "Immersive Sounds",
                    ShortDescription = "High-quality audio replacement",
                    Description = "Replaces in-game sounds with high-fidelity recordings.",
                    Author = "AudioEnthusiast",
                    Version = "2.3.0",
                    Rating = 4.4,
                    DownloadCount = 300_000,
                    Category = ModCategory.Audio,
                    Source = ModManagerType.NexusMods,
                    IconEmoji = "🔊",
                    IconColor = "#06B6D4"
                },
                new ModInfo
                {
                    Id = "7",
                    Name = "Gameplay Rebalance",
                    ShortDescription = "Balanced difficulty and progression",
                    Description = "Rebalances game mechanics for a more challenging and rewarding experience.",
                    Author = "BalanceMod",
                    Version = "3.1.2",
                    Rating = 4.3,
                    DownloadCount = 280_000,
                    Category = ModCategory.Gameplay,
                    Source = ModManagerType.NexusMods,
                    IconEmoji = "⚖️",
                    IconColor = "#84CC16"
                },
                new ModInfo
                {
                    Id = "8",
                    Name = "Bug Fix Compilation",
                    ShortDescription = "Fixes numerous bugs and issues",
                    Description = "Community-compiled bug fixes addressing hundreds of known issues.",
                    Author = "Community",
                    Version = "5.0.0",
                    Rating = 4.9,
                    DownloadCount = 1_200_000,
                    Category = ModCategory.Fixes,
                    Source = ModManagerType.NexusMods,
                    IconEmoji = "🐛",
                    IconColor = "#EF4444"
                }
            };

            // Sample installed mods
            var installedSampleMods = new List<ModInfo>
            {
                new ModInfo
                {
                    Id = "1",
                    Name = "Cyber Engine Tweaks",
                    Version = "1.28.1",
                    IsInstalled = true,
                    IsEnabled = true,
                    InstalledDate = DateTime.Now.AddDays(-30),
                    IconEmoji = "🔧",
                    IconColor = "#FF6B35",
                    Source = ModManagerType.Vortex
                },
                new ModInfo
                {
                    Id = "2",
                    Name = "HD Reworked Project",
                    Version = "3.2.1",
                    IsInstalled = true,
                    IsEnabled = true,
                    InstalledDate = DateTime.Now.AddDays(-15),
                    IconEmoji = "🎨",
                    IconColor = "#8B5CF6",
                    Source = ModManagerType.Vortex
                },
                new ModInfo
                {
                    Id = "3",
                    Name = "Performance Optimizer",
                    Version = "2.0.5",
                    IsInstalled = true,
                    IsEnabled = false,
                    InstalledDate = DateTime.Now.AddDays(-7),
                    IconEmoji = "⚡",
                    IconColor = "#10B981",
                    Source = ModManagerType.Manual
                }
            };

            _dispatcher.Invoke(() =>
            {
                AvailableMods.Clear();
                foreach (var mod in sampleMods)
                {
                    AvailableMods.Add(mod);
                }

                InstalledMods.Clear();
                foreach (var mod in installedSampleMods)
                {
                    InstalledMods.Add(mod);
                }

                TotalModsInstalled = InstalledMods.Count;
                EnabledModsCount = InstalledMods.Count(m => m.IsEnabled);

                FilterMods();
            });
        }

        private void OnGameSelected()
        {
            if (SelectedGame == null) return;

            // Load mods specific to this game
            // In a real implementation, this would query the mod detection service
            // or an API for mods related to this specific game

            // For Steam games with Workshop support
            if (SelectedGame.Launcher == GameLauncher.Steam)
            {
                var workshopMods = _modDetectionService.GetWorkshopModsForGame(SelectedGame.AppId);

                _dispatcher.Invoke(() =>
                {
                    // Add workshop mods to installed list if any
                    foreach (var mod in workshopMods)
                    {
                        mod.GameName = SelectedGame.Name;
                        if (!InstalledMods.Any(m => m.Id == mod.Id && m.Source == ModManagerType.SteamWorkshop))
                        {
                            InstalledMods.Add(mod);
                        }
                    }

                    TotalModsInstalled = InstalledMods.Count;
                    EnabledModsCount = InstalledMods.Count(m => m.IsEnabled);
                });
            }

            FilterMods();
        }

        private void OnModManagerSelected()
        {
            // Could filter mods by selected mod manager
            FilterMods();
        }

        private void FilterMods()
        {
            _dispatcher.Invoke(() =>
            {
                FilteredMods.Clear();

                IEnumerable<ModInfo> mods = AvailableMods;

                // Filter by category
                if (SelectedCategory != ModCategory.All)
                {
                    mods = mods.Where(m => m.Category == SelectedCategory);
                }

                // Filter by search text
                if (!string.IsNullOrWhiteSpace(SearchText))
                {
                    var searchLower = SearchText.ToLowerInvariant();
                    mods = mods.Where(m =>
                        m.Name.ToLowerInvariant().Contains(searchLower) ||
                        m.ShortDescription.ToLowerInvariant().Contains(searchLower) ||
                        m.Author.ToLowerInvariant().Contains(searchLower));
                }

                foreach (var mod in mods)
                {
                    FilteredMods.Add(mod);
                }
            });
        }

        private void FilterByCategory(object? parameter)
        {
            if (parameter is string categoryName)
            {
                if (Enum.TryParse<ModCategory>(categoryName, out var category))
                {
                    SelectedCategory = category;
                }
            }
        }

        private void InstallMod(object? parameter)
        {
            if (parameter is ModInfo mod)
            {
                // In a real implementation, this would download and install the mod
                // For now, we'll just mark it as installed

                mod.IsInstalled = true;
                mod.IsEnabled = true;
                mod.InstalledDate = DateTime.Now;

                if (!InstalledMods.Any(m => m.Id == mod.Id))
                {
                    InstalledMods.Add(mod);
                }

                TotalModsInstalled = InstalledMods.Count;
                EnabledModsCount = InstalledMods.Count(m => m.IsEnabled);

                StatusText = $"Installed {mod.Name}";
            }
        }

        private void UninstallMod(object? parameter)
        {
            if (parameter is ModInfo mod)
            {
                mod.IsInstalled = false;
                mod.IsEnabled = false;

                var installedMod = InstalledMods.FirstOrDefault(m => m.Id == mod.Id);
                if (installedMod != null)
                {
                    InstalledMods.Remove(installedMod);
                }

                TotalModsInstalled = InstalledMods.Count;
                EnabledModsCount = InstalledMods.Count(m => m.IsEnabled);

                StatusText = $"Uninstalled {mod.Name}";
            }
        }

        private void ToggleMod(object? parameter)
        {
            if (parameter is ModInfo mod)
            {
                mod.IsEnabled = !mod.IsEnabled;
                EnabledModsCount = InstalledMods.Count(m => m.IsEnabled);

                StatusText = mod.IsEnabled
                    ? $"Enabled {mod.Name}"
                    : $"Disabled {mod.Name}";
            }
        }

        private void OpenModManager(object? parameter)
        {
            if (parameter is InstalledModManager manager && !string.IsNullOrEmpty(manager.ExecutablePath))
            {
                try
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = manager.ExecutablePath,
                        UseShellExecute = true
                    });
                }
                catch (Exception ex)
                {
                    StatusText = $"Failed to open {manager.Name}: {ex.Message}";
                }
            }
        }

        private void OpenModPage(object? parameter)
        {
            if (parameter is ModInfo mod && !string.IsNullOrEmpty(mod.SourceUrl))
            {
                try
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = mod.SourceUrl,
                        UseShellExecute = true
                    });
                }
                catch (Exception ex)
                {
                    StatusText = $"Failed to open mod page: {ex.Message}";
                }
            }
        }

        private void OpenWorkshop(object? parameter)
        {
            if (SelectedGame != null && SelectedGame.Launcher == GameLauncher.Steam)
            {
                try
                {
                    // Open Steam Workshop for this game
                    var workshopUrl = $"steam://openurl/https://steamcommunity.com/app/{SelectedGame.AppId}/workshop/";
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = workshopUrl,
                        UseShellExecute = true
                    });
                }
                catch (Exception ex)
                {
                    StatusText = $"Failed to open Workshop: {ex.Message}";
                }
            }
        }
    }
}

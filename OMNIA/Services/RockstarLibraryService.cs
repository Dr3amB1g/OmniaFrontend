using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;
using Microsoft.Win32;
using OMNIA.Models;

namespace OMNIA.Services
{
    public class RockstarLibraryService
    {
        private string? _rockstarPath;

        public bool IsRockstarInstalled()
        {
            return GetRockstarPath() != null;
        }

        public string? GetRockstarPath()
        {
            if (_rockstarPath != null) return _rockstarPath;

            try
            {
                // Try registry
                using var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\Rockstar Games\Launcher") ??
                               Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Rockstar Games\Launcher");

                if (key != null)
                {
                    var installPath = key.GetValue("InstallFolder") as string;
                    if (!string.IsNullOrEmpty(installPath) && Directory.Exists(installPath))
                    {
                        _rockstarPath = installPath;
                        return _rockstarPath;
                    }
                }

                // Try common paths
                string[] commonPaths = {
                    @"C:\Program Files\Rockstar Games\Launcher",
                    @"C:\Program Files (x86)\Rockstar Games\Launcher"
                };

                foreach (var path in commonPaths)
                {
                    if (Directory.Exists(path))
                    {
                        _rockstarPath = path;
                        return _rockstarPath;
                    }
                }
            }
            catch { }

            return null;
        }

        public List<GameInfo> GetInstalledGames()
        {
            var games = new List<GameInfo>();

            try
            {
                // Known Rockstar games
                var rockstarGames = new Dictionary<string, (string Name, string TitleId)>
                {
                    { "GTA5", ("Grand Theft Auto V", "gta5") },
                    { "GTAV", ("Grand Theft Auto V", "gta5") },
                    { "Grand Theft Auto V", ("Grand Theft Auto V", "gta5") },
                    { "RDR2", ("Red Dead Redemption 2", "rdr2") },
                    { "Red Dead Redemption 2", ("Red Dead Redemption 2", "rdr2") },
                    { "LA Noire", ("L.A. Noire", "lanoire") },
                    { "Max Payne 3", ("Max Payne 3", "mp3") },
                    { "Bully", ("Bully: Scholarship Edition", "bully") },
                    { "GTA IV", ("Grand Theft Auto IV", "gta4") },
                    { "Grand Theft Auto IV", ("Grand Theft Auto IV", "gta4") },
                    { "GTA San Andreas", ("Grand Theft Auto: San Andreas", "gtasa") },
                    { "GTA Trilogy", ("Grand Theft Auto: The Trilogy", "gtatrilogy") }
                };

                // Scan registry for installed games
                try
                {
                    using var uninstallKey = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall");
                    if (uninstallKey != null)
                    {
                        foreach (var subKeyName in uninstallKey.GetSubKeyNames())
                        {
                            try
                            {
                                using var subKey = uninstallKey.OpenSubKey(subKeyName);
                                if (subKey != null)
                                {
                                    var displayName = subKey.GetValue("DisplayName") as string;
                                    var installLocation = subKey.GetValue("InstallLocation") as string;
                                    var publisher = subKey.GetValue("Publisher") as string;

                                    if (!string.IsNullOrEmpty(displayName) && publisher?.Contains("Rockstar") == true)
                                    {
                                        foreach (var knownGame in rockstarGames)
                                        {
                                            if (displayName.Contains(knownGame.Key, StringComparison.OrdinalIgnoreCase))
                                            {
                                                var game = new GameInfo
                                                {
                                                    Name = knownGame.Value.Name,
                                                    InstallPath = installLocation ?? "",
                                                    Launcher = GameLauncher.Rockstar,
                                                    IsInstalled = !string.IsNullOrEmpty(installLocation) && Directory.Exists(installLocation),
                                                    LaunchCommand = $"rockstar://launch/{knownGame.Value.TitleId}"
                                                };

                                                if (!games.Exists(g => g.Name == game.Name))
                                                {
                                                    games.Add(game);
                                                }
                                                break;
                                            }
                                        }
                                    }
                                }
                            }
                            catch { }
                        }
                    }
                }
                catch { }

                // Also check Rockstar Games folder directly
                var rockstarGamesFolder = @"C:\Program Files\Rockstar Games";
                if (Directory.Exists(rockstarGamesFolder))
                {
                    foreach (var gameDir in Directory.GetDirectories(rockstarGamesFolder))
                    {
                        var dirName = Path.GetFileName(gameDir);

                        // Skip the Launcher folder
                        if (dirName.Equals("Launcher", StringComparison.OrdinalIgnoreCase))
                            continue;

                        foreach (var knownGame in rockstarGames)
                        {
                            if (dirName.Contains(knownGame.Key, StringComparison.OrdinalIgnoreCase) ||
                                knownGame.Key.Contains(dirName, StringComparison.OrdinalIgnoreCase))
                            {
                                if (!games.Exists(g => g.Name == knownGame.Value.Name))
                                {
                                    games.Add(new GameInfo
                                    {
                                        Name = knownGame.Value.Name,
                                        InstallPath = gameDir,
                                        Launcher = GameLauncher.Rockstar,
                                        IsInstalled = true,
                                        LaunchCommand = $"rockstar://launch/{knownGame.Value.TitleId}"
                                    });
                                }
                                break;
                            }
                        }
                    }
                }

                // Check D: and E: drives too
                foreach (var drive in new[] { "D:", "E:" })
                {
                    var gamePath = Path.Combine(drive, "Games", "Rockstar Games");
                    if (Directory.Exists(gamePath))
                    {
                        foreach (var gameDir in Directory.GetDirectories(gamePath))
                        {
                            var dirName = Path.GetFileName(gameDir);
                            foreach (var knownGame in rockstarGames)
                            {
                                if (dirName.Contains(knownGame.Key, StringComparison.OrdinalIgnoreCase) ||
                                    knownGame.Key.Contains(dirName, StringComparison.OrdinalIgnoreCase))
                                {
                                    if (!games.Exists(g => g.Name == knownGame.Value.Name))
                                    {
                                        games.Add(new GameInfo
                                        {
                                            Name = knownGame.Value.Name,
                                            InstallPath = gameDir,
                                            Launcher = GameLauncher.Rockstar,
                                            IsInstalled = true,
                                            LaunchCommand = $"rockstar://launch/{knownGame.Value.TitleId}"
                                        });
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch { }

            return games;
        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Win32;
using OMNIA.Models;

namespace OMNIA.Services
{
    public class RiotLibraryService
    {
        private string? _riotPath;

        public bool IsRiotInstalled()
        {
            return GetRiotPath() != null;
        }

        public string? GetRiotPath()
        {
            if (_riotPath != null) return _riotPath;

            try
            {
                // Try registry
                using var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Uninstall\Riot Game riot-client");

                if (key != null)
                {
                    var installLocation = key.GetValue("InstallLocation") as string;
                    if (!string.IsNullOrEmpty(installLocation) && Directory.Exists(installLocation))
                    {
                        _riotPath = installLocation;
                        return _riotPath;
                    }
                }

                // Try common paths
                string[] commonPaths = {
                    @"C:\Riot Games",
                    @"C:\Program Files\Riot Games",
                    @"D:\Riot Games"
                };

                foreach (var path in commonPaths)
                {
                    if (Directory.Exists(path))
                    {
                        _riotPath = path;
                        return _riotPath;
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
                // Known Riot games with their paths and launch commands
                var riotGames = new Dictionary<string, (string Name, string SubFolder, string ProductId)>
                {
                    { "League of Legends", ("League of Legends", "League of Legends", "league_of_legends.live") },
                    { "VALORANT", ("VALORANT", "VALORANT", "valorant.live") },
                    { "Legends of Runeterra", ("Legends of Runeterra", "LoR", "bacon.live") },
                    { "Teamfight Tactics", ("Teamfight Tactics", "League of Legends", "league_of_legends.live") },
                    { "Wild Rift", ("League of Legends: Wild Rift", "WildRift", "wildrift.live") }
                };

                var riotPath = GetRiotPath();
                if (riotPath != null)
                {
                    // Check for League of Legends
                    var lolPath = Path.Combine(riotPath, "League of Legends");
                    if (Directory.Exists(lolPath))
                    {
                        games.Add(new GameInfo
                        {
                            Name = "League of Legends",
                            InstallPath = lolPath,
                            Launcher = GameLauncher.RiotClient,
                            IsInstalled = true,
                            LaunchCommand = "riot-client://launch?product=league_of_legends.live"
                        });
                    }

                    // Check for VALORANT
                    var valorantPath = Path.Combine(riotPath, "VALORANT");
                    if (Directory.Exists(valorantPath))
                    {
                        games.Add(new GameInfo
                        {
                            Name = "VALORANT",
                            InstallPath = valorantPath,
                            Launcher = GameLauncher.RiotClient,
                            IsInstalled = true,
                            LaunchCommand = "riot-client://launch?product=valorant.live"
                        });
                    }

                    // Check for Legends of Runeterra
                    var lorPath = Path.Combine(riotPath, "LoR");
                    if (Directory.Exists(lorPath))
                    {
                        games.Add(new GameInfo
                        {
                            Name = "Legends of Runeterra",
                            InstallPath = lorPath,
                            Launcher = GameLauncher.RiotClient,
                            IsInstalled = true,
                            LaunchCommand = "riot-client://launch?product=bacon.live"
                        });
                    }
                }

                // Also check registry for installed games
                try
                {
                    using var uninstallKey = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Uninstall");
                    if (uninstallKey != null)
                    {
                        foreach (var subKeyName in uninstallKey.GetSubKeyNames())
                        {
                            if (subKeyName.StartsWith("Riot Game", StringComparison.OrdinalIgnoreCase))
                            {
                                try
                                {
                                    using var subKey = uninstallKey.OpenSubKey(subKeyName);
                                    if (subKey != null)
                                    {
                                        var displayName = subKey.GetValue("DisplayName") as string;
                                        var installLocation = subKey.GetValue("InstallLocation") as string;

                                        if (!string.IsNullOrEmpty(displayName) && !string.IsNullOrEmpty(installLocation))
                                        {
                                            // Map to known games
                                            string? gameName = null;
                                            string? launchCmd = null;

                                            if (displayName.Contains("League of Legends", StringComparison.OrdinalIgnoreCase))
                                            {
                                                gameName = "League of Legends";
                                                launchCmd = "riot-client://launch?product=league_of_legends.live";
                                            }
                                            else if (displayName.Contains("VALORANT", StringComparison.OrdinalIgnoreCase))
                                            {
                                                gameName = "VALORANT";
                                                launchCmd = "riot-client://launch?product=valorant.live";
                                            }
                                            else if (displayName.Contains("Runeterra", StringComparison.OrdinalIgnoreCase))
                                            {
                                                gameName = "Legends of Runeterra";
                                                launchCmd = "riot-client://launch?product=bacon.live";
                                            }

                                            if (gameName != null && !games.Exists(g => g.Name == gameName))
                                            {
                                                games.Add(new GameInfo
                                                {
                                                    Name = gameName,
                                                    InstallPath = installLocation,
                                                    Launcher = GameLauncher.RiotClient,
                                                    IsInstalled = Directory.Exists(installLocation),
                                                    LaunchCommand = launchCmd ?? ""
                                                });
                                            }
                                        }
                                    }
                                }
                                catch { }
                            }
                        }
                    }
                }
                catch { }
            }
            catch { }

            return games;
        }
    }
}

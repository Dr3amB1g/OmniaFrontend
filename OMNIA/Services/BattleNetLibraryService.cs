using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Microsoft.Win32;
using OMNIA.Models;

namespace OMNIA.Services
{
    public class BattleNetLibraryService
    {
        private string? _battleNetPath;

        public bool IsBattleNetInstalled()
        {
            return GetBattleNetPath() != null;
        }

        public string? GetBattleNetPath()
        {
            if (_battleNetPath != null) return _battleNetPath;

            try
            {
                // Try registry
                using var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\Blizzard Entertainment\Battle.net") ??
                               Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Blizzard Entertainment\Battle.net");

                if (key != null)
                {
                    var installPath = key.GetValue("InstallPath") as string;
                    if (!string.IsNullOrEmpty(installPath) && Directory.Exists(installPath))
                    {
                        _battleNetPath = installPath;
                        return _battleNetPath;
                    }
                }

                // Try common paths
                string[] commonPaths = {
                    @"C:\Program Files (x86)\Battle.net",
                    @"C:\Program Files\Battle.net"
                };

                foreach (var path in commonPaths)
                {
                    if (Directory.Exists(path))
                    {
                        _battleNetPath = path;
                        return _battleNetPath;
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
                // Known Blizzard games with their product codes
                var blizzardGames = new Dictionary<string, (string Name, string ProductCode)>
                {
                    { "World of Warcraft", ("World of Warcraft", "wow") },
                    { "World of Warcraft Classic", ("World of Warcraft Classic", "wow_classic") },
                    { "Diablo IV", ("Diablo IV", "fenris") },
                    { "Diablo III", ("Diablo III", "d3") },
                    { "Diablo II Resurrected", ("Diablo II: Resurrected", "osi") },
                    { "Overwatch 2", ("Overwatch 2", "prometheus") },
                    { "Hearthstone", ("Hearthstone", "hs") },
                    { "StarCraft II", ("StarCraft II", "s2") },
                    { "StarCraft Remastered", ("StarCraft: Remastered", "s1") },
                    { "Heroes of the Storm", ("Heroes of the Storm", "hero") },
                    { "Warcraft III Reforged", ("Warcraft III: Reforged", "w3") },
                    { "Call of Duty", ("Call of Duty", "viper") },
                    { "Call of Duty MW2", ("Call of Duty: Modern Warfare II", "fore") },
                    { "Call of Duty MW3", ("Call of Duty: Modern Warfare III", "zeus") },
                    { "Crash Bandicoot 4", ("Crash Bandicoot 4", "wlby") }
                };

                // Check for installed games via registry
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

                                    if (!string.IsNullOrEmpty(displayName) &&
                                        (publisher?.Contains("Blizzard") == true || publisher?.Contains("Activision") == true))
                                    {
                                        // Check if it's a known game
                                        foreach (var knownGame in blizzardGames)
                                        {
                                            if (displayName.Contains(knownGame.Key, StringComparison.OrdinalIgnoreCase))
                                            {
                                                var game = new GameInfo
                                                {
                                                    Name = knownGame.Value.Name,
                                                    InstallPath = installLocation ?? "",
                                                    Launcher = GameLauncher.BattleNet,
                                                    IsInstalled = !string.IsNullOrEmpty(installLocation) && Directory.Exists(installLocation),
                                                    LaunchCommand = $"battlenet://{knownGame.Value.ProductCode}"
                                                };

                                                // Avoid duplicates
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

                // Also scan common install directories
                var commonGamePaths = new[]
                {
                    @"C:\Program Files (x86)\Blizzard",
                    @"C:\Program Files\Blizzard",
                    @"C:\Games\Blizzard",
                    @"D:\Games\Blizzard",
                    @"E:\Games\Blizzard"
                };

                foreach (var basePath in commonGamePaths)
                {
                    if (Directory.Exists(basePath))
                    {
                        foreach (var gameDir in Directory.GetDirectories(basePath))
                        {
                            var dirName = Path.GetFileName(gameDir);
                            foreach (var knownGame in blizzardGames)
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
                                            Launcher = GameLauncher.BattleNet,
                                            IsInstalled = true,
                                            LaunchCommand = $"battlenet://{knownGame.Value.ProductCode}"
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

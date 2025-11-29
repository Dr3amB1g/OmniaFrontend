using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Microsoft.Win32;
using Newtonsoft.Json;
using OMNIA.Models;

namespace OMNIA.Services
{
    public class UbisoftLibraryService
    {
        public bool IsUbisoftInstalled()
        {
            return GetUbisoftPath() != null;
        }

        private string? GetUbisoftPath()
        {
            try
            {
                // Check registry for Ubisoft Connect (formerly Uplay)
                using (var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\Ubisoft\Launcher"))
                {
                    if (key != null)
                    {
                        var path = key.GetValue("InstallDir") as string;
                        if (!string.IsNullOrEmpty(path) && Directory.Exists(path))
                            return path;
                    }
                }

                // Fallback paths
                var defaultPaths = new[]
                {
                    @"C:\Program Files (x86)\Ubisoft\Ubisoft Game Launcher",
                    @"C:\Program Files\Ubisoft\Ubisoft Game Launcher"
                };

                foreach (var path in defaultPaths)
                {
                    if (Directory.Exists(path))
                        return path;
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
                var ubisoftPath = GetUbisoftPath();
                if (ubisoftPath == null)
                    return games;

                // Ubisoft stores game info in cache folder
                var cacheFolder = Path.Combine(ubisoftPath, "cache", "configuration");

                if (Directory.Exists(cacheFolder))
                {
                    var configFiles = Directory.GetFiles(cacheFolder, "*.json", SearchOption.AllDirectories);

                    foreach (var file in configFiles)
                    {
                        try
                        {
                            var content = File.ReadAllText(file);

                            if (content.Contains("\"name\"") || content.Contains("\"displayName\""))
                            {
                                dynamic? data = JsonConvert.DeserializeObject(content);
                                var game = ParseUbisoftGame(data);
                                if (game != null)
                                    games.Add(game);
                            }
                        }
                        catch { }
                    }
                }

                // Also check registry for installed Ubisoft games
                games.AddRange(GetGamesFromRegistry());
            }
            catch { }

            return games;
        }

        private List<GameInfo> GetGamesFromRegistry()
        {
            var games = new List<GameInfo>();

            try
            {
                // Ubisoft games register in uninstall keys
                using (var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall"))
                {
                    if (key != null)
                    {
                        foreach (var subKeyName in key.GetSubKeyNames())
                        {
                            using (var subKey = key.OpenSubKey(subKeyName))
                            {
                                if (subKey != null)
                                {
                                    var displayName = subKey.GetValue("DisplayName") as string;
                                    var installLocation = subKey.GetValue("InstallLocation") as string;
                                    var publisher = subKey.GetValue("Publisher") as string;

                                    if (!string.IsNullOrEmpty(displayName) &&
                                        !string.IsNullOrEmpty(installLocation) &&
                                        (publisher?.Contains("Ubisoft") == true ||
                                         displayName?.Contains("Ubisoft") == true))
                                    {
                                        // Extract Uplay game ID if available
                                        var uplayIdMatch = Regex.Match(subKeyName, @"Uplay Install (\d+)");
                                        var gameId = uplayIdMatch.Success ? uplayIdMatch.Groups[1].Value : subKeyName;

                                        var game = new GameInfo
                                        {
                                            Name = displayName,
                                            AppId = gameId,
                                            InstallPath = installLocation,
                                            Launcher = GameLauncher.Ubisoft,
                                            IsInstalled = Directory.Exists(installLocation),
                                            LaunchCommand = $"uplay://launch/{gameId}"
                                        };

                                        games.Add(game);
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

        private GameInfo? ParseUbisoftGame(dynamic? data)
        {
            try
            {
                if (data == null)
                    return null;

                string? displayName = data.displayName ?? data.name ?? data.gameName;
                string? gameId = data.gameId ?? data.spaceId ?? data.id;
                string? installPath = data.installPath ?? data.root;

                if (string.IsNullOrEmpty(displayName))
                    return null;

                var game = new GameInfo
                {
                    Name = displayName,
                    AppId = gameId ?? Guid.NewGuid().ToString(),
                    InstallPath = installPath ?? "",
                    Launcher = GameLauncher.Ubisoft,
                    IsInstalled = !string.IsNullOrEmpty(installPath) && Directory.Exists(installPath),
                    LaunchCommand = $"uplay://launch/{gameId}"
                };

                return game;
            }
            catch
            {
                return null;
            }
        }
    }
}

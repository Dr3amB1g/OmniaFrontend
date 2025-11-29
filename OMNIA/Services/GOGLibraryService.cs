using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Win32;
using Newtonsoft.Json;
using OMNIA.Models;

namespace OMNIA.Services
{
    public class GOGLibraryService
    {
        public bool IsGOGInstalled()
        {
            return GetGOGPath() != null;
        }

        private string? GetGOGPath()
        {
            try
            {
                // Check registry for GOG Galaxy installation
                using (var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\GOG.com\GalaxyClient\paths"))
                {
                    if (key != null)
                    {
                        return key.GetValue("client") as string;
                    }
                }

                // Fallback to default paths
                var defaultPaths = new[]
                {
                    @"C:\Program Files (x86)\GOG Galaxy",
                    @"C:\Program Files\GOG Galaxy"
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
                var gogPath = GetGOGPath();
                if (gogPath == null)
                    return games;

                // GOG games database is in ProgramData
                var programData = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
                var gogDbPath = Path.Combine(programData, "GOG.com", "Galaxy", "storage");

                if (!Directory.Exists(gogDbPath))
                    return games;

                // Look for installed_*.db files or galaxy-*.db files
                var dbFiles = Directory.GetFiles(gogDbPath, "*.db", SearchOption.AllDirectories);

                foreach (var dbFile in dbFiles)
                {
                    try
                    {
                        // Try to read as JSON (some GOG files are JSON-based)
                        var content = File.ReadAllText(dbFile);

                        if (content.Contains("\"gameId\"") || content.Contains("\"title\""))
                        {
                            dynamic? data = JsonConvert.DeserializeObject(content);
                            if (data != null)
                            {
                                var game = ParseGOGGame(data);
                                if (game != null)
                                {
                                    games.Add(game);
                                }
                            }
                        }
                    }
                    catch { continue; }
                }

                // Also check registry for installed GOG games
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
                // GOG games are registered in Uninstall registry
                using (var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall"))
                {
                    if (key != null)
                    {
                        foreach (var subKeyName in key.GetSubKeyNames())
                        {
                            if (!subKeyName.Contains("GOG") && !subKeyName.StartsWith("{"))
                                continue;

                            using (var subKey = key.OpenSubKey(subKeyName))
                            {
                                if (subKey != null)
                                {
                                    var displayName = subKey.GetValue("DisplayName") as string;
                                    var installLocation = subKey.GetValue("InstallLocation") as string;
                                    var publisher = subKey.GetValue("Publisher") as string;

                                    if (!string.IsNullOrEmpty(displayName) &&
                                        !string.IsNullOrEmpty(installLocation) &&
                                        (publisher?.Contains("GOG") == true || subKeyName.Contains("GOG")))
                                    {
                                        var game = new GameInfo
                                        {
                                            Name = displayName,
                                            AppId = subKeyName,
                                            InstallPath = installLocation,
                                            Launcher = GameLauncher.GOG,
                                            IsInstalled = Directory.Exists(installLocation),
                                            LaunchCommand = $"goggalaxy://openGameView/{subKeyName}"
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

        private GameInfo? ParseGOGGame(dynamic data)
        {
            try
            {
                string? gameId = data.gameId ?? data.productId;
                string? title = data.title ?? data.name;
                string? installPath = data.installPath ?? data.path;

                if (string.IsNullOrEmpty(title))
                    return null;

                var game = new GameInfo
                {
                    Name = title,
                    AppId = gameId ?? Guid.NewGuid().ToString(),
                    InstallPath = installPath ?? "",
                    Launcher = GameLauncher.GOG,
                    IsInstalled = !string.IsNullOrEmpty(installPath) && Directory.Exists(installPath),
                    LaunchCommand = $"goggalaxy://openGameView/{gameId}"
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

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Win32;
using OMNIA.Models;

namespace OMNIA.Services
{
    public class SteamLibraryService
    {
        private string? _steamPath;
        private List<string> _libraryFolders = new List<string>();
        private static readonly HttpClient _httpClient = new HttpClient();

        public bool IsSteamInstalled()
        {
            return GetSteamPath() != null;
        }

        public string? GetSteamPath()
        {
            if (_steamPath != null) return _steamPath;

            try
            {
                // Try registry first
                using var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\Valve\Steam") ??
                               Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Valve\Steam");

                if (key != null)
                {
                    var installPath = key.GetValue("InstallPath") as string;
                    if (!string.IsNullOrEmpty(installPath) && Directory.Exists(installPath))
                    {
                        _steamPath = installPath;
                        return _steamPath;
                    }
                }

                // Try common install locations
                string[] commonPaths = {
                    @"C:\Program Files (x86)\Steam",
                    @"C:\Program Files\Steam",
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "Steam")
                };

                foreach (var path in commonPaths)
                {
                    if (Directory.Exists(path))
                    {
                        _steamPath = path;
                        return _steamPath;
                    }
                }
            }
            catch { }

            return null;
        }

        public List<string> GetLibraryFolders()
        {
            if (_libraryFolders.Count > 0) return _libraryFolders;

            var steamPath = GetSteamPath();
            if (steamPath == null) return _libraryFolders;

            _libraryFolders.Add(Path.Combine(steamPath, "steamapps"));

            try
            {
                var libraryFoldersFile = Path.Combine(steamPath, "steamapps", "libraryfolders.vdf");
                if (File.Exists(libraryFoldersFile))
                {
                    var content = File.ReadAllText(libraryFoldersFile);
                    var pathMatches = Regex.Matches(content, @"""path""\s+""(.+?)""");

                    foreach (Match match in pathMatches)
                    {
                        if (match.Groups.Count > 1)
                        {
                            var path = match.Groups[1].Value.Replace(@"\\", @"\");
                            var steamappsPath = Path.Combine(path, "steamapps");
                            if (Directory.Exists(steamappsPath) && !_libraryFolders.Contains(steamappsPath))
                            {
                                _libraryFolders.Add(steamappsPath);
                            }
                        }
                    }
                }
            }
            catch { }

            return _libraryFolders;
        }

        public List<GameInfo> GetInstalledGames()
        {
            var games = new List<GameInfo>();
            var libraryFolders = GetLibraryFolders();

            foreach (var folder in libraryFolders)
            {
                try
                {
                    var manifestFiles = Directory.GetFiles(folder, "appmanifest_*.acf");

                    foreach (var manifestFile in manifestFiles)
                    {
                        try
                        {
                            var game = ParseManifest(manifestFile, folder);
                            if (game != null)
                            {
                                games.Add(game);
                            }
                        }
                        catch { }
                    }
                }
                catch { }
            }

            // Load playtime data
            LoadPlaytimeData(games);

            return games;
        }

        private void LoadPlaytimeData(List<GameInfo> games)
        {
            try
            {
                var steamPath = GetSteamPath();
                if (string.IsNullOrEmpty(steamPath)) return;

                // Find the most recently modified localconfig.vdf
                var userDataPath = Path.Combine(steamPath, "userdata");
                if (!Directory.Exists(userDataPath)) return;

                var localConfigFiles = Directory.GetFiles(userDataPath, "localconfig.vdf", SearchOption.AllDirectories);
                if (localConfigFiles.Length == 0) return;

                // Get the most recently modified localconfig.vdf (active user)
                var mostRecentConfig = localConfigFiles.OrderByDescending(f => File.GetLastWriteTime(f)).FirstOrDefault();
                if (mostRecentConfig == null) return;

                var content = File.ReadAllText(mostRecentConfig);

                foreach (var game in games)
                {
                    try
                    {
                        // Look for playtime in minutes for this appid
                        var pattern = $@"""{game.AppId}""[^{{]*{{[^}}]*""Playtime""[^""]*""(\d+)""";
                        var match = Regex.Match(content, pattern);

                        if (match.Success && int.TryParse(match.Groups[1].Value, out int playtimeMinutes))
                        {
                            // Steam stores playtime in minutes already
                            game.PlaytimeMinutes = playtimeMinutes;
                        }
                    }
                    catch { }
                }
            }
            catch { }
        }

        private GameInfo? ParseManifest(string manifestPath, string libraryFolder)
        {
            try
            {
                var content = File.ReadAllText(manifestPath);

                var appIdMatch = Regex.Match(content, @"""appid""\s+""(\d+)""");
                var nameMatch = Regex.Match(content, @"""name""\s+""(.+?)""");
                var installDirMatch = Regex.Match(content, @"""installdir""\s+""(.+?)""");
                var sizeMatch = Regex.Match(content, @"""SizeOnDisk""\s+""(\d+)""");
                var lastPlayedMatch = Regex.Match(content, @"""LastPlayed""\s+""(\d+)""");

                if (!nameMatch.Success || !appIdMatch.Success) return null;

                var appId = appIdMatch.Groups[1].Value;
                var name = nameMatch.Groups[1].Value;
                var installDir = installDirMatch.Success ? installDirMatch.Groups[1].Value : "";
                var installPath = Path.Combine(libraryFolder, "common", installDir);

                var game = new GameInfo
                {
                    Name = name,
                    AppId = appId,
                    InstallPath = installPath,
                    Launcher = GameLauncher.Steam,
                    IsInstalled = Directory.Exists(installPath),
                    LaunchCommand = $"steam://rungameid/{appId}"
                };

                // Size
                if (sizeMatch.Success && long.TryParse(sizeMatch.Groups[1].Value, out long size))
                {
                    game.SizeBytes = size;
                }

                // Last played - only use if timestamp is from the past (not current time)
                // Steam sometimes sets this to current time, which causes "Just now" to appear incorrectly
                if (lastPlayedMatch.Success && long.TryParse(lastPlayedMatch.Groups[1].Value, out long timestamp) && timestamp > 0)
                {
                    var lastPlayedTime = DateTimeOffset.FromUnixTimeSeconds(timestamp).DateTime;
                    // Only use the timestamp if it's at least 1 hour old (to avoid false "Just now" displays)
                    if ((DateTime.Now - lastPlayedTime).TotalHours >= 1)
                    {
                        game.LastPlayed = lastPlayedTime;
                    }
                }

                // Get cover image path
                var steamPath = GetSteamPath();
                if (steamPath != null)
                {
                    // Try library cache first (best quality) - images are in subfolder by appid
                    var libraryCachePath = Path.Combine(steamPath, "appcache", "librarycache", appId, "library_600x900.jpg");
                    if (File.Exists(libraryCachePath))
                    {
                        game.CoverImagePath = libraryCachePath;
                    }
                    else
                    {
                        // Try header image as fallback
                        var headerPath = Path.Combine(steamPath, "appcache", "librarycache", appId, "header.jpg");
                        if (File.Exists(headerPath))
                        {
                            game.CoverImagePath = headerPath;
                        }
                        else
                        {
                            // Download from Steam CDN
                            var downloadedPath = DownloadSteamImage(appId, steamPath);
                            if (downloadedPath != null)
                            {
                                game.CoverImagePath = downloadedPath;
                            }
                        }
                    }
                }

                return game;
            }
            catch
            {
                return null;
            }
        }

        private string? DownloadSteamImage(string appId, string steamPath)
        {
            try
            {
                // Steam CDN URL for library images
                var imageUrl = $"https://steamcdn-a.akamaihd.net/steam/apps/{appId}/library_600x900.jpg";

                // Create cache directory if it doesn't exist
                var cacheDir = Path.Combine(steamPath, "appcache", "librarycache", appId);
                Directory.CreateDirectory(cacheDir);

                var savePath = Path.Combine(cacheDir, "library_600x900.jpg");

                // Download image synchronously (we're already on a background thread)
                var imageBytes = _httpClient.GetByteArrayAsync(imageUrl).Result;
                File.WriteAllBytes(savePath, imageBytes);

                return savePath;
            }
            catch
            {
                // Try alternative header image URL
                try
                {
                    var headerUrl = $"https://steamcdn-a.akamaihd.net/steam/apps/{appId}/header.jpg";
                    var cacheDir = Path.Combine(steamPath, "appcache", "librarycache", appId);
                    Directory.CreateDirectory(cacheDir);

                    var savePath = Path.Combine(cacheDir, "header.jpg");
                    var imageBytes = _httpClient.GetByteArrayAsync(headerUrl).Result;
                    File.WriteAllBytes(savePath, imageBytes);

                    return savePath;
                }
                catch
                {
                    return null;
                }
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Win32;
using OMNIA.Models;

namespace OMNIA.Services
{
    public class XboxLibraryService
    {
        public bool IsXboxInstalled()
        {
            // Check if Xbox app exists
            var xboxAppPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                                          "Packages", "Microsoft.GamingApp_8wekyb3d8bbwe");
            return Directory.Exists(xboxAppPath);
        }

        public List<GameInfo> GetInstalledGames()
        {
            var games = new List<GameInfo>();

            try
            {
                // Xbox/Microsoft Store games are in WindowsApps
                var windowsAppsPath = @"C:\Program Files\WindowsApps";

                if (!Directory.Exists(windowsAppsPath))
                    return games;

                // Get all app folders
                var appFolders = Directory.GetDirectories(windowsAppsPath);

                foreach (var folder in appFolders)
                {
                    try
                    {
                        var folderName = Path.GetFileName(folder);

                        // Skip system apps and non-game packages
                        if (folderName.Contains("Microsoft.") &&
                            !folderName.Contains("Gaming") &&
                            !folderName.Contains("Xbox"))
                            continue;

                        // Look for AppxManifest.xml
                        var manifestPath = Path.Combine(folder, "AppxManifest.xml");
                        if (File.Exists(manifestPath))
                        {
                            var game = ParseManifest(manifestPath, folder);
                            if (game != null)
                            {
                                games.Add(game);
                            }
                        }
                    }
                    catch
                    {
                        // Skip folders we can't access
                        continue;
                    }
                }
            }
            catch { }

            return games;
        }

        private GameInfo? ParseManifest(string manifestPath, string installPath)
        {
            try
            {
                var content = File.ReadAllText(manifestPath);

                // Extract display name (simplified XML parsing)
                var displayNameStart = content.IndexOf("DisplayName=\"");
                if (displayNameStart == -1)
                    return null;

                displayNameStart += 13;
                var displayNameEnd = content.IndexOf("\"", displayNameStart);
                var displayName = content.Substring(displayNameStart, displayNameEnd - displayNameStart);

                // Extract package name
                var packageName = Path.GetFileName(installPath);

                var game = new GameInfo
                {
                    Name = displayName,
                    AppId = packageName,
                    InstallPath = installPath,
                    Launcher = GameLauncher.Xbox,
                    IsInstalled = true,
                    LaunchCommand = $"shell:AppsFolder\\{packageName}"
                };

                // Try to find logo/icon
                var assetsPath = Path.Combine(installPath, "Assets");
                if (Directory.Exists(assetsPath))
                {
                    var logoFiles = Directory.GetFiles(assetsPath, "*Logo*.png")
                                            .Concat(Directory.GetFiles(assetsPath, "*Tile*.png"))
                                            .ToArray();

                    if (logoFiles.Length > 0)
                    {
                        // Get the largest logo
                        var largestLogo = logoFiles.OrderByDescending(f => new FileInfo(f).Length).First();
                        game.CoverImagePath = largestLogo;
                    }
                }

                return game;
            }
            catch
            {
                return null;
            }
        }
    }
}

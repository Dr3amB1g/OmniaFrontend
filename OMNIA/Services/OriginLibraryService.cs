using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;
using Microsoft.Win32;
using OMNIA.Models;

namespace OMNIA.Services
{
    public class OriginLibraryService
    {
        public bool IsOriginInstalled()
        {
            return GetOriginPath() != null;
        }

        private string? GetOriginPath()
        {
            try
            {
                // Check for new EA App
                using (var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\Electronic Arts\EA Desktop"))
                {
                    if (key != null)
                    {
                        var path = key.GetValue("InstallLocation") as string;
                        if (!string.IsNullOrEmpty(path) && Directory.Exists(path))
                            return path;
                    }
                }

                // Check for legacy Origin
                using (var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\Origin"))
                {
                    if (key != null)
                    {
                        var path = key.GetValue("ClientPath") as string;
                        if (!string.IsNullOrEmpty(path))
                        {
                            var dir = Path.GetDirectoryName(path);
                            if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir))
                                return dir;
                        }
                    }
                }

                // Fallback paths
                var defaultPaths = new[]
                {
                    @"C:\Program Files\Electronic Arts\EA Desktop\EA Desktop",
                    @"C:\Program Files (x86)\Origin"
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
                var originPath = GetOriginPath();
                if (originPath == null)
                    return games;

                // Origin/EA App stores games info in ProgramData
                var programData = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);

                // Check EA Desktop first (new)
                var eaDesktopPath = Path.Combine(programData, "EA Desktop", "InstallData");
                if (Directory.Exists(eaDesktopPath))
                {
                    var manifestFiles = Directory.GetFiles(eaDesktopPath, "*.json", SearchOption.AllDirectories);
                    foreach (var file in manifestFiles)
                    {
                        try
                        {
                            var content = File.ReadAllText(file);
                            if (content.Contains("\"softwareId\"") || content.Contains("\"displayName\""))
                            {
                                dynamic? data = Newtonsoft.Json.JsonConvert.DeserializeObject(content);
                                var game = ParseEAGame(data);
                                if (game != null)
                                    games.Add(game);
                            }
                        }
                        catch { }
                    }
                }

                // Check legacy Origin
                var originLocalPath = Path.Combine(programData, "Origin", "LocalContent");
                if (Directory.Exists(originLocalPath))
                {
                    var mfstFiles = Directory.GetFiles(originLocalPath, "*.mfst", SearchOption.AllDirectories);
                    foreach (var file in mfstFiles)
                    {
                        try
                        {
                            var game = ParseOriginManifest(file);
                            if (game != null)
                                games.Add(game);
                        }
                        catch { }
                    }
                }
            }
            catch { }

            return games;
        }

        private GameInfo? ParseEAGame(dynamic? data)
        {
            try
            {
                if (data == null)
                    return null;

                string? displayName = data.displayName ?? data.gameName ?? data.title;
                string? softwareId = data.softwareId ?? data.id;
                string? installPath = data.installPath ?? data.path;

                if (string.IsNullOrEmpty(displayName))
                    return null;

                var game = new GameInfo
                {
                    Name = displayName,
                    AppId = softwareId ?? Guid.NewGuid().ToString(),
                    InstallPath = installPath ?? "",
                    Launcher = GameLauncher.Origin,
                    IsInstalled = !string.IsNullOrEmpty(installPath) && Directory.Exists(installPath),
                    LaunchCommand = $"origin2://game/launch?offerIds={softwareId}"
                };

                return game;
            }
            catch
            {
                return null;
            }
        }

        private GameInfo? ParseOriginManifest(string manifestPath)
        {
            try
            {
                var doc = XDocument.Load(manifestPath);
                var root = doc.Root;

                if (root == null)
                    return null;

                var dipInstallPath = root.Element("dipInstallPath")?.Value;
                var dipDisplayName = root.Element("dipDisplayName")?.Value;
                var contentID = root.Element("contentID")?.Value;

                if (string.IsNullOrEmpty(dipDisplayName))
                    return null;

                var game = new GameInfo
                {
                    Name = dipDisplayName,
                    AppId = contentID ?? Path.GetFileNameWithoutExtension(manifestPath),
                    InstallPath = dipInstallPath ?? "",
                    Launcher = GameLauncher.Origin,
                    IsInstalled = !string.IsNullOrEmpty(dipInstallPath) && Directory.Exists(dipInstallPath),
                    LaunchCommand = $"origin://launchgame/{contentID}"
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

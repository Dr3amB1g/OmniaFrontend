using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using OMNIA.Models;

namespace OMNIA.Services
{
    public class EpicGamesService
    {
        private string? _epicPath;

        public bool IsEpicInstalled()
        {
            return GetEpicPath() != null;
        }

        public string? GetEpicPath()
        {
            if (_epicPath != null) return _epicPath;

            try
            {
                var programData = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
                var epicPath = Path.Combine(programData, "Epic", "UnrealEngineLauncher", "LauncherInstalled.dat");

                if (File.Exists(epicPath))
                {
                    _epicPath = Path.GetDirectoryName(epicPath);
                    return _epicPath;
                }

                // Try common install locations
                string[] commonPaths = {
                    @"C:\Program Files\Epic Games",
                    @"C:\Program Files (x86)\Epic Games"
                };

                foreach (var path in commonPaths)
                {
                    if (Directory.Exists(path))
                    {
                        _epicPath = path;
                        return _epicPath;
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
                var programData = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
                var manifestsPath = Path.Combine(programData, "Epic", "EpicGamesLauncher", "Data", "Manifests");

                if (!Directory.Exists(manifestsPath)) return games;

                var manifestFiles = Directory.GetFiles(manifestsPath, "*.item");

                foreach (var manifestFile in manifestFiles)
                {
                    try
                    {
                        var game = ParseManifest(manifestFile);
                        if (game != null)
                        {
                            games.Add(game);
                        }
                    }
                    catch { }
                }
            }
            catch { }

            return games;
        }

        private GameInfo? ParseManifest(string manifestPath)
        {
            try
            {
                var json = File.ReadAllText(manifestPath);
                dynamic? manifest = JsonConvert.DeserializeObject(json);

                if (manifest == null) return null;

                string displayName = manifest.DisplayName?.ToString() ?? "";
                string appName = manifest.AppName?.ToString() ?? "";
                string installLocation = manifest.InstallLocation?.ToString() ?? "";
                string launchExecutable = manifest.LaunchExecutable?.ToString() ?? "";

                if (string.IsNullOrEmpty(displayName)) return null;

                var game = new GameInfo
                {
                    Name = displayName,
                    AppId = appName,
                    InstallPath = installLocation,
                    Launcher = GameLauncher.EpicGames,
                    IsInstalled = Directory.Exists(installLocation),
                    LaunchCommand = $"com.epicgames.launcher://apps/{appName}?action=launch&silent=true"
                };

                if (!string.IsNullOrEmpty(launchExecutable))
                {
                    game.ExePath = Path.Combine(installLocation, launchExecutable);
                }

                // Get size
                if (Directory.Exists(installLocation))
                {
                    try
                    {
                        var dirInfo = new DirectoryInfo(installLocation);
                        game.SizeBytes = GetDirectorySize(dirInfo);
                    }
                    catch { }
                }

                return game;
            }
            catch
            {
                return null;
            }
        }

        private long GetDirectorySize(DirectoryInfo dir)
        {
            long size = 0;
            try
            {
                FileInfo[] files = dir.GetFiles();
                foreach (FileInfo file in files)
                {
                    size += file.Length;
                }

                DirectoryInfo[] dirs = dir.GetDirectories();
                foreach (DirectoryInfo subdir in dirs)
                {
                    size += GetDirectorySize(subdir);
                }
            }
            catch { }

            return size;
        }
    }
}

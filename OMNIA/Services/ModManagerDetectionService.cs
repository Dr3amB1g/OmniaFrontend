using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Microsoft.Win32;
using OMNIA.Models;

namespace OMNIA.Services
{
    public class ModManagerDetectionService
    {
        private readonly SteamLibraryService _steamService;

        public ModManagerDetectionService()
        {
            _steamService = new SteamLibraryService();
        }

        public List<InstalledModManager> GetInstalledModManagers()
        {
            var managers = new List<InstalledModManager>();

            // Check for each mod manager
            var vortex = DetectVortex();
            if (vortex != null) managers.Add(vortex);

            var mo2 = DetectModOrganizer2();
            if (mo2 != null) managers.Add(mo2);

            var r2modman = DetectR2modman();
            if (r2modman != null) managers.Add(r2modman);

            var thunderstore = DetectThunderstore();
            if (thunderstore != null) managers.Add(thunderstore);

            var curseforge = DetectCurseForge();
            if (curseforge != null) managers.Add(curseforge);

            // Steam Workshop is always "available" if Steam is installed
            var steamWorkshop = DetectSteamWorkshop();
            if (steamWorkshop != null) managers.Add(steamWorkshop);

            return managers;
        }

        public InstalledModManager? DetectVortex()
        {
            var manager = new InstalledModManager
            {
                Type = ModManagerType.Vortex,
                Name = "Vortex",
                IconEmoji = "🔷",
                IconColor = "#DA8E35",
                Description = "Nexus Mods official mod manager",
                WebsiteUrl = "https://www.nexusmods.com/about/vortex/",
                DownloadUrl = "https://www.nexusmods.com/about/vortex/"
            };

            // Check common installation paths
            string[] possiblePaths = {
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "Vortex", "Vortex.exe"),
                @"C:\Program Files\Black Tree Gaming Ltd\Vortex\Vortex.exe",
                @"C:\Program Files (x86)\Black Tree Gaming Ltd\Vortex\Vortex.exe"
            };

            foreach (var path in possiblePaths)
            {
                if (File.Exists(path))
                {
                    manager.IsInstalled = true;
                    manager.ExecutablePath = path;
                    manager.InstallPath = Path.GetDirectoryName(path) ?? "";
                    manager.Version = GetFileVersion(path);
                    break;
                }
            }

            // Check AppData for Vortex data
            var vortexAppData = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Vortex");
            if (Directory.Exists(vortexAppData))
            {
                manager.ModsDirectory = vortexAppData;
                if (!manager.IsInstalled)
                {
                    // Vortex data exists but exe not found - might be portable or moved
                    manager.IsInstalled = true;
                }
            }

            // Check if running
            manager.IsRunning = IsProcessRunning("Vortex");

            return manager.IsInstalled ? manager : null;
        }

        public InstalledModManager? DetectModOrganizer2()
        {
            var manager = new InstalledModManager
            {
                Type = ModManagerType.ModOrganizer2,
                Name = "Mod Organizer 2",
                IconEmoji = "📂",
                IconColor = "#5865F2",
                Description = "Advanced mod manager with virtual file system",
                WebsiteUrl = "https://www.modorganizer.org/",
                DownloadUrl = "https://github.com/ModOrganizer2/modorganizer/releases"
            };

            // Check common installation paths
            string[] possiblePaths = {
                @"C:\Modding\MO2\ModOrganizer.exe",
                @"C:\MO2\ModOrganizer.exe",
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ModOrganizer", "ModOrganizer.exe")
            };

            // Also check AppData for instances
            var moAppData = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ModOrganizer");

            foreach (var path in possiblePaths)
            {
                if (File.Exists(path))
                {
                    manager.IsInstalled = true;
                    manager.ExecutablePath = path;
                    manager.InstallPath = Path.GetDirectoryName(path) ?? "";
                    manager.Version = GetFileVersion(path);
                    break;
                }
            }

            // Check for MO2 instances in AppData
            if (Directory.Exists(moAppData))
            {
                manager.ProfilesDirectory = moAppData;
                if (!manager.IsInstalled)
                {
                    manager.IsInstalled = true;
                }
            }

            manager.IsRunning = IsProcessRunning("ModOrganizer");

            return manager.IsInstalled ? manager : null;
        }

        public InstalledModManager? DetectR2modman()
        {
            var manager = new InstalledModManager
            {
                Type = ModManagerType.r2modman,
                Name = "r2modman",
                IconEmoji = "🎯",
                IconColor = "#00D4AA",
                Description = "Mod manager for Thunderstore games",
                WebsiteUrl = "https://thunderstore.io/",
                DownloadUrl = "https://thunderstore.io/package/ebkr/r2modman/"
            };

            // Check for r2modman
            var r2modmanPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "r2modmanPlus-local");
            var r2modmanExe = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "r2modman", "r2modman.exe");

            if (File.Exists(r2modmanExe))
            {
                manager.IsInstalled = true;
                manager.ExecutablePath = r2modmanExe;
                manager.InstallPath = Path.GetDirectoryName(r2modmanExe) ?? "";
                manager.Version = GetFileVersion(r2modmanExe);
            }

            // Check for r2modman data folder
            var r2modmanData = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "r2modmanPlus-local");
            if (Directory.Exists(r2modmanData))
            {
                manager.ModsDirectory = r2modmanData;
                if (!manager.IsInstalled)
                {
                    manager.IsInstalled = true;
                }
            }

            manager.IsRunning = IsProcessRunning("r2modman");

            return manager.IsInstalled ? manager : null;
        }

        public InstalledModManager? DetectThunderstore()
        {
            var manager = new InstalledModManager
            {
                Type = ModManagerType.Thunderstore,
                Name = "Thunderstore Mod Manager",
                IconEmoji = "⚡",
                IconColor = "#00BFFF",
                Description = "Official Thunderstore mod manager",
                WebsiteUrl = "https://thunderstore.io/",
                DownloadUrl = "https://www.overwolf.com/app/Thunderstore-Thunderstore_Mod_Manager"
            };

            // Thunderstore via Overwolf
            var overwolfPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Overwolf");
            var thunderstoreData = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Thunderstore Mod Manager");

            if (Directory.Exists(thunderstoreData))
            {
                manager.IsInstalled = true;
                manager.ModsDirectory = thunderstoreData;
                manager.ProfilesDirectory = Path.Combine(thunderstoreData, "DataFolder");
            }

            if (Directory.Exists(overwolfPath))
            {
                manager.InstallPath = overwolfPath;
                if (!manager.IsInstalled)
                {
                    manager.IsInstalled = true;
                }
            }

            manager.IsRunning = IsProcessRunning("Thunderstore");

            return manager.IsInstalled ? manager : null;
        }

        public InstalledModManager? DetectCurseForge()
        {
            var manager = new InstalledModManager
            {
                Type = ModManagerType.CurseForge,
                Name = "CurseForge",
                IconEmoji = "🔥",
                IconColor = "#F16436",
                Description = "Mod manager for Minecraft and other games",
                WebsiteUrl = "https://www.curseforge.com/",
                DownloadUrl = "https://www.curseforge.com/download/app"
            };

            // CurseForge standalone
            var curseforgePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "CurseForge Windows", "CurseForge.exe");

            if (File.Exists(curseforgePath))
            {
                manager.IsInstalled = true;
                manager.ExecutablePath = curseforgePath;
                manager.InstallPath = Path.GetDirectoryName(curseforgePath) ?? "";
                manager.Version = GetFileVersion(curseforgePath);
            }

            // Check for CurseForge via Overwolf
            var overwolfPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Overwolf");
            if (Directory.Exists(overwolfPath) && !manager.IsInstalled)
            {
                // CurseForge might be installed via Overwolf
                var overwolfApps = Path.Combine(overwolfPath, "Extensions");
                if (Directory.Exists(overwolfApps))
                {
                    var curseforgeDirs = Directory.GetDirectories(overwolfApps, "*curseforge*", SearchOption.TopDirectoryOnly);
                    if (curseforgeDirs.Length > 0)
                    {
                        manager.IsInstalled = true;
                        manager.InstallPath = curseforgeDirs[0];
                    }
                }
            }

            manager.IsRunning = IsProcessRunning("CurseForge");

            return manager.IsInstalled ? manager : null;
        }

        public InstalledModManager? DetectSteamWorkshop()
        {
            if (!_steamService.IsSteamInstalled())
                return null;

            var steamPath = _steamService.GetSteamPath();
            if (string.IsNullOrEmpty(steamPath))
                return null;

            var manager = new InstalledModManager
            {
                Type = ModManagerType.SteamWorkshop,
                Name = "Steam Workshop",
                IconEmoji = "🎮",
                IconColor = "#1B2838",
                Description = "Steam's built-in mod platform",
                WebsiteUrl = "https://steamcommunity.com/workshop/",
                IsInstalled = true,
                InstallPath = steamPath,
                ExecutablePath = Path.Combine(steamPath, "steam.exe")
            };

            // Count workshop items
            var workshopPath = Path.Combine(steamPath, "steamapps", "workshop", "content");
            if (Directory.Exists(workshopPath))
            {
                manager.ModsDirectory = workshopPath;
                try
                {
                    manager.InstalledModCount = Directory.GetDirectories(workshopPath).Length;
                }
                catch { }
            }

            manager.IsRunning = IsProcessRunning("steam");

            return manager;
        }

        public List<SteamWorkshopGame> GetSteamWorkshopGames()
        {
            var games = new List<SteamWorkshopGame>();

            if (!_steamService.IsSteamInstalled())
                return games;

            var steamPath = _steamService.GetSteamPath();
            if (string.IsNullOrEmpty(steamPath))
                return games;

            var libraryFolders = _steamService.GetLibraryFolders();

            foreach (var folder in libraryFolders)
            {
                var workshopPath = Path.Combine(Path.GetDirectoryName(folder) ?? folder, "workshop", "content");
                if (!Directory.Exists(workshopPath))
                    continue;

                try
                {
                    var appFolders = Directory.GetDirectories(workshopPath);
                    foreach (var appFolder in appFolders)
                    {
                        var appId = Path.GetFileName(appFolder);
                        var modFolders = Directory.GetDirectories(appFolder);

                        if (modFolders.Length > 0)
                        {
                            long totalSize = 0;
                            foreach (var modFolder in modFolders)
                            {
                                try
                                {
                                    totalSize += GetDirectorySize(modFolder);
                                }
                                catch { }
                            }

                            games.Add(new SteamWorkshopGame
                            {
                                AppId = appId,
                                HasWorkshop = true,
                                WorkshopPath = appFolder,
                                SubscribedModCount = modFolders.Length,
                                TotalModSize = totalSize
                            });
                        }
                    }
                }
                catch { }
            }

            return games;
        }

        public List<ModInfo> GetWorkshopModsForGame(string appId)
        {
            var mods = new List<ModInfo>();

            if (!_steamService.IsSteamInstalled())
                return mods;

            var libraryFolders = _steamService.GetLibraryFolders();

            foreach (var folder in libraryFolders)
            {
                var workshopPath = Path.Combine(Path.GetDirectoryName(folder) ?? folder, "workshop", "content", appId);
                if (!Directory.Exists(workshopPath))
                    continue;

                try
                {
                    var modFolders = Directory.GetDirectories(workshopPath);
                    foreach (var modFolder in modFolders)
                    {
                        var modId = Path.GetFileName(modFolder);

                        var mod = new ModInfo
                        {
                            Id = modId,
                            Name = $"Workshop Mod {modId}",
                            GameId = appId,
                            Source = ModManagerType.SteamWorkshop,
                            IsInstalled = true,
                            IsEnabled = true,
                            InstallPath = modFolder,
                            FileSizeBytes = GetDirectorySize(modFolder),
                            IconEmoji = "🔧",
                            IconColor = "#1B2838"
                        };

                        // Try to get more info from workshop manifest if available
                        var manifestPath = Path.Combine(Path.GetDirectoryName(folder) ?? folder, "workshop", $"appworkshop_{appId}.acf");
                        if (File.Exists(manifestPath))
                        {
                            // Could parse manifest for more details
                        }

                        mods.Add(mod);
                    }
                }
                catch { }
            }

            return mods;
        }

        private bool IsProcessRunning(string processName)
        {
            try
            {
                return Process.GetProcessesByName(processName).Length > 0;
            }
            catch
            {
                return false;
            }
        }

        private string GetFileVersion(string filePath)
        {
            try
            {
                var versionInfo = FileVersionInfo.GetVersionInfo(filePath);
                return versionInfo.FileVersion ?? "Unknown";
            }
            catch
            {
                return "Unknown";
            }
        }

        private long GetDirectorySize(string path)
        {
            try
            {
                return new DirectoryInfo(path)
                    .GetFiles("*", SearchOption.AllDirectories)
                    .Sum(f => f.Length);
            }
            catch
            {
                return 0;
            }
        }
    }
}

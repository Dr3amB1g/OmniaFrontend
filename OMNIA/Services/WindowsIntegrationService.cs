using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using Microsoft.Win32;

namespace OMNIA.Services
{
    public class WindowsIntegrationService
    {
        private const string AppName = "OMNIA";
        private const string StartupRegistryKey = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";

        private static readonly string AppPath = System.Diagnostics.Process.GetCurrentProcess().MainModule?.FileName
            ?? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "OMNIA.exe");

        #region Windows Startup

        /// <summary>
        /// Check if the app is set to run at Windows startup
        /// </summary>
        public bool IsStartupEnabled()
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(StartupRegistryKey, false);
                var value = key?.GetValue(AppName);
                return value != null && value.ToString()!.Contains("OMNIA", StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Enable or disable startup with Windows
        /// </summary>
        public bool SetStartupEnabled(bool enabled)
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(StartupRegistryKey, true);
                if (key == null) return false;

                if (enabled)
                {
                    // Add to startup with minimized flag
                    key.SetValue(AppName, $"\"{AppPath}\" --minimized");
                }
                else
                {
                    // Remove from startup
                    key.DeleteValue(AppName, false);
                }

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to set startup: {ex.Message}");
                return false;
            }
        }

        #endregion

        #region Desktop Shortcut

        /// <summary>
        /// Check if desktop shortcut exists
        /// </summary>
        public bool DesktopShortcutExists()
        {
            var desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            var shortcutPath = Path.Combine(desktopPath, $"{AppName}.lnk");
            return File.Exists(shortcutPath);
        }

        /// <summary>
        /// Create a desktop shortcut for the application
        /// </summary>
        public bool CreateDesktopShortcut()
        {
            try
            {
                var desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
                var shortcutPath = Path.Combine(desktopPath, $"{AppName}.lnk");

                // Use Windows Script Host to create shortcut
                var shellType = Type.GetTypeFromProgID("WScript.Shell");
                if (shellType == null) return false;

                dynamic shell = Activator.CreateInstance(shellType)!;
                var shortcut = shell.CreateShortcut(shortcutPath);

                shortcut.TargetPath = AppPath;
                shortcut.WorkingDirectory = Path.GetDirectoryName(AppPath);
                shortcut.Description = "OMNIA - Ultimate Gaming Hub";
                shortcut.IconLocation = AppPath + ",0";
                shortcut.Save();

                // Release COM objects
                Marshal.ReleaseComObject(shortcut);
                Marshal.ReleaseComObject(shell);

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to create shortcut: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Remove desktop shortcut
        /// </summary>
        public bool RemoveDesktopShortcut()
        {
            try
            {
                var desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
                var shortcutPath = Path.Combine(desktopPath, $"{AppName}.lnk");

                if (File.Exists(shortcutPath))
                {
                    File.Delete(shortcutPath);
                }
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to remove shortcut: {ex.Message}");
                return false;
            }
        }

        #endregion

        #region Start Menu Shortcut

        /// <summary>
        /// Create a Start Menu shortcut
        /// </summary>
        public bool CreateStartMenuShortcut()
        {
            try
            {
                var startMenuPath = Environment.GetFolderPath(Environment.SpecialFolder.StartMenu);
                var programsPath = Path.Combine(startMenuPath, "Programs");
                var shortcutPath = Path.Combine(programsPath, $"{AppName}.lnk");

                var shellType = Type.GetTypeFromProgID("WScript.Shell");
                if (shellType == null) return false;

                dynamic shell = Activator.CreateInstance(shellType)!;
                var shortcut = shell.CreateShortcut(shortcutPath);

                shortcut.TargetPath = AppPath;
                shortcut.WorkingDirectory = Path.GetDirectoryName(AppPath);
                shortcut.Description = "OMNIA - Ultimate Gaming Hub";
                shortcut.IconLocation = AppPath + ",0";
                shortcut.Save();

                Marshal.ReleaseComObject(shortcut);
                Marshal.ReleaseComObject(shell);

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to create Start Menu shortcut: {ex.Message}");
                return false;
            }
        }

        #endregion

        #region App Info

        /// <summary>
        /// Get the application executable path
        /// </summary>
        public string GetAppPath() => AppPath;

        /// <summary>
        /// Get the application directory
        /// </summary>
        public string GetAppDirectory() => Path.GetDirectoryName(AppPath) ?? AppDomain.CurrentDomain.BaseDirectory;

        /// <summary>
        /// Open the application folder in Explorer
        /// </summary>
        public void OpenAppFolder()
        {
            try
            {
                System.Diagnostics.Process.Start("explorer.exe", GetAppDirectory());
            }
            catch { }
        }

        #endregion
    }
}

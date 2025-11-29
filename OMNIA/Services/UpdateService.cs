using System;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using OMNIA.Models;

namespace OMNIA.Services
{
    /// <summary>
    /// Service for checking and downloading app updates
    /// </summary>
    public class UpdateService : IDisposable
    {
        private readonly SupabaseService _supabase;
        private readonly HttpClient _httpClient;
        private bool _isDisposed;

        public event EventHandler<UpdateCheckResult>? UpdateAvailable;
        public event EventHandler<int>? DownloadProgressChanged;
        public event EventHandler? DownloadCompleted;

        public UpdateService(SupabaseService supabase)
        {
            _supabase = supabase;
            _httpClient = new HttpClient();
        }

        /// <summary>
        /// Check if an update is available
        /// </summary>
        public async Task<UpdateCheckResult> CheckForUpdateAsync()
        {
            var result = new UpdateCheckResult
            {
                CurrentVersion = SupabaseConfig.CurrentAppVersion
            };

            try
            {
                var latestVersion = await _supabase.GetLatestVersionAsync();

                if (latestVersion == null)
                {
                    result.ErrorMessage = "Could not check for updates";
                    return result;
                }

                result.LatestVersion = latestVersion.Version;
                result.DownloadUrl = latestVersion.DownloadUrl;
                result.ReleaseNotes = latestVersion.ReleaseNotes;
                result.IsRequired = latestVersion.IsRequired;

                // Compare versions
                var current = new Version(SupabaseConfig.CurrentAppVersion);
                var latest = latestVersion.ParsedVersion;

                if (latest != null && latest > current)
                {
                    result.UpdateAvailable = true;
                    UpdateAvailable?.Invoke(this, result);
                }
            }
            catch (Exception ex)
            {
                result.ErrorMessage = $"Update check failed: {ex.Message}";
            }

            return result;
        }

        /// <summary>
        /// Download and install update
        /// </summary>
        public async Task<bool> DownloadAndInstallUpdateAsync(string downloadUrl)
        {
            try
            {
                var tempPath = Path.Combine(Path.GetTempPath(), "OMNIA_Update");
                Directory.CreateDirectory(tempPath);

                var fileName = Path.GetFileName(new Uri(downloadUrl).LocalPath);
                if (string.IsNullOrEmpty(fileName)) fileName = "OMNIA_Update.zip";

                var filePath = Path.Combine(tempPath, fileName);

                // Download with progress
                using var response = await _httpClient.GetAsync(downloadUrl, HttpCompletionOption.ResponseHeadersRead);
                response.EnsureSuccessStatusCode();

                var totalBytes = response.Content.Headers.ContentLength ?? -1L;
                var downloadedBytes = 0L;

                using (var contentStream = await response.Content.ReadAsStreamAsync())
                using (var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    var buffer = new byte[8192];
                    int bytesRead;

                    while ((bytesRead = await contentStream.ReadAsync(buffer, 0, buffer.Length)) > 0)
                    {
                        await fileStream.WriteAsync(buffer, 0, bytesRead);
                        downloadedBytes += bytesRead;

                        if (totalBytes > 0)
                        {
                            var progress = (int)((downloadedBytes * 100) / totalBytes);
                            DownloadProgressChanged?.Invoke(this, progress);
                        }
                    }
                }

                DownloadCompleted?.Invoke(this, EventArgs.Empty);

                // If it's an installer (.exe or .msi), run it
                if (filePath.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) ||
                    filePath.EndsWith(".msi", StringComparison.OrdinalIgnoreCase))
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = filePath,
                        UseShellExecute = true
                    });

                    // Exit the current application
                    System.Windows.Application.Current.Dispatcher.Invoke(() =>
                    {
                        System.Windows.Application.Current.Shutdown();
                    });

                    return true;
                }

                // If it's a zip, extract and run updater
                // For now, just open the folder
                Process.Start("explorer.exe", tempPath);
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Update download failed: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Check for updates on startup (non-blocking)
        /// </summary>
        public async void CheckForUpdateOnStartup()
        {
            try
            {
                // Wait a bit before checking
                await Task.Delay(5000);
                var result = await CheckForUpdateAsync();

                if (result.UpdateAvailable && result.IsRequired)
                {
                    // Force update for required versions
                    UpdateAvailable?.Invoke(this, result);
                }
            }
            catch { }
        }

        public void Dispose()
        {
            if (_isDisposed) return;
            _isDisposed = true;
            _httpClient.Dispose();
        }
    }
}

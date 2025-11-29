using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using Xunit;

namespace OMNIA.Tests.UI
{
    /// <summary>
    /// Base class for WPF UI tests
    /// Provides common setup/teardown and utility methods
    /// </summary>
    public abstract class WpfUITestBase : IDisposable
    {
        protected Process? AppProcess { get; private set; }
        protected string AppPath { get; }
        protected IntPtr MainWindowHandle { get; private set; }

        private const int DefaultTimeoutMs = 10000;
        private const int PollIntervalMs = 100;

        protected WpfUITestBase()
        {
            // Locate the application executable
            // Adjust path based on your build output location
            var baseDir = AppDomain.CurrentDomain.BaseDirectory;
            var solutionDir = Path.GetFullPath(Path.Combine(baseDir, "..", "..", "..", ".."));
            AppPath = Path.Combine(solutionDir, "OMNIA", "bin", "Debug", "net8.0-windows", "OMNIA.exe");

            if (!File.Exists(AppPath))
            {
                // Try Release build
                AppPath = Path.Combine(solutionDir, "OMNIA", "bin", "Release", "net8.0-windows", "OMNIA.exe");
            }
        }

        /// <summary>
        /// Launches the application for testing
        /// </summary>
        protected void LaunchApp()
        {
            if (!File.Exists(AppPath))
            {
                throw new FileNotFoundException($"OMNIA.exe not found at {AppPath}. Build the project first.");
            }

            AppProcess = Process.Start(new ProcessStartInfo
            {
                FileName = AppPath,
                UseShellExecute = false
            });

            // Wait for main window to appear
            WaitForMainWindow();
        }

        /// <summary>
        /// Waits for the main window to become available
        /// </summary>
        private void WaitForMainWindow(int timeoutMs = DefaultTimeoutMs)
        {
            var stopwatch = Stopwatch.StartNew();

            while (stopwatch.ElapsedMilliseconds < timeoutMs)
            {
                if (AppProcess == null || AppProcess.HasExited)
                {
                    throw new InvalidOperationException("Application exited unexpectedly");
                }

                AppProcess.Refresh();

                if (AppProcess.MainWindowHandle != IntPtr.Zero)
                {
                    MainWindowHandle = AppProcess.MainWindowHandle;
                    return;
                }

                Thread.Sleep(PollIntervalMs);
            }

            throw new TimeoutException($"Main window did not appear within {timeoutMs}ms");
        }

        /// <summary>
        /// Waits for a condition to become true
        /// </summary>
        protected bool WaitFor(Func<bool> condition, int timeoutMs = DefaultTimeoutMs)
        {
            var stopwatch = Stopwatch.StartNew();

            while (stopwatch.ElapsedMilliseconds < timeoutMs)
            {
                if (condition())
                {
                    return true;
                }

                Thread.Sleep(PollIntervalMs);
            }

            return false;
        }

        /// <summary>
        /// Sends keyboard input to the application
        /// </summary>
        protected void SendKeys(string keys)
        {
            // Ensure window is focused
            if (MainWindowHandle != IntPtr.Zero)
            {
                NativeMethods.SetForegroundWindow(MainWindowHandle);
                Thread.Sleep(100);
            }

            System.Windows.Forms.SendKeys.SendWait(keys);
        }

        /// <summary>
        /// Takes a screenshot for debugging failed tests
        /// </summary>
        protected void TakeScreenshot(string name)
        {
            var screenshotDir = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Screenshots"
            );

            Directory.CreateDirectory(screenshotDir);

            var path = Path.Combine(
                screenshotDir,
                $"{name}_{DateTime.Now:yyyyMMdd_HHmmss}.png"
            );

            // Use Windows API to capture screen
            // Implementation would use Graphics.CopyFromScreen or similar
        }

        /// <summary>
        /// Gets the process memory usage in MB
        /// </summary>
        protected double GetMemoryUsageMB()
        {
            if (AppProcess == null) return 0;

            AppProcess.Refresh();
            return AppProcess.WorkingSet64 / (1024.0 * 1024.0);
        }

        /// <summary>
        /// Verifies the application is still running
        /// </summary>
        protected void AssertAppRunning()
        {
            Assert.NotNull(AppProcess);
            Assert.False(AppProcess!.HasExited, "Application has exited unexpectedly");
        }

        public void Dispose()
        {
            if (AppProcess != null && !AppProcess.HasExited)
            {
                try
                {
                    AppProcess.CloseMainWindow();

                    // Wait for graceful shutdown
                    if (!AppProcess.WaitForExit(5000))
                    {
                        AppProcess.Kill();
                    }
                }
                catch
                {
                    // Ignore errors during cleanup
                }
                finally
                {
                    AppProcess.Dispose();
                }
            }
        }

        /// <summary>
        /// Native methods for window manipulation
        /// </summary>
        private static class NativeMethods
        {
            [System.Runtime.InteropServices.DllImport("user32.dll")]
            public static extern bool SetForegroundWindow(IntPtr hWnd);

            [System.Runtime.InteropServices.DllImport("user32.dll")]
            public static extern IntPtr FindWindow(string? lpClassName, string lpWindowName);
        }
    }
}

using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Interop;
using OMNIA.Utils;

namespace OMNIA.Controls
{
    /// <summary>
    /// Control that hosts an external Windows process inside a WPF container
    /// </summary>
    public class WindowHost : HwndHost
    {
        private IntPtr _hostedWindowHandle = IntPtr.Zero;
        private Process? _hostedProcess = null;
        private IntPtr _hostHandle = IntPtr.Zero;

        public string ProcessName { get; set; } = string.Empty;
        public string ProcessArguments { get; set; } = string.Empty;

        public event EventHandler<string>? EmbeddingFailed;

        protected override HandleRef BuildWindowCore(HandleRef hwndParent)
        {
            _hostHandle = IntPtr.Zero;

            try
            {
                // Create a child window to host the external process
                _hostHandle = CreateWindowEx(
                    0, "static", "",
                    WindowsInterop.WS_CHILD | WindowsInterop.WS_VISIBLE,
                    0, 0, 800, 600,
                    hwndParent.Handle,
                    IntPtr.Zero,
                    IntPtr.Zero,
                    IntPtr.Zero);

                if (_hostHandle == IntPtr.Zero)
                {
                    throw new Exception("Failed to create host window");
                }

                // Start the external process
                var startInfo = new ProcessStartInfo
                {
                    FileName = ProcessName,
                    Arguments = ProcessArguments,
                    UseShellExecute = true
                };

                _hostedProcess = Process.Start(startInfo);

                if (_hostedProcess != null)
                {
                    // Wait for the process to create its main window with retry logic
                    bool isIdle = _hostedProcess.WaitForInputIdle(5000);

                    if (!isIdle)
                    {
                        throw new Exception("Process did not become idle within timeout period");
                    }

                    // Retry getting the main window handle with improved logic
                    int retries = 0;
                    const int maxRetries = 30;

                    while (_hostedWindowHandle == IntPtr.Zero && retries < maxRetries)
                    {
                        _hostedProcess.Refresh();
                        _hostedWindowHandle = _hostedProcess.MainWindowHandle;

                        // Also try to enumerate all windows owned by this process
                        if (_hostedWindowHandle == IntPtr.Zero)
                        {
                            _hostedWindowHandle = FindMainWindow(_hostedProcess.Id);
                        }

                        if (_hostedWindowHandle == IntPtr.Zero)
                        {
                            Thread.Sleep(100);
                            retries++;
                        }
                    }

                    if (_hostedWindowHandle != IntPtr.Zero)
                    {
                        // Verify the window is valid before proceeding
                        if (!WindowsInterop.IsWindow(_hostedWindowHandle))
                        {
                            throw new Exception("Obtained window handle is invalid");
                        }

                        // Remove window decorations and make it a child window
                        int style = WindowsInterop.GetWindowLong(_hostedWindowHandle, WindowsInterop.GWL_STYLE);
                        style &= ~(WindowsInterop.WS_CAPTION | WindowsInterop.WS_THICKFRAME | WindowsInterop.WS_MINIMIZE | WindowsInterop.WS_MAXIMIZEBOX | WindowsInterop.WS_SYSMENU);
                        style |= WindowsInterop.WS_CHILD;
                        WindowsInterop.SetWindowLong(_hostedWindowHandle, WindowsInterop.GWL_STYLE, style);

                        // Set the parent to our host window
                        IntPtr result = WindowsInterop.SetParent(_hostedWindowHandle, _hostHandle);
                        if (result == IntPtr.Zero)
                        {
                            throw new Exception("Failed to set window parent - Task Manager may be protected by Windows security");
                        }

                        // Show and position the window
                        WindowsInterop.ShowWindow(_hostedWindowHandle, WindowsInterop.SW_SHOW);
                        WindowsInterop.MoveWindow(_hostedWindowHandle, 0, 0, 800, 600, true);
                    }
                    else
                    {
                        throw new Exception("Could not obtain Task Manager window handle. Modern Windows versions prevent embedding Task Manager due to security restrictions.");
                    }
                }
                else
                {
                    throw new Exception("Failed to start the process");
                }
            }
            catch (Exception ex)
            {
                // Clean up the process if it was started
                if (_hostedProcess != null && !_hostedProcess.HasExited)
                {
                    try
                    {
                        _hostedProcess.Kill();
                        _hostedProcess.Dispose();
                    }
                    catch { }
                    _hostedProcess = null;
                }

                // Notify that embedding failed
                EmbeddingFailed?.Invoke(this, ex.Message);

                // Ensure we still return a valid host handle
                if (_hostHandle == IntPtr.Zero)
                {
                    _hostHandle = CreateWindowEx(
                        0, "static", "",
                        WindowsInterop.WS_CHILD | WindowsInterop.WS_VISIBLE,
                        0, 0, 800, 600,
                        hwndParent.Handle,
                        IntPtr.Zero,
                        IntPtr.Zero,
                        IntPtr.Zero);
                }
            }

            return new HandleRef(this, _hostHandle);
        }

        /// <summary>
        /// Finds the main window handle for a process by enumerating all windows
        /// </summary>
        private IntPtr FindMainWindow(int processId)
        {
            IntPtr foundWindow = IntPtr.Zero;

            WindowsInterop.EnumWindows((hWnd, lParam) =>
            {
                WindowsInterop.GetWindowThreadProcessId(hWnd, out int windowProcessId);

                if (windowProcessId == processId && WindowsInterop.IsWindowVisible(hWnd))
                {
                    foundWindow = hWnd;
                    return false; // Stop enumeration
                }

                return true; // Continue enumeration
            }, IntPtr.Zero);

            return foundWindow;
        }

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr CreateWindowEx(
            int dwExStyle, string lpClassName, string lpWindowName, int dwStyle,
            int x, int y, int nWidth, int nHeight, IntPtr hWndParent, IntPtr hMenu,
            IntPtr hInstance, IntPtr lpParam);

        protected override void DestroyWindowCore(HandleRef hwnd)
        {
            try
            {
                if (_hostedProcess != null && !_hostedProcess.HasExited)
                {
                    _hostedProcess.Kill();
                    _hostedProcess.Dispose();
                }
            }
            catch { }
        }

        protected override IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            return base.WndProc(hwnd, msg, wParam, lParam, ref handled);
        }

        protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
        {
            base.OnRenderSizeChanged(sizeInfo);

            if (_hostedWindowHandle != IntPtr.Zero)
            {
                // Resize the hosted window to match our container
                WindowsInterop.MoveWindow(
                    _hostedWindowHandle,
                    0, 0,
                    (int)sizeInfo.NewSize.Width,
                    (int)sizeInfo.NewSize.Height,
                    true);
            }
        }
    }
}

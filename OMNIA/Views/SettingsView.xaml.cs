using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using OMNIA.Services;

namespace OMNIA.Views
{
    public partial class SettingsView : Page
    {
        private bool _isUpdatingCombo = false;
        private readonly WindowsIntegrationService _windowsService;

        public SettingsView()
        {
            InitializeComponent();
            _windowsService = new WindowsIntegrationService();
            this.Loaded += SettingsView_Loaded;
        }

        private void SettingsView_Loaded(object sender, RoutedEventArgs e)
        {
            UpdateCurrentSizeDisplay();
            SelectMatchingPreset();
            LoadWindowsIntegrationStatus();
        }

        #region Windows Integration

        private void LoadWindowsIntegrationStatus()
        {
            // Load startup status
            if (StartupToggle != null)
            {
                StartupToggle.IsChecked = _windowsService.IsStartupEnabled();
            }

            // Load desktop shortcut status
            if (DesktopShortcutToggle != null)
            {
                DesktopShortcutToggle.IsChecked = _windowsService.DesktopShortcutExists();
            }
        }

        private void StartupToggle_Click(object sender, RoutedEventArgs e)
        {
            if (sender is ToggleButton toggle)
            {
                var enabled = toggle.IsChecked == true;
                var success = _windowsService.SetStartupEnabled(enabled);

                if (!success)
                {
                    // Revert toggle if failed
                    toggle.IsChecked = !enabled;
                    MessageBox.Show(
                        "Failed to update startup settings. Please try running as administrator.",
                        "Error",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                }
                else if (enabled)
                {
                    // Show confirmation
                    MessageBox.Show(
                        "OMNIA will now start automatically when you log in to Windows.",
                        "Startup Enabled",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
            }
        }

        private void DesktopShortcutToggle_Click(object sender, RoutedEventArgs e)
        {
            if (sender is ToggleButton toggle)
            {
                bool success;
                if (toggle.IsChecked == true)
                {
                    success = _windowsService.CreateDesktopShortcut();
                    if (success)
                    {
                        MessageBox.Show(
                            "Desktop shortcut created successfully!",
                            "Shortcut Created",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);
                    }
                }
                else
                {
                    success = _windowsService.RemoveDesktopShortcut();
                }

                if (!success)
                {
                    toggle.IsChecked = !toggle.IsChecked;
                    MessageBox.Show(
                        "Failed to update desktop shortcut.",
                        "Error",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                }
            }
        }

        private void CreateShortcut_Click(object sender, RoutedEventArgs e)
        {
            var success = _windowsService.CreateDesktopShortcut();
            if (success)
            {
                if (DesktopShortcutToggle != null)
                {
                    DesktopShortcutToggle.IsChecked = true;
                }
                MessageBox.Show(
                    "Desktop shortcut created successfully!\n\nYou can find OMNIA on your desktop.",
                    "Shortcut Created",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show(
                    "Failed to create desktop shortcut.",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void CreateStartMenuShortcut_Click(object sender, RoutedEventArgs e)
        {
            var success = _windowsService.CreateStartMenuShortcut();
            if (success)
            {
                MessageBox.Show(
                    "Start Menu shortcut created successfully!\n\nYou can find OMNIA in your Start Menu.",
                    "Shortcut Created",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show(
                    "Failed to create Start Menu shortcut.",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void OpenAppFolder_Click(object sender, RoutedEventArgs e)
        {
            _windowsService.OpenAppFolder();
        }

        #endregion

        #region Window Size

        private void WindowSizeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isUpdatingCombo)
                return;

            if (WindowSizeCombo?.SelectedItem is ComboBoxItem selectedItem && selectedItem.Tag is string size)
            {
                var mainWindow = Application.Current.MainWindow;
                if (mainWindow == null || size == "custom")
                    return;

                var parts = size.Split('x');
                if (parts.Length == 2 && int.TryParse(parts[0], out int width) && int.TryParse(parts[1], out int height))
                {
                    // Restore from maximized if needed
                    if (mainWindow.WindowState == WindowState.Maximized)
                    {
                        mainWindow.WindowState = WindowState.Normal;
                    }

                    mainWindow.Width = width;
                    mainWindow.Height = height;
                    UpdateCurrentSizeDisplay();
                }
            }
        }

        private void ResetWindowSize_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = Application.Current.MainWindow;
            if (mainWindow == null)
                return;

            // Restore from maximized if needed
            if (mainWindow.WindowState == WindowState.Maximized)
            {
                mainWindow.WindowState = WindowState.Normal;
            }

            mainWindow.Width = 1600;
            mainWindow.Height = 900;
            UpdateCurrentSizeDisplay();
            SelectMatchingPreset();
        }

        private void CenterWindow_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = Application.Current.MainWindow;
            if (mainWindow == null)
                return;

            var screenWidth = SystemParameters.WorkArea.Width;
            var screenHeight = SystemParameters.WorkArea.Height;

            mainWindow.Left = (screenWidth - mainWindow.Width) / 2;
            mainWindow.Top = (screenHeight - mainWindow.Height) / 2;
        }

        private void UpdateCurrentSizeDisplay()
        {
            var mainWindow = Application.Current.MainWindow;
            if (mainWindow != null && CurrentSizeText != null)
            {
                // Use RestoreBounds when maximized to show the "normal" size
                var width = mainWindow.WindowState == WindowState.Maximized
                    ? mainWindow.RestoreBounds.Width
                    : mainWindow.Width;
                var height = mainWindow.WindowState == WindowState.Maximized
                    ? mainWindow.RestoreBounds.Height
                    : mainWindow.Height;

                CurrentSizeText.Text = $"{(int)width} x {(int)height}";
            }
        }

        private void SelectMatchingPreset()
        {
            var mainWindow = Application.Current.MainWindow;
            if (mainWindow == null || WindowSizeCombo == null)
                return;

            _isUpdatingCombo = true;

            var width = mainWindow.WindowState == WindowState.Maximized
                ? (int)mainWindow.RestoreBounds.Width
                : (int)mainWindow.Width;
            var height = mainWindow.WindowState == WindowState.Maximized
                ? (int)mainWindow.RestoreBounds.Height
                : (int)mainWindow.Height;

            var sizeTag = $"{width}x{height}";
            bool found = false;

            foreach (ComboBoxItem item in WindowSizeCombo.Items)
            {
                if (item.Tag?.ToString() == sizeTag)
                {
                    WindowSizeCombo.SelectedItem = item;
                    found = true;
                    break;
                }
            }

            // If no preset matches, select "Custom"
            if (!found)
            {
                foreach (ComboBoxItem item in WindowSizeCombo.Items)
                {
                    if (item.Tag?.ToString() == "custom")
                    {
                        WindowSizeCombo.SelectedItem = item;
                        break;
                    }
                }
            }

            _isUpdatingCombo = false;
        }

        #endregion
    }
}

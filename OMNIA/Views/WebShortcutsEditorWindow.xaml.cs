using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;
using OMNIA.Models;

namespace OMNIA.Views
{
    public partial class WebShortcutsEditorWindow : Window
    {
        private static readonly string ShortcutsFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "OMNIA", "webshortcuts.json");

        public ObservableCollection<WebShortcut> Shortcuts { get; } = new();
        public bool WasSaved { get; private set; }

        // Available colors for shortcuts
        private readonly string[] _colors = new[]
        {
            "#9146FF", // Twitch purple
            "#FF0000", // YouTube red
            "#53FC18", // Kick green
            "#1DA1F2", // Twitter blue
            "#FF4500", // Reddit orange
            "#7289DA", // Discord blurple
            "#E4405F", // Instagram pink
            "#0A66C2", // LinkedIn blue
            "#1DB954", // Spotify green
            "#F97316", // Orange
            "#8B5CF6", // Purple
            "#EC4899"  // Pink
        };
        private int _colorIndex = 0;

        public WebShortcutsEditorWindow()
        {
            InitializeComponent();
            LoadShortcuts();
            ShortcutsList.ItemsSource = Shortcuts;
        }

        private void LoadShortcuts()
        {
            try
            {
                if (File.Exists(ShortcutsFilePath))
                {
                    var json = File.ReadAllText(ShortcutsFilePath);
                    var shortcuts = JsonSerializer.Deserialize<WebShortcut[]>(json);
                    if (shortcuts != null)
                    {
                        foreach (var shortcut in shortcuts)
                        {
                            Shortcuts.Add(shortcut);
                        }
                    }
                }
                else
                {
                    // Add default shortcuts if no file exists
                    Shortcuts.Add(new WebShortcut { Name = "Twitch", Url = "https://www.twitch.tv", IconColor = "#9146FF", IconGlyph = "\uE774" });
                    Shortcuts.Add(new WebShortcut { Name = "YouTube", Url = "https://www.youtube.com/gaming", IconColor = "#FF0000", IconGlyph = "\uE768" });
                    Shortcuts.Add(new WebShortcut { Name = "Kick", Url = "https://kick.com", IconColor = "#53FC18", IconGlyph = "\uE786" });
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to load shortcuts: {ex.Message}");
                // Add defaults on error
                Shortcuts.Add(new WebShortcut { Name = "Twitch", Url = "https://www.twitch.tv", IconColor = "#9146FF", IconGlyph = "\uE774" });
                Shortcuts.Add(new WebShortcut { Name = "YouTube", Url = "https://www.youtube.com/gaming", IconColor = "#FF0000", IconGlyph = "\uE768" });
                Shortcuts.Add(new WebShortcut { Name = "Kick", Url = "https://kick.com", IconColor = "#53FC18", IconGlyph = "\uE786" });
            }
        }

        private void SaveShortcuts()
        {
            try
            {
                var directory = Path.GetDirectoryName(ShortcutsFilePath);
                if (directory != null)
                {
                    Directory.CreateDirectory(directory);
                }

                var json = JsonSerializer.Serialize(Shortcuts, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(ShortcutsFilePath, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to save shortcuts: {ex.Message}");
                MessageBox.Show($"Failed to save shortcuts: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 1)
            {
                DragMove();
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            SaveShortcuts();
            WasSaved = true;
            DialogResult = true;
            Close();
        }

        private void AddShortcut_Click(object sender, RoutedEventArgs e)
        {
            var name = NewNameTextBox.Text?.Trim();
            var url = NewUrlTextBox.Text?.Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(url))
            {
                MessageBox.Show("Please enter both a name and URL for the shortcut.", "Missing Information",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Ensure URL has a protocol
            if (!url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                !url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                url = "https://" + url;
            }

            // Pick a color from the rotation
            var color = _colors[_colorIndex % _colors.Length];
            _colorIndex++;

            Shortcuts.Add(new WebShortcut
            {
                Name = name,
                Url = url,
                IconColor = color,
                IconGlyph = "\uE774" // Default globe/link icon
            });

            // Clear input fields
            NewNameTextBox.Text = string.Empty;
            NewUrlTextBox.Text = string.Empty;
        }

        private void DeleteShortcut_Click(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.Button button && button.Tag is WebShortcut shortcut)
            {
                Shortcuts.Remove(shortcut);
            }
        }
    }
}

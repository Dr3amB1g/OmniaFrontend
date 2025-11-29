using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using OMNIA.Models;

namespace OMNIA.Services
{
    public class WebShortcutsService
    {
        private static readonly string ShortcutsFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "OMNIA", "webshortcuts.json");

        public List<WebShortcut> LoadShortcuts()
        {
            try
            {
                if (File.Exists(ShortcutsFilePath))
                {
                    var json = File.ReadAllText(ShortcutsFilePath);
                    var shortcuts = JsonSerializer.Deserialize<List<WebShortcut>>(json);
                    if (shortcuts != null && shortcuts.Count > 0)
                    {
                        return shortcuts;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to load shortcuts: {ex.Message}");
            }

            // Return default shortcuts
            return GetDefaultShortcuts();
        }

        public void SaveShortcuts(List<WebShortcut> shortcuts)
        {
            try
            {
                var directory = Path.GetDirectoryName(ShortcutsFilePath);
                if (directory != null)
                {
                    Directory.CreateDirectory(directory);
                }

                var json = JsonSerializer.Serialize(shortcuts, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(ShortcutsFilePath, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to save shortcuts: {ex.Message}");
            }
        }

        private List<WebShortcut> GetDefaultShortcuts()
        {
            return new List<WebShortcut>
            {
                new WebShortcut { Name = "Twitch", Url = "https://www.twitch.tv", IconColor = "#9146FF", IconGlyph = "\uE774" },
                new WebShortcut { Name = "YouTube", Url = "https://www.youtube.com/gaming", IconColor = "#FF0000", IconGlyph = "\uE768" },
                new WebShortcut { Name = "Kick", Url = "https://kick.com", IconColor = "#53FC18", IconGlyph = "\uE786" }
            };
        }
    }
}

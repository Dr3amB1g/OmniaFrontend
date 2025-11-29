using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;

namespace OMNIA.Services
{
    public class GamePreferencesService
    {
        private static readonly string AppDataPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "OMNIA"
        );
        private static readonly string PreferencesFilePath = Path.Combine(AppDataPath, "game_preferences.json");

        public GamePreferencesService()
        {
            // Ensure the directory exists
            if (!Directory.Exists(AppDataPath))
            {
                Directory.CreateDirectory(AppDataPath);
            }
        }

        public HashSet<string> LoadFavorites()
        {
            try
            {
                if (!File.Exists(PreferencesFilePath))
                {
                    return new HashSet<string>();
                }

                var json = File.ReadAllText(PreferencesFilePath);
                var prefs = JsonConvert.DeserializeObject<GamePreferences>(json);
                return new HashSet<string>(prefs?.FavoriteGameNames ?? new List<string>());
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading game preferences: {ex.Message}");
                return new HashSet<string>();
            }
        }

        public void SaveFavorites(IEnumerable<string> favoriteGameNames)
        {
            try
            {
                var prefs = new GamePreferences
                {
                    FavoriteGameNames = favoriteGameNames.ToList()
                };

                var json = JsonConvert.SerializeObject(prefs, Formatting.Indented);
                File.WriteAllText(PreferencesFilePath, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving game preferences: {ex.Message}");
            }
        }

        public void ToggleFavorite(string gameName, bool isFavorite)
        {
            var favorites = LoadFavorites();

            if (isFavorite)
            {
                favorites.Add(gameName);
            }
            else
            {
                favorites.Remove(gameName);
            }

            SaveFavorites(favorites);
        }

        private class GamePreferences
        {
            public List<string> FavoriteGameNames { get; set; } = new List<string>();
        }
    }
}

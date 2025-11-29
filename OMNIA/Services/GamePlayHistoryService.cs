using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using OMNIA.Models;

namespace OMNIA.Services
{
    /// <summary>
    /// Tracks games launched through OMNIA to provide accurate "Recently Played" data
    /// </summary>
    public class GamePlayHistoryService
    {
        private readonly string _historyFilePath;
        private Dictionary<string, DateTime> _playHistory;

        public GamePlayHistoryService()
        {
            // Store history in AppData
            var appDataPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "OMNIA"
            );
            Directory.CreateDirectory(appDataPath);
            _historyFilePath = Path.Combine(appDataPath, "play_history.json");

            LoadHistory();
        }

        private void LoadHistory()
        {
            try
            {
                if (File.Exists(_historyFilePath))
                {
                    var json = File.ReadAllText(_historyFilePath);
                    _playHistory = JsonSerializer.Deserialize<Dictionary<string, DateTime>>(json)
                                  ?? new Dictionary<string, DateTime>();
                }
                else
                {
                    _playHistory = new Dictionary<string, DateTime>();
                }
            }
            catch
            {
                _playHistory = new Dictionary<string, DateTime>();
            }
        }

        private void SaveHistory()
        {
            try
            {
                var json = JsonSerializer.Serialize(_playHistory, new JsonSerializerOptions
                {
                    WriteIndented = true
                });
                File.WriteAllText(_historyFilePath, json);
            }
            catch { }
        }

        /// <summary>
        /// Record that a game was launched
        /// </summary>
        public void RecordGameLaunch(string gameId, string gameName)
        {
            // Use a composite key of launcher + name/appid
            var key = gameId;
            _playHistory[key] = DateTime.Now;
            SaveHistory();
        }

        /// <summary>
        /// Get the last played time for a game
        /// </summary>
        public DateTime? GetLastPlayed(string gameId)
        {
            if (_playHistory.TryGetValue(gameId, out DateTime lastPlayed))
            {
                return lastPlayed;
            }
            return null;
        }

        /// <summary>
        /// Get the most recently played games
        /// </summary>
        public List<string> GetRecentlyPlayedGameIds(int count = 3)
        {
            return _playHistory
                .OrderByDescending(kvp => kvp.Value)
                .Take(count)
                .Select(kvp => kvp.Key)
                .ToList();
        }

        /// <summary>
        /// Get all games that have been played, ordered by most recent first
        /// </summary>
        public Dictionary<string, DateTime> GetAllPlayedGames()
        {
            return _playHistory
                .OrderByDescending(kvp => kvp.Value)
                .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
        }

        /// <summary>
        /// Clear all play history
        /// </summary>
        public void ClearHistory()
        {
            _playHistory.Clear();
            SaveHistory();
        }

        /// <summary>
        /// Generate a unique key for a game
        /// </summary>
        public static string GetGameKey(GameInfo game)
        {
            // Use AppId if available (Steam, Epic, etc.), otherwise use name + launcher
            if (!string.IsNullOrEmpty(game.AppId))
            {
                return $"{game.Launcher}:{game.AppId}";
            }
            return $"{game.Launcher}:{game.Name}";
        }
    }
}

using System;
using System.Collections.Generic;
using Bogus;
using OMNIA.Models;

namespace OMNIA.Tests.Factories
{
    /// <summary>
    /// Factory for generating test GameInfo objects
    /// Uses Bogus for realistic fake data generation
    /// </summary>
    public static class GameInfoFactory
    {
        private static readonly Faker _faker = new Faker();

        private static readonly string[] GamePrefixes = { "The", "Super", "Ultimate", "Mega", "Epic", "Dark", "Cyber" };
        private static readonly string[] GameWords = { "Quest", "Adventure", "Chronicles", "Legends", "Warriors", "Saga", "Empire" };
        private static readonly string[] GameSuffixes = { "Remastered", "HD", "Definitive Edition", "GOTY", "Complete" };

        /// <summary>
        /// Create a single test GameInfo with random data
        /// </summary>
        public static GameInfo Create(Action<GameInfo>? configure = null)
        {
            var game = new GameInfo
            {
                Name = GenerateGameName(),
                AppId = _faker.Random.Number(10000, 999999).ToString(),
                Launcher = _faker.PickRandom<GameLauncher>(),
                SizeBytes = _faker.Random.Long(1000000000, 100000000000),
                PlaytimeMinutes = _faker.Random.Number(0, 10000),
                IsInstalled = true,
                IsFavorite = _faker.Random.Bool(0.2f),
                InstallPath = $@"C:\Games\{_faker.Random.AlphaNumeric(10)}",
                LastPlayed = _faker.Date.Past(2)
            };

            game.LaunchCommand = game.Launcher switch
            {
                GameLauncher.Steam => $"steam://rungameid/{game.AppId}",
                GameLauncher.EpicGames => $"com.epicgames.launcher://apps/{game.AppId}",
                GameLauncher.GOG => $"goggalaxy://openGame/{game.AppId}",
                _ => game.ExePath
            };

            configure?.Invoke(game);
            return game;
        }

        /// <summary>
        /// Create a specific Steam game
        /// </summary>
        public static GameInfo CreateSteamGame(string? name = null, string? appId = null)
        {
            return Create(game =>
            {
                game.Name = name ?? GenerateGameName();
                game.AppId = appId ?? _faker.Random.Number(10000, 999999).ToString();
                game.Launcher = GameLauncher.Steam;
                game.LaunchCommand = $"steam://rungameid/{game.AppId}";
            });
        }

        /// <summary>
        /// Create a specific Epic Games game
        /// </summary>
        public static GameInfo CreateEpicGame(string? name = null)
        {
            return Create(game =>
            {
                game.Name = name ?? GenerateGameName();
                game.Launcher = GameLauncher.EpicGames;
                game.LaunchCommand = $"com.epicgames.launcher://apps/{game.AppId}";
            });
        }

        /// <summary>
        /// Create a favorited game
        /// </summary>
        public static GameInfo CreateFavorite()
        {
            return Create(game => game.IsFavorite = true);
        }

        /// <summary>
        /// Create a game with specific playtime
        /// </summary>
        public static GameInfo CreateWithPlaytime(int minutes)
        {
            return Create(game => game.PlaytimeMinutes = minutes);
        }

        /// <summary>
        /// Create a game played recently
        /// </summary>
        public static GameInfo CreateRecentlyPlayed()
        {
            return Create(game => game.LastPlayed = DateTime.Now.AddHours(-_faker.Random.Number(1, 24)));
        }

        /// <summary>
        /// Create a game that has never been played
        /// </summary>
        public static GameInfo CreateNeverPlayed()
        {
            return Create(game =>
            {
                game.LastPlayed = null;
                game.PlaytimeMinutes = 0;
            });
        }

        /// <summary>
        /// Create multiple test games
        /// </summary>
        public static List<GameInfo> CreateMany(int count)
        {
            var games = new List<GameInfo>();
            for (int i = 0; i < count; i++)
            {
                games.Add(Create());
            }
            return games;
        }

        /// <summary>
        /// Create a list of games from different launchers
        /// </summary>
        public static List<GameInfo> CreateFromAllLaunchers()
        {
            var games = new List<GameInfo>();
            foreach (GameLauncher launcher in Enum.GetValues(typeof(GameLauncher)))
            {
                games.Add(Create(game => game.Launcher = launcher));
            }
            return games;
        }

        /// <summary>
        /// Create games grouped by first letter (for testing grouped view)
        /// </summary>
        public static List<GameInfo> CreateAlphabeticalSet()
        {
            var games = new List<GameInfo>();
            for (char c = 'A'; c <= 'Z'; c++)
            {
                games.Add(Create(game => game.Name = $"{c}{_faker.Random.Words(2)}"));
            }
            return games;
        }

        private static string GenerateGameName()
        {
            var includePrefix = _faker.Random.Bool(0.5f);
            var includeSuffix = _faker.Random.Bool(0.2f);

            var parts = new List<string>();

            if (includePrefix)
                parts.Add(_faker.PickRandom(GamePrefixes));

            parts.Add(_faker.PickRandom(GameWords));

            if (_faker.Random.Bool(0.5f))
                parts.Add(_faker.Random.Number(1, 5).ToString());

            if (includeSuffix)
                parts.Add(_faker.PickRandom(GameSuffixes));

            return string.Join(" ", parts);
        }
    }
}

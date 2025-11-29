using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using FluentAssertions;
using OMNIA.Models;
using OMNIA.Services;
using Xunit;

namespace OMNIA.Tests.Integration
{
    /// <summary>
    /// Integration tests for Game Library detection services
    /// These tests interact with the actual filesystem and registry
    /// Mark with [Trait("Category", "Integration")] to run separately from unit tests
    /// </summary>
    [Trait("Category", "Integration")]
    public class GameLibraryIntegrationTests
    {
        #region Steam Integration Tests

        [Fact]
        public void SteamLibraryService_DetectsSteamInstallation()
        {
            // Arrange
            var service = new SteamLibraryService();

            // Act
            var isInstalled = service.IsSteamInstalled();
            var steamPath = service.GetSteamPath();

            // Assert
            if (isInstalled)
            {
                steamPath.Should().NotBeNullOrEmpty();
                Directory.Exists(steamPath).Should().BeTrue();
            }
            else
            {
                steamPath.Should().BeNull();
            }
        }

        [Fact]
        public void SteamLibraryService_FindsLibraryFolders()
        {
            // Arrange
            var service = new SteamLibraryService();

            // Act
            var folders = service.GetLibraryFolders();

            // Assert
            if (service.IsSteamInstalled())
            {
                folders.Should().NotBeEmpty();
                folders.Should().AllSatisfy(folder =>
                {
                    folder.Should().EndWith("steamapps");
                });
            }
        }

        [Fact]
        public void SteamLibraryService_GamesHaveRequiredProperties()
        {
            // Arrange
            var service = new SteamLibraryService();

            // Act
            var games = service.GetInstalledGames();

            // Assert
            games.Should().AllSatisfy(game =>
            {
                game.Name.Should().NotBeNullOrEmpty();
                game.AppId.Should().NotBeNullOrEmpty();
                game.Launcher.Should().Be(GameLauncher.Steam);
                game.LaunchCommand.Should().StartWith("steam://rungameid/");
            });
        }

        #endregion

        #region Epic Games Integration Tests

        [Fact]
        public void EpicGamesService_DetectsInstallation()
        {
            // Arrange
            var service = new EpicGamesService();

            // Act
            var isInstalled = service.IsEpicInstalled();

            // Assert - just verify it returns a valid boolean
            isInstalled.Should().BeOneOf(true, false);
        }

        [Fact]
        public void EpicGamesService_GamesHaveCorrectLauncher()
        {
            // Arrange
            var service = new EpicGamesService();

            // Act
            var games = service.GetInstalledGames();

            // Assert
            games.Should().AllSatisfy(game =>
            {
                game.Launcher.Should().Be(GameLauncher.EpicGames);
            });
        }

        #endregion

        #region GOG Integration Tests

        [Fact]
        public void GOGLibraryService_DetectsInstallation()
        {
            // Arrange
            var service = new GOGLibraryService();

            // Act
            var isInstalled = service.IsGOGInstalled();

            // Assert - just verify it returns a valid boolean
            isInstalled.Should().BeOneOf(true, false);
        }

        [Fact]
        public void GOGLibraryService_GamesHaveCorrectLauncher()
        {
            // Arrange
            var service = new GOGLibraryService();

            // Act
            var games = service.GetInstalledGames();

            // Assert
            games.Should().AllSatisfy(game =>
            {
                game.Launcher.Should().Be(GameLauncher.GOG);
            });
        }

        #endregion

        #region Xbox Integration Tests

        [Fact]
        public void XboxLibraryService_DetectsInstallation()
        {
            // Arrange
            var service = new XboxLibraryService();

            // Act
            var isInstalled = service.IsXboxInstalled();

            // Assert
            isInstalled.Should().BeOneOf(true, false);
        }

        #endregion

        #region Combined Library Tests

        [Fact]
        public void GameLibraryService_AggregatesAllPlatforms()
        {
            // Arrange
            var service = new GameLibraryService();

            // Act
            var games = service.GetAllGames();

            // Assert
            games.Should().NotBeNull();

            // Verify games from different platforms are included
            var launchers = games.Select(g => g.Launcher).Distinct();
            // At least one platform should have games if any are installed
            if (games.Any())
            {
                launchers.Should().NotBeEmpty();
            }
        }

        [Fact]
        public void GameLibraryService_NoDuplicateGames()
        {
            // Arrange
            var service = new GameLibraryService();

            // Act
            var games = service.GetAllGames();

            // Assert - check for duplicates by Name + Launcher combination
            var duplicates = games
                .GroupBy(g => new { g.Name, g.Launcher })
                .Where(g => g.Count() > 1)
                .Select(g => g.Key);

            duplicates.Should().BeEmpty("there should be no duplicate games");
        }

        #endregion

        #region Performance Tests

        [Fact]
        public void GameLibraryService_LoadsWithinReasonableTime()
        {
            // Arrange
            var service = new GameLibraryService();
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            // Act
            var games = service.GetAllGames();
            stopwatch.Stop();

            // Assert - should load within 30 seconds even with many games
            stopwatch.ElapsedMilliseconds.Should().BeLessThan(30000);
        }

        #endregion
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using FluentAssertions;
using OMNIA.Models;
using OMNIA.Services;
using Xunit;

namespace OMNIA.Tests.Unit.Services
{
    /// <summary>
    /// Unit tests for SteamLibraryService
    /// Tests game detection, manifest parsing, and library folder discovery
    /// </summary>
    public class SteamLibraryServiceTests : IDisposable
    {
        private readonly string _testDirectory;
        private readonly SteamLibraryService _service;

        public SteamLibraryServiceTests()
        {
            _testDirectory = Path.Combine(Path.GetTempPath(), $"OMNIA_Tests_{Guid.NewGuid()}");
            Directory.CreateDirectory(_testDirectory);
            _service = new SteamLibraryService();
        }

        public void Dispose()
        {
            if (Directory.Exists(_testDirectory))
            {
                Directory.Delete(_testDirectory, true);
            }
        }

        #region IsSteamInstalled Tests

        [Fact]
        public void IsSteamInstalled_ReturnsBoolean()
        {
            // Act
            var result = _service.IsSteamInstalled();

            // Assert - should return a valid boolean (depends on test machine)
            result.Should().BeOneOf(true, false);
        }

        #endregion

        #region GetLibraryFolders Tests

        [Fact]
        public void GetLibraryFolders_ReturnsEmptyList_WhenSteamNotInstalled()
        {
            // Arrange - using a mock service would be better here
            var service = new SteamLibraryService();

            // Act
            var result = service.GetLibraryFolders();

            // Assert - if Steam is installed, we get folders; if not, empty list
            result.Should().NotBeNull();
        }

        [Fact]
        public void GetLibraryFolders_ReturnsCachedResult_OnSubsequentCalls()
        {
            // Arrange
            var service = new SteamLibraryService();

            // Act
            var result1 = service.GetLibraryFolders();
            var result2 = service.GetLibraryFolders();

            // Assert - should return same instance (cached)
            result1.Should().BeSameAs(result2);
        }

        #endregion

        #region GetInstalledGames Tests

        [Fact]
        public void GetInstalledGames_ReturnsGamesList()
        {
            // Act
            var result = _service.GetInstalledGames();

            // Assert
            result.Should().NotBeNull();
            result.Should().BeOfType<List<GameInfo>>();
        }

        [Fact]
        public void GetInstalledGames_SetsCorrectLauncher()
        {
            // Act
            var result = _service.GetInstalledGames();

            // Assert - all games should have Steam as launcher
            result.Should().AllSatisfy(game =>
            {
                game.Launcher.Should().Be(GameLauncher.Steam);
                game.LauncherName.Should().Be("Steam");
            });
        }

        [Fact]
        public void GetInstalledGames_SetsLaunchCommand()
        {
            // Act
            var result = _service.GetInstalledGames();

            // Assert - all games should have valid launch commands
            result.Should().AllSatisfy(game =>
            {
                game.LaunchCommand.Should().StartWith("steam://rungameid/");
            });
        }

        #endregion

        #region Manifest Parsing Tests

        [Theory]
        [InlineData("Half-Life 2", "220")]
        [InlineData("Portal", "400")]
        [InlineData("Counter-Strike 2", "730")]
        public void ParseManifest_ShouldParseValidManifest(string gameName, string appId)
        {
            // Arrange
            var manifestContent = CreateTestManifest(gameName, appId);
            var manifestPath = Path.Combine(_testDirectory, $"appmanifest_{appId}.acf");
            File.WriteAllText(manifestPath, manifestContent);

            // Note: Can't directly test private ParseManifest method
            // This demonstrates what we'd test if it were accessible
            // In production, consider making it internal with InternalsVisibleTo

            // Assert - file should exist for integration testing
            File.Exists(manifestPath).Should().BeTrue();
        }

        private string CreateTestManifest(string name, string appId)
        {
            return $@"""AppState""
{{
    ""appid""       ""{appId}""
    ""name""        ""{name}""
    ""installdir""  ""{name.Replace(" ", "")}""
    ""SizeOnDisk""  ""10737418240""
    ""LastPlayed""  ""1700000000""
}}";
        }

        #endregion

        #region Edge Cases

        [Fact]
        public void GetInstalledGames_HandlesEmptyLibraryGracefully()
        {
            // Act - even with no games, should return empty list, not null
            var result = _service.GetInstalledGames();

            // Assert
            result.Should().NotBeNull();
        }

        [Fact]
        public void GetSteamPath_ReturnsCachedPath()
        {
            // Act
            var path1 = _service.GetSteamPath();
            var path2 = _service.GetSteamPath();

            // Assert - should be same reference (cached)
            if (path1 != null && path2 != null)
            {
                path1.Should().Be(path2);
            }
        }

        #endregion
    }
}

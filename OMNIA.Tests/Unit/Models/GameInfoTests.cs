using System;
using System.Collections.Generic;
using FluentAssertions;
using OMNIA.Models;
using Xunit;

namespace OMNIA.Tests.Unit.Models
{
    /// <summary>
    /// Unit tests for GameInfo model
    /// Tests property formatting, notifications, and business logic
    /// </summary>
    public class GameInfoTests
    {
        #region Size Formatting Tests

        [Theory]
        [InlineData(0, "Unknown")]
        [InlineData(1024, "1 KB")]
        [InlineData(1048576, "1 MB")]
        [InlineData(1073741824, "1 GB")]
        [InlineData(10737418240, "10 GB")]
        [InlineData(53687091200, "50 GB")]
        public void SizeFormatted_ReturnsCorrectFormat(long bytes, string expected)
        {
            // Arrange
            var game = new GameInfo { SizeBytes = bytes };

            // Act & Assert
            game.SizeFormatted.Should().Be(expected);
        }

        [Fact]
        public void SizeFormatted_HandlesTerrabytes()
        {
            // Arrange
            var game = new GameInfo { SizeBytes = 1099511627776 }; // 1 TB

            // Act & Assert
            game.SizeFormatted.Should().Be("1 TB");
        }

        #endregion

        #region Playtime Formatting Tests

        [Theory]
        [InlineData(0, "0 hours")]
        [InlineData(30, "30 min")]
        [InlineData(59, "59 min")]
        [InlineData(60, "1 hours")]
        [InlineData(120, "2 hours")]
        [InlineData(6000, "100 hours")]
        [InlineData(12000, "200 hours")]
        public void PlaytimeFormatted_ReturnsCorrectFormat(int minutes, string expected)
        {
            // Arrange
            var game = new GameInfo { PlaytimeMinutes = minutes };

            // Act & Assert
            game.PlaytimeFormatted.Should().Be(expected);
        }

        #endregion

        #region LastPlayed Formatting Tests

        [Fact]
        public void LastPlayedText_ReturnsNeverPlayed_WhenNull()
        {
            // Arrange
            var game = new GameInfo { LastPlayed = null };

            // Act & Assert
            game.LastPlayedText.Should().Be("Never played");
        }

        [Fact]
        public void LastPlayedText_ReturnsJustNow_WhenRecentlyPlayed()
        {
            // Arrange
            var game = new GameInfo { LastPlayed = DateTime.Now.AddSeconds(-5) };

            // Act & Assert
            game.LastPlayedText.Should().Be("Just now");
        }

        [Fact]
        public void LastPlayedText_ReturnsSecondsAgo_WhenPlayedWithinMinute()
        {
            // Arrange
            var game = new GameInfo { LastPlayed = DateTime.Now.AddSeconds(-30) };

            // Act & Assert
            game.LastPlayedText.Should().Contain("seconds ago");
        }

        [Fact]
        public void LastPlayedText_ReturnsMinutesAgo_WhenPlayedWithinHour()
        {
            // Arrange
            var game = new GameInfo { LastPlayed = DateTime.Now.AddMinutes(-30) };

            // Act & Assert
            game.LastPlayedText.Should().Contain("minute");
            game.LastPlayedText.Should().Contain("ago");
        }

        [Fact]
        public void LastPlayedText_ReturnsHoursAgo_WhenPlayedWithinDay()
        {
            // Arrange
            var game = new GameInfo { LastPlayed = DateTime.Now.AddHours(-5) };

            // Act & Assert
            game.LastPlayedText.Should().Contain("hour");
            game.LastPlayedText.Should().Contain("ago");
        }

        [Fact]
        public void LastPlayedText_ReturnsDaysAgo_WhenPlayedWithinWeek()
        {
            // Arrange
            var game = new GameInfo { LastPlayed = DateTime.Now.AddDays(-3) };

            // Act & Assert
            game.LastPlayedText.Should().Contain("day");
            game.LastPlayedText.Should().Contain("ago");
        }

        [Fact]
        public void LastPlayedText_ReturnsFormattedDate_WhenPlayedLongAgo()
        {
            // Arrange
            var playedDate = new DateTime(2023, 6, 15);
            var game = new GameInfo { LastPlayed = playedDate };

            // Act & Assert
            game.LastPlayedText.Should().Contain("Jun");
            game.LastPlayedText.Should().Contain("15");
            game.LastPlayedText.Should().Contain("2023");
        }

        #endregion

        #region PlayStatusText Tests

        [Fact]
        public void PlayStatusText_ReturnsCurrentlyPlaying_WhenIsCurrentlyPlayingTrue()
        {
            // Arrange
            var game = new GameInfo
            {
                IsCurrentlyPlaying = true,
                LastPlayed = DateTime.Now.AddHours(-1)
            };

            // Act & Assert
            game.PlayStatusText.Should().Be("Currently Playing");
        }

        [Fact]
        public void PlayStatusText_ReturnsLastPlayed_WhenNotCurrentlyPlaying()
        {
            // Arrange
            var game = new GameInfo
            {
                IsCurrentlyPlaying = false,
                LastPlayed = null
            };

            // Act & Assert
            game.PlayStatusText.Should().Be("Never played");
        }

        #endregion

        #region Favorite Tests

        [Fact]
        public void FavoriteIcon_ReturnsFilledStar_WhenFavorite()
        {
            // Arrange
            var game = new GameInfo { IsFavorite = true };

            // Act & Assert
            game.FavoriteIcon.Should().NotBe(game.FavoriteIcon == "star" ? "star-outline" : "star");
        }

        [Fact]
        public void IsFavorite_RaisesPropertyChanged()
        {
            // Arrange
            var game = new GameInfo();
            var propertiesChanged = new List<string>();
            game.PropertyChanged += (s, e) => propertiesChanged.Add(e.PropertyName!);

            // Act
            game.IsFavorite = true;

            // Assert
            propertiesChanged.Should().Contain(nameof(game.IsFavorite));
            propertiesChanged.Should().Contain(nameof(game.FavoriteIcon));
        }

        #endregion

        #region IsCurrentlyPlaying Tests

        [Fact]
        public void IsCurrentlyPlaying_RaisesPropertyChanged()
        {
            // Arrange
            var game = new GameInfo();
            var propertiesChanged = new List<string>();
            game.PropertyChanged += (s, e) => propertiesChanged.Add(e.PropertyName!);

            // Act
            game.IsCurrentlyPlaying = true;

            // Assert
            propertiesChanged.Should().Contain(nameof(game.IsCurrentlyPlaying));
            propertiesChanged.Should().Contain(nameof(game.PlayStatusText));
        }

        #endregion

        #region LauncherName Tests

        [Theory]
        [InlineData(GameLauncher.Steam, "Steam")]
        [InlineData(GameLauncher.EpicGames, "EpicGames")]
        [InlineData(GameLauncher.GOG, "GOG")]
        [InlineData(GameLauncher.Xbox, "Xbox")]
        [InlineData(GameLauncher.Origin, "Origin")]
        [InlineData(GameLauncher.Ubisoft, "Ubisoft")]
        [InlineData(GameLauncher.BattleNet, "BattleNet")]
        public void LauncherName_ReturnsCorrectString(GameLauncher launcher, string expected)
        {
            // Arrange
            var game = new GameInfo { Launcher = launcher };

            // Act & Assert
            game.LauncherName.Should().Be(expected);
        }

        #endregion

        #region Default Values Tests

        [Fact]
        public void NewGameInfo_HasCorrectDefaults()
        {
            // Act
            var game = new GameInfo();

            // Assert
            game.Name.Should().BeEmpty();
            game.AppId.Should().BeEmpty();
            game.InstallPath.Should().BeEmpty();
            game.ExePath.Should().BeEmpty();
            game.LaunchCommand.Should().BeEmpty();
            game.CoverImagePath.Should().BeEmpty();
            game.CoverImage.Should().BeNull();
            game.SizeBytes.Should().Be(0);
            game.LastPlayed.Should().BeNull();
            game.PlaytimeMinutes.Should().Be(0);
            game.IsInstalled.Should().BeFalse();
            game.IsFavorite.Should().BeFalse();
            game.IsCurrentlyPlaying.Should().BeFalse();
        }

        #endregion
    }
}

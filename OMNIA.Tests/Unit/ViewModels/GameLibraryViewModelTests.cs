using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using OMNIA.Models;
using OMNIA.ViewModels;
using Xunit;

namespace OMNIA.Tests.Unit.ViewModels
{
    /// <summary>
    /// Unit tests for GameLibraryViewModel
    /// Tests filtering, grouping, favorites, and view mode switching
    /// </summary>
    public class GameLibraryViewModelTests
    {
        #region Initial State Tests

        [Fact]
        public void Constructor_SetsDefaultValues()
        {
            // Act
            var viewModel = new GameLibraryViewModel();

            // Assert
            viewModel.IsLoading.Should().BeTrue();
            viewModel.StatusText.Should().Be("Loading games...");
            viewModel.TotalGames.Should().Be(0);
            viewModel.SelectedLauncher.Should().BeNull();
            viewModel.ShowFavoritesOnly.Should().BeFalse();
            viewModel.CurrentViewMode.Should().Be(GameLibraryViewModel.ViewMode.Grid);
        }

        [Fact]
        public void Constructor_InitializesCommands()
        {
            // Act
            var viewModel = new GameLibraryViewModel();

            // Assert
            viewModel.LaunchGameCommand.Should().NotBeNull();
            viewModel.FilterCommand.Should().NotBeNull();
            viewModel.ToggleViewCommand.Should().NotBeNull();
            viewModel.ToggleFavoriteCommand.Should().NotBeNull();
            viewModel.ToggleGameFilterCommand.Should().NotBeNull();
        }

        [Fact]
        public void Constructor_InitializesCollections()
        {
            // Act
            var viewModel = new GameLibraryViewModel();

            // Assert
            viewModel.Games.Should().NotBeNull();
            viewModel.GroupedGames.Should().NotBeNull();
            viewModel.InstalledLaunchers.Should().NotBeNull();
        }

        #endregion

        #region View Mode Tests

        [Theory]
        [InlineData("Grouped", GameLibraryViewModel.ViewMode.Grouped)]
        [InlineData("Grid", GameLibraryViewModel.ViewMode.Grid)]
        [InlineData("List", GameLibraryViewModel.ViewMode.List)]
        public void ToggleViewCommand_SetsCorrectViewMode(string viewType, GameLibraryViewModel.ViewMode expectedMode)
        {
            // Arrange
            var viewModel = new GameLibraryViewModel();

            // Act
            viewModel.ToggleViewCommand.Execute(viewType);

            // Assert
            viewModel.CurrentViewMode.Should().Be(expectedMode);
        }

        [Fact]
        public void ViewMode_UpdatesViewModeProperties()
        {
            // Arrange
            var viewModel = new GameLibraryViewModel();

            // Act & Assert - Grouped
            viewModel.CurrentViewMode = GameLibraryViewModel.ViewMode.Grouped;
            viewModel.IsGroupedView.Should().BeTrue();
            viewModel.IsGridView.Should().BeFalse();
            viewModel.IsListView.Should().BeFalse();

            // Act & Assert - Grid
            viewModel.CurrentViewMode = GameLibraryViewModel.ViewMode.Grid;
            viewModel.IsGroupedView.Should().BeFalse();
            viewModel.IsGridView.Should().BeTrue();
            viewModel.IsListView.Should().BeFalse();

            // Act & Assert - List
            viewModel.CurrentViewMode = GameLibraryViewModel.ViewMode.List;
            viewModel.IsGroupedView.Should().BeFalse();
            viewModel.IsGridView.Should().BeFalse();
            viewModel.IsListView.Should().BeTrue();
        }

        #endregion

        #region Filter Tests

        [Fact]
        public void FilterCommand_WithAll_ClearsFilters()
        {
            // Arrange
            var viewModel = new GameLibraryViewModel();
            viewModel.SelectedLauncher = GameLauncher.Steam;
            viewModel.ShowFavoritesOnly = true;

            // Act
            viewModel.FilterCommand.Execute("All");

            // Assert
            viewModel.SelectedLauncher.Should().BeNull();
            viewModel.ShowFavoritesOnly.Should().BeFalse();
        }

        [Fact]
        public void FilterCommand_WithFavorites_SetsShowFavoritesOnly()
        {
            // Arrange
            var viewModel = new GameLibraryViewModel();

            // Act
            viewModel.FilterCommand.Execute("Favorites");

            // Assert
            viewModel.SelectedLauncher.Should().BeNull();
            viewModel.ShowFavoritesOnly.Should().BeTrue();
        }

        [Theory]
        [InlineData("Steam", GameLauncher.Steam)]
        [InlineData("EpicGames", GameLauncher.EpicGames)]
        [InlineData("GOG", GameLauncher.GOG)]
        [InlineData("Xbox", GameLauncher.Xbox)]
        public void FilterCommand_WithLauncher_SetsSelectedLauncher(string launcherName, GameLauncher expectedLauncher)
        {
            // Arrange
            var viewModel = new GameLibraryViewModel();

            // Act
            viewModel.FilterCommand.Execute(launcherName);

            // Assert
            viewModel.SelectedLauncher.Should().Be(expectedLauncher);
            viewModel.ShowFavoritesOnly.Should().BeFalse();
        }

        #endregion

        #region Active Filter Button State Tests

        [Fact]
        public void IsAllActive_ReturnsTrueWhenNoFilters()
        {
            // Arrange
            var viewModel = new GameLibraryViewModel();

            // Assert - default state
            viewModel.IsAllActive.Should().BeTrue();
        }

        [Fact]
        public void IsAllActive_ReturnsFalseWhenLauncherSelected()
        {
            // Arrange
            var viewModel = new GameLibraryViewModel();

            // Act
            viewModel.SelectedLauncher = GameLauncher.Steam;

            // Assert
            viewModel.IsAllActive.Should().BeFalse();
            viewModel.IsSteamActive.Should().BeTrue();
        }

        [Fact]
        public void IsFavoritesActive_ReturnsTrueWhenShowFavoritesOnly()
        {
            // Arrange
            var viewModel = new GameLibraryViewModel();

            // Act
            viewModel.ShowFavoritesOnly = true;

            // Assert
            viewModel.IsFavoritesActive.Should().BeTrue();
            viewModel.IsAllActive.Should().BeFalse();
        }

        #endregion

        #region Property Change Notification Tests

        [Fact]
        public void IsLoading_RaisesPropertyChanged()
        {
            // Arrange
            var viewModel = new GameLibraryViewModel();
            var propertyChangedRaised = false;
            viewModel.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(viewModel.IsLoading))
                    propertyChangedRaised = true;
            };

            // Act
            viewModel.IsLoading = false;

            // Assert
            propertyChangedRaised.Should().BeTrue();
        }

        [Fact]
        public void StatusText_RaisesPropertyChanged()
        {
            // Arrange
            var viewModel = new GameLibraryViewModel();
            var propertyChangedRaised = false;
            viewModel.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(viewModel.StatusText))
                    propertyChangedRaised = true;
            };

            // Act
            viewModel.StatusText = "New status";

            // Assert
            propertyChangedRaised.Should().BeTrue();
        }

        [Fact]
        public void CurrentViewMode_RaisesMultiplePropertyChangedEvents()
        {
            // Arrange
            var viewModel = new GameLibraryViewModel();
            var changedProperties = new List<string>();
            viewModel.PropertyChanged += (s, e) => changedProperties.Add(e.PropertyName!);

            // Act
            viewModel.CurrentViewMode = GameLibraryViewModel.ViewMode.List;

            // Assert - should notify multiple view mode properties
            changedProperties.Should().Contain(nameof(viewModel.IsGroupedView));
            changedProperties.Should().Contain(nameof(viewModel.IsGridView));
            changedProperties.Should().Contain(nameof(viewModel.IsListView));
        }

        #endregion

        #region ToggleGameFilterCommand Tests

        [Fact]
        public void ToggleGameFilterCommand_TogglesShowAllGames()
        {
            // Arrange
            var viewModel = new GameLibraryViewModel();
            var initialValue = viewModel.ShowAllGames;

            // Act
            viewModel.ToggleGameFilterCommand.Execute(null);

            // Assert
            viewModel.ShowAllGames.Should().Be(!initialValue);
        }

        #endregion
    }
}

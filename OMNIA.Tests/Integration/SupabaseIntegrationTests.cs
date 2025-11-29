using System;
using System.Threading.Tasks;
using FluentAssertions;
using OMNIA.Services;
using Xunit;

namespace OMNIA.Tests.Integration
{
    /// <summary>
    /// Integration tests for Supabase connectivity
    /// These tests require network access and valid Supabase configuration
    /// Mark with [Trait("Category", "Integration")] to run separately from unit tests
    /// </summary>
    [Trait("Category", "Integration")]
    public class SupabaseIntegrationTests : IDisposable
    {
        private readonly SupabaseService _service;

        public SupabaseIntegrationTests()
        {
            _service = new SupabaseService();
        }

        public void Dispose()
        {
            _service.Dispose();
        }

        #region Connectivity Tests

        [Fact(Skip = "Requires valid Supabase configuration")]
        public async Task GetLatestVersion_ReturnsVersion_WhenConnected()
        {
            // Act
            var version = await _service.GetLatestVersionAsync();

            // Assert - may be null if no versions exist
            // but should not throw
        }

        [Fact(Skip = "Requires valid Supabase configuration")]
        public async Task GetProducts_ReturnsProducts_WhenConnected()
        {
            // Act
            var products = await _service.GetProductsAsync();

            // Assert
            products.Should().NotBeNull();
        }

        #endregion

        #region Authentication Flow Tests

        [Fact(Skip = "Requires test credentials")]
        public async Task SignIn_WithInvalidCredentials_ReturnsError()
        {
            // Arrange
            var invalidEmail = "nonexistent@test.com";
            var invalidPassword = "wrongpassword";

            // Act
            var result = await _service.SignInAsync(invalidEmail, invalidPassword);

            // Assert
            result.Success.Should().BeFalse();
            result.ErrorMessage.Should().NotBeNullOrEmpty();
        }

        [Fact(Skip = "Requires test credentials")]
        public async Task SignUp_WithExistingEmail_ReturnsError()
        {
            // Arrange - use an email that already exists
            var existingEmail = "test@example.com";
            var password = "TestPassword123!";

            // Act
            var result = await _service.SignUpAsync(existingEmail, password);

            // Assert
            result.Success.Should().BeFalse();
        }

        [Fact(Skip = "Requires test credentials")]
        public async Task RefreshSession_WithExpiredToken_ReturnsFalse()
        {
            // Arrange - no valid session

            // Act
            var result = await _service.RefreshSessionAsync();

            // Assert
            result.Should().BeFalse();
        }

        #endregion

        #region Session State Tests

        [Fact]
        public void IsAuthenticated_ReturnsFalse_WhenNoSession()
        {
            // Arrange - fresh service with no session

            // Act & Assert
            _service.IsAuthenticated.Should().BeFalse();
            _service.CurrentSession.Should().BeNull();
            _service.CurrentUser.Should().BeNull();
        }

        [Fact]
        public void CurrentProfile_IsNull_WhenNotAuthenticated()
        {
            // Act & Assert
            _service.CurrentProfile.Should().BeNull();
        }

        #endregion

        #region Event Tests

        [Fact]
        public void SessionChanged_EventCanBeSubscribed()
        {
            // Arrange
            var eventRaised = false;
            _service.SessionChanged += (s, e) => eventRaised = true;

            // Assert - event handler should be added without throwing
            _service.SessionChanged.Should().NotBeNull();
        }

        [Fact]
        public void ProfileChanged_EventCanBeSubscribed()
        {
            // Arrange
            var eventRaised = false;
            _service.ProfileChanged += (s, e) => eventRaised = true;

            // Assert - event handler should be added without throwing
            _service.ProfileChanged.Should().NotBeNull();
        }

        #endregion
    }
}

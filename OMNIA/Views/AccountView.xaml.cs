using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using OMNIA.Models;
using OMNIA.Services;

namespace OMNIA.Views
{
    public partial class AccountView : Page
    {
        private readonly SupabaseService _supabase;
        private bool _isSignUpMode = false;
        private bool _isLoading = false;

        public AccountView()
        {
            InitializeComponent();
            _supabase = App.SupabaseService;

            // Subscribe to auth changes
            _supabase.SessionChanged += OnSessionChanged;
            _supabase.ProfileChanged += OnProfileChanged;

            // Check initial auth state
            UpdateUIForAuthState();
        }

        private void OnSessionChanged(object? sender, AuthSession? session)
        {
            Dispatcher.Invoke(() => UpdateUIForAuthState());
        }

        private void OnProfileChanged(object? sender, UserProfile? profile)
        {
            Dispatcher.Invoke(() => UpdateProfileUI(profile));
        }

        private void UpdateUIForAuthState()
        {
            if (_supabase.IsAuthenticated)
            {
                LoginPanel.Visibility = Visibility.Collapsed;
                ProfilePanel.Visibility = Visibility.Visible;
                UpdateProfileUI(_supabase.CurrentProfile);
            }
            else
            {
                LoginPanel.Visibility = Visibility.Visible;
                ProfilePanel.Visibility = Visibility.Collapsed;
            }
        }

        private void UpdateProfileUI(UserProfile? profile)
        {
            var user = _supabase.CurrentUser;
            var email = user?.Email ?? "Unknown";

            ProfileEmailText.Text = email;

            if (profile != null)
            {
                ProfileNameText.Text = profile.DisplayNameOrUsername;
                DisplayNameBox.Text = profile.DisplayName ?? "";
                UsernameBox.Text = profile.Username ?? "";
                WelcomeText.Text = $"Welcome back, {profile.DisplayNameOrUsername}!";

                // Avatar initial
                var initial = !string.IsNullOrEmpty(profile.DisplayName) ? profile.DisplayName[0].ToString().ToUpper() :
                              !string.IsNullOrEmpty(profile.Username) ? profile.Username[0].ToString().ToUpper() :
                              email[0].ToString().ToUpper();
                AvatarInitial.Text = initial;

                // Subscription
                if (profile.IsSubscriptionActive)
                {
                    SubscriptionText.Text = profile.SubscriptionTier.ToUpper();
                    SubscriptionBadge.Background = (System.Windows.Media.Brush)FindResource("AccentBrush");
                    FreeUserPanel.Visibility = Visibility.Collapsed;
                    ProUserPanel.Visibility = Visibility.Visible;
                    PlanNameText.Text = profile.SubscriptionTier == "premium" ? "Premium" : "Pro";
                    ExpiresText.Text = profile.SubscriptionExpiresAt.HasValue
                        ? $"Expires: {profile.SubscriptionExpiresAt.Value:MMMM d, yyyy}"
                        : "Expires: Never";
                }
                else
                {
                    SubscriptionText.Text = "FREE";
                    SubscriptionBadge.Background = (System.Windows.Media.Brush)FindResource("TertiaryBrush");
                    FreeUserPanel.Visibility = Visibility.Visible;
                    ProUserPanel.Visibility = Visibility.Collapsed;
                }
            }
            else
            {
                ProfileNameText.Text = email.Split('@')[0];
                AvatarInitial.Text = email[0].ToString().ToUpper();
                WelcomeText.Text = "Welcome!";
                SubscriptionText.Text = "FREE";
            }
        }

        #region Authentication

        private async void PrimaryButton_Click(object sender, RoutedEventArgs e)
        {
            if (_isLoading) return;

            var email = EmailBox.Text.Trim();
            var password = PasswordBox.Password;

            // Validation
            if (string.IsNullOrEmpty(email) || !email.Contains("@"))
            {
                ShowError("Please enter a valid email address.");
                return;
            }

            // Strong password validation
            if (string.IsNullOrEmpty(password) || password.Length < 12)
            {
                ShowError("Password must be at least 12 characters.");
                return;
            }

            if (_isSignUpMode)
            {
                // Additional password strength checks for sign up
                bool hasUpper = false, hasLower = false, hasDigit = false, hasSpecial = false;
                foreach (char c in password)
                {
                    if (char.IsUpper(c)) hasUpper = true;
                    else if (char.IsLower(c)) hasLower = true;
                    else if (char.IsDigit(c)) hasDigit = true;
                    else if (!char.IsLetterOrDigit(c)) hasSpecial = true;
                }

                if (!hasUpper || !hasLower || !hasDigit || !hasSpecial)
                {
                    ShowError("Password must contain uppercase, lowercase, number, and special character.");
                    return;
                }
            }

            if (_isSignUpMode)
            {
                var confirmPassword = ConfirmPasswordBox.Password;
                if (password != confirmPassword)
                {
                    ShowError("Passwords do not match.");
                    return;
                }
            }

            SetLoading(true);
            HideMessages();

            try
            {
                AuthResponse result;

                if (_isSignUpMode)
                {
                    result = await _supabase.SignUpAsync(email, password);
                }
                else
                {
                    result = await _supabase.SignInAsync(email, password);
                }

                if (result.Success)
                {
                    if (result.Session != null)
                    {
                        // Successfully logged in
                        ClearForm();
                    }
                    else if (!string.IsNullOrEmpty(result.ErrorMessage))
                    {
                        // Email confirmation required
                        ShowSuccess(result.ErrorMessage);
                    }
                }
                else
                {
                    ShowError(result.ErrorMessage ?? "Authentication failed");
                }
            }
            catch (Exception ex)
            {
                ShowError($"An error occurred: {ex.Message}");
            }
            finally
            {
                SetLoading(false);
            }
        }

        private async void ForgotPassword_Click(object sender, MouseButtonEventArgs e)
        {
            var email = EmailBox.Text.Trim();

            if (string.IsNullOrEmpty(email) || !email.Contains("@"))
            {
                ShowError("Please enter your email address first.");
                return;
            }

            SetLoading(true);
            HideMessages();

            try
            {
                var result = await _supabase.ResetPasswordAsync(email);
                if (result.Success)
                {
                    ShowSuccess(result.ErrorMessage ?? "Password reset email sent!");
                }
                else
                {
                    ShowError(result.ErrorMessage ?? "Failed to send reset email");
                }
            }
            finally
            {
                SetLoading(false);
            }
        }

        private void ToggleAuthMode_Click(object sender, MouseButtonEventArgs e)
        {
            _isSignUpMode = !_isSignUpMode;
            HideMessages();

            if (_isSignUpMode)
            {
                AuthModeText.Text = "Create Account";
                PrimaryButton.Content = "Sign Up";
                ToggleText.Text = "Already have an account? ";
                ToggleLink.Text = "Sign In";
                ConfirmPasswordPanel.Visibility = Visibility.Visible;
                ForgotPasswordLink.Visibility = Visibility.Collapsed;
            }
            else
            {
                AuthModeText.Text = "Sign In";
                PrimaryButton.Content = "Sign In";
                ToggleText.Text = "Don't have an account? ";
                ToggleLink.Text = "Sign Up";
                ConfirmPasswordPanel.Visibility = Visibility.Collapsed;
                ForgotPasswordLink.Visibility = Visibility.Visible;
            }
        }

        private async void SignOut_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to sign out?",
                "Sign Out",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                await _supabase.SignOutAsync();
            }
        }

        private async void GoogleSignIn_Click(object sender, RoutedEventArgs e)
        {
            if (_isLoading) return;

            SetGoogleLoading(true);
            HideMessages();

            try
            {
                var result = await _supabase.SignInWithGoogleAsync();

                if (result.Success)
                {
                    ClearForm();
                }
                else
                {
                    ShowError(result.ErrorMessage ?? "Google sign-in failed");
                }
            }
            catch (Exception ex)
            {
                ShowError($"Google sign-in error: {ex.Message}");
            }
            finally
            {
                SetGoogleLoading(false);
            }
        }

        private void SetGoogleLoading(bool loading)
        {
            _isLoading = loading;
            GoogleButton.IsEnabled = !loading;
        }

        #endregion

        #region Profile

        private async void SaveProfile_Click(object sender, RoutedEventArgs e)
        {
            var displayName = DisplayNameBox.Text.Trim();
            if (string.IsNullOrEmpty(displayName)) return;

            var success = await _supabase.UpdateProfileAsync(displayName: displayName);
            if (success)
            {
                MessageBox.Show("Display name updated!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Failed to update display name.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private async void SaveUsername_Click(object sender, RoutedEventArgs e)
        {
            var username = UsernameBox.Text.Trim();
            if (string.IsNullOrEmpty(username)) return;

            // Comprehensive username validation
            if (username.Length < 3 || username.Length > 20)
            {
                MessageBox.Show("Username must be between 3 and 20 characters.", "Invalid Username", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Only allow alphanumeric and underscores
            if (!System.Text.RegularExpressions.Regex.IsMatch(username, @"^[a-zA-Z0-9_]+$"))
            {
                MessageBox.Show("Username can only contain letters, numbers, and underscores.", "Invalid Username", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Check for reserved usernames
            var reserved = new[] { "admin", "administrator", "root", "system", "omnia", "support", "help", "mod", "moderator" };
            if (Array.Exists(reserved, r => r.Equals(username, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("This username is reserved.", "Invalid Username", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var success = await _supabase.UpdateProfileAsync(username: username);
            if (success)
            {
                MessageBox.Show("Username updated!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Username may already be taken.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Upgrade_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Open store/upgrade page
            MessageBox.Show("Premium subscriptions coming soon!", "Coming Soon", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        #endregion

        #region Helpers

        private void ShowError(string message)
        {
            ErrorText.Text = message;
            ErrorBorder.Visibility = Visibility.Visible;
            SuccessBorder.Visibility = Visibility.Collapsed;
        }

        private void ShowSuccess(string message)
        {
            SuccessText.Text = message;
            SuccessBorder.Visibility = Visibility.Visible;
            ErrorBorder.Visibility = Visibility.Collapsed;
        }

        private void HideMessages()
        {
            ErrorBorder.Visibility = Visibility.Collapsed;
            SuccessBorder.Visibility = Visibility.Collapsed;
        }

        private void SetLoading(bool loading)
        {
            _isLoading = loading;
            PrimaryButton.IsEnabled = !loading;
            PrimaryButton.Content = loading
                ? (_isSignUpMode ? "Creating Account..." : "Signing In...")
                : (_isSignUpMode ? "Sign Up" : "Sign In");
        }

        private void ClearForm()
        {
            EmailBox.Text = "";
            PasswordBox.Password = "";
            ConfirmPasswordBox.Password = "";
            HideMessages();
        }

        #endregion
    }
}

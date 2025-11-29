using System.Windows;
using System.Windows.Input;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using OMNIA.Models;
using OMNIA.Services;

namespace OMNIA.Views
{
    public partial class MainWindow : Window
    {
        // Cache views to avoid recreating them on every navigation
        private readonly DashboardView _dashboardView;
        private readonly GameLibraryView _gameLibraryView;
        private readonly ModAssistantView _modAssistantView;
        private readonly PerformanceView _performanceView;
        private readonly HardwareView _hardwareView;
        private readonly AccessoriesView _accessoriesView;
        private readonly PCOrganizerView _pcOrganizerView;
        private readonly UpdatesView _updatesView;
        private readonly StoreView _storeView;
        private readonly SettingsView _settingsView;
        private readonly AccountView _accountView;

        // Window settings persistence
        private readonly WindowSettingsService _windowSettingsService;

        // Supabase service reference
        private readonly SupabaseService _supabase;

        // Sidebar collapse state
        private bool _isSidebarCollapsed = false;

        public MainWindow()
        {
            InitializeComponent();

            // Initialize window settings service and restore previous state
            _windowSettingsService = new WindowSettingsService();
            _windowSettingsService.ApplyToWindow(this);

            // Get Supabase service and subscribe to auth changes
            _supabase = App.SupabaseService;
            _supabase.SessionChanged += OnSessionChanged;
            _supabase.ProfileChanged += OnProfileChanged;

            // Save window state when closing
            this.Closing += MainWindow_Closing;

            // Create views once
            _dashboardView = new DashboardView();
            _gameLibraryView = new GameLibraryView();
            _modAssistantView = new ModAssistantView();
            _performanceView = new PerformanceView();
            _hardwareView = new HardwareView();
            _accessoriesView = new AccessoriesView();
            _pcOrganizerView = new PCOrganizerView();
            _updatesView = new UpdatesView();
            _storeView = new StoreView();
            _settingsView = new SettingsView();
            _accountView = new AccountView();

            // Navigate to Dashboard on startup
            MainFrame.Navigate(_dashboardView);

            // Update user profile UI based on current auth state
            UpdateUserProfileUI();
        }

        private void OnSessionChanged(object? sender, AuthSession? session)
        {
            Dispatcher.Invoke(UpdateUserProfileUI);
        }

        private void OnProfileChanged(object? sender, UserProfile? profile)
        {
            Dispatcher.Invoke(UpdateUserProfileUI);
        }

        private void UpdateUserProfileUI()
        {
            if (_supabase.IsAuthenticated)
            {
                var profile = _supabase.CurrentProfile;
                var user = _supabase.CurrentUser;

                // Set display name
                var displayName = profile?.DisplayNameOrUsername
                    ?? user?.Email?.Split('@')[0]
                    ?? "User";
                UserNameText.Text = displayName;

                // Set avatar initial
                var initial = displayName[0].ToString().ToUpper();
                UserAvatarText.Text = initial;

                // Set status based on subscription
                if (profile?.IsSubscriptionActive == true)
                {
                    UserStatusText.Text = profile.SubscriptionTier.ToUpper();
                    UserStatusText.Foreground = (System.Windows.Media.Brush)FindResource("AccentBrush");
                }
                else
                {
                    UserStatusText.Text = "Online";
                    UserStatusText.Foreground = (System.Windows.Media.Brush)FindResource("SuccessBrush");
                }
            }
            else
            {
                UserNameText.Text = "Sign In";
                UserAvatarText.Text = "👤";
                UserStatusText.Text = "Click to sign in";
                UserStatusText.Foreground = (System.Windows.Media.Brush)FindResource("TextSecondaryBrush");
            }
        }

        private void UserProfileSection_Click(object sender, MouseButtonEventArgs e)
        {
            // Navigate to Account page (clear active state from nav buttons)
            SetActiveButton(null);
            MainFrame.Navigate(_accountView);
        }

        private void MainWindow_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            // Save window position, size, and state before closing
            _windowSettingsService.SaveFromWindow(this);
        }

        // Window Control Methods
        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2)
            {
                MaximizeWindow(sender, e);
            }
            else
            {
                this.DragMove();
            }
        }

        private void MinimizeWindow(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void MaximizeWindow(object sender, RoutedEventArgs e)
        {
            this.WindowState = this.WindowState == WindowState.Maximized
                ? WindowState.Normal
                : WindowState.Maximized;
        }

        private void CloseWindow(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        // Sidebar Toggle Method
        private void ToggleSidebar(object sender, RoutedEventArgs e)
        {
            _isSidebarCollapsed = !_isSidebarCollapsed;

            // Get storyboards from resources
            var storyboard = _isSidebarCollapsed
                ? (Storyboard)FindResource("CollapseSidebar")
                : (Storyboard)FindResource("ExpandSidebar");

            storyboard.Begin(this);

            // Toggle visibility of text labels
            var visibility = _isSidebarCollapsed ? Visibility.Collapsed : Visibility.Visible;

            // Navigation button text
            TxtDashboard.Visibility = visibility;
            TxtLibrary.Visibility = visibility;
            TxtMods.Visibility = visibility;
            TxtPerformance.Visibility = visibility;
            TxtHardware.Visibility = visibility;
            TxtAccessories.Visibility = visibility;
            TxtPCOrganizer.Visibility = visibility;
            TxtUpdates.Visibility = visibility;
            TxtStore.Visibility = visibility;
            TxtSettings.Visibility = visibility;

            // User profile text and separator (logo stays visible)
            UserProfileText.Visibility = visibility;
            NavSeparator.Visibility = visibility;

            // Update toggle button tooltip and icon direction
            BtnToggleSidebar.ToolTip = _isSidebarCollapsed ? "Expand sidebar" : "Collapse sidebar";

            // Adjust user profile section margin when collapsed
            UserProfileSection.Margin = _isSidebarCollapsed
                ? new Thickness(8, 0, 8, 20)
                : new Thickness(16, 0, 16, 20);

            UserProfileSection.Padding = _isSidebarCollapsed
                ? new Thickness(8)
                : new Thickness(16);
        }

        // Navigation Methods - Use cached views for instant navigation
        private void NavigateToDashboard(object sender, RoutedEventArgs e)
        {
            SetActiveButton(BtnDashboard);
            MainFrame.Navigate(_dashboardView);
        }

        private void NavigateToLibrary(object sender, RoutedEventArgs e)
        {
            SetActiveButton(BtnLibrary);
            MainFrame.Navigate(_gameLibraryView);
        }

        private void NavigateToMods(object sender, RoutedEventArgs e)
        {
            SetActiveButton(BtnMods);
            MainFrame.Navigate(_modAssistantView);
        }

        private void NavigateToPerformance(object sender, RoutedEventArgs e)
        {
            SetActiveButton(BtnPerformance);
            MainFrame.Navigate(_performanceView);
        }

        private void NavigateToHardware(object sender, RoutedEventArgs e)
        {
            SetActiveButton(BtnHardware);
            MainFrame.Navigate(_hardwareView);
        }

        private void NavigateToAccessories(object sender, RoutedEventArgs e)
        {
            SetActiveButton(BtnAccessories);
            MainFrame.Navigate(_accessoriesView);
        }

        private void NavigateToPCOrganizer(object sender, RoutedEventArgs e)
        {
            SetActiveButton(BtnPCOrganizer);
            MainFrame.Navigate(_pcOrganizerView);
        }

        private void NavigateToUpdates(object sender, RoutedEventArgs e)
        {
            SetActiveButton(BtnUpdates);
            MainFrame.Navigate(_updatesView);
        }

        private void NavigateToStore(object sender, RoutedEventArgs e)
        {
            SetActiveButton(BtnStore);
            MainFrame.Navigate(_storeView);
        }

        private void NavigateToSettings(object sender, RoutedEventArgs e)
        {
            SetActiveButton(BtnSettings);
            MainFrame.Navigate(_settingsView);
        }

        // Helper method to set active button state
        private void SetActiveButton(Button? activeButton)
        {
            // Reset all buttons
            BtnDashboard.Tag = null;
            BtnLibrary.Tag = null;
            BtnMods.Tag = null;
            BtnPerformance.Tag = null;
            BtnHardware.Tag = null;
            BtnAccessories.Tag = null;
            BtnPCOrganizer.Tag = null;
            BtnUpdates.Tag = null;
            BtnStore.Tag = null;
            BtnSettings.Tag = null;

            // Set active button if provided
            if (activeButton != null)
                activeButton.Tag = "Active";
        }
    }
}

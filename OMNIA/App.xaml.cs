using System.Windows;
using OMNIA.Services;

namespace OMNIA
{
    public partial class App : Application
    {
        // Global services accessible throughout the app
        public static SupabaseService SupabaseService { get; private set; } = null!;
        public static UpdateService UpdateService { get; private set; } = null!;

        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Initialize Supabase service
            SupabaseService = new SupabaseService();

            // Initialize Update service
            UpdateService = new UpdateService(SupabaseService);

            // Check for updates on startup
            UpdateService.CheckForUpdateOnStartup();

            // Start session tracking if user is already authenticated (from stored session)
            if (SupabaseService.IsAuthenticated)
            {
                await SupabaseService.StartSessionAsync();
            }
        }

        protected override async void OnExit(ExitEventArgs e)
        {
            // End session tracking before cleanup
            if (SupabaseService?.IsAuthenticated == true)
            {
                await SupabaseService.EndSessionAsync();
            }

            // Cleanup services
            UpdateService?.Dispose();
            SupabaseService?.Dispose();

            base.OnExit(e);
        }
    }
}

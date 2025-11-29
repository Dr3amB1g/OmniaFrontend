using System.Windows.Controls;
using OMNIA.ViewModels;

namespace OMNIA.Views
{
    public partial class DashboardView : Page
    {
        private readonly DashboardViewModel _viewModel;

        public DashboardView()
        {
            InitializeComponent();
            _viewModel = new DashboardViewModel();
            DataContext = _viewModel;

            // Refresh recently played games whenever the page is loaded
            Loaded += (s, e) => _viewModel.LoadRecentlyPlayedGames();
        }
    }
}

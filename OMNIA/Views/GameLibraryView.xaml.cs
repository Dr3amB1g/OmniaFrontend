using System.Windows.Controls;
using OMNIA.ViewModels;

namespace OMNIA.Views
{
    public partial class GameLibraryView : Page
    {
        private readonly GameLibraryViewModel _viewModel;

        public GameLibraryView()
        {
            InitializeComponent();
            _viewModel = new GameLibraryViewModel();
            DataContext = _viewModel;
        }
    }
}

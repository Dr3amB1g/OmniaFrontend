using System.Windows.Controls;
using OMNIA.ViewModels;

namespace OMNIA.Views
{
    public partial class PCOrganizerView : Page
    {
        private readonly PCOrganizerViewModel _viewModel;

        public PCOrganizerView()
        {
            InitializeComponent();
            _viewModel = new PCOrganizerViewModel();
            DataContext = _viewModel;
        }
    }
}

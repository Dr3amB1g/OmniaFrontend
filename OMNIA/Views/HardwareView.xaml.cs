using System.Windows.Controls;
using OMNIA.ViewModels;

namespace OMNIA.Views
{
    public partial class HardwareView : Page
    {
        private readonly HardwareViewModel _viewModel;

        public HardwareView()
        {
            InitializeComponent();
            _viewModel = new HardwareViewModel();
            DataContext = _viewModel;
        }
    }
}

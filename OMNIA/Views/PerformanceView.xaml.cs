using System.Windows.Controls;
using OMNIA.ViewModels;

namespace OMNIA.Views
{
    public partial class PerformanceView : Page
    {
        private readonly PerformanceViewModel _viewModel;

        public PerformanceView()
        {
            InitializeComponent();
            _viewModel = new PerformanceViewModel();
            DataContext = _viewModel;
        }
    }
}

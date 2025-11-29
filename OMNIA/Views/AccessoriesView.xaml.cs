using System.Windows.Controls;
using OMNIA.ViewModels;

namespace OMNIA.Views
{
    public partial class AccessoriesView : Page
    {
        public AccessoriesView()
        {
            InitializeComponent();
            DataContext = new AccessoriesViewModel();
        }
    }
}

using System.Windows.Controls;
using OMNIA.ViewModels;

namespace OMNIA.Views
{
    public partial class ModAssistantView : Page
    {
        public ModAssistantView()
        {
            InitializeComponent();
            DataContext = new ModAssistantViewModel();
        }
    }
}

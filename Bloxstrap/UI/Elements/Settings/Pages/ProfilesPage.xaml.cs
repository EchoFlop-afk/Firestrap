using System.Windows.Controls;
using Bloxstrap.UI.ViewModels.Settings;

namespace Bloxstrap.UI.Elements.Settings.Pages
{
    public partial class ProfilesPage
    {
        public ProfilesPage()
        {
            DataContext = new ProfilesViewModel();
            InitializeComponent();
        }

        public void ProfileSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ProfilesViewModel viewModel = (ProfilesViewModel)DataContext;
            viewModel.SelectedProfile = (Models.Persistable.Profile?)ProfilesListBox.SelectedItem;
        }
    }
}

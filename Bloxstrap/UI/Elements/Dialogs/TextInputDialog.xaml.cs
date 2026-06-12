using System.Windows;
using Bloxstrap.UI.ViewModels.Dialogs;

namespace Bloxstrap.UI.Elements.Dialogs
{
    /// <summary>
    /// Interaction logic for TextInputDialog.xaml
    /// </summary>
    public partial class TextInputDialog
    {
        public TextInputViewModel ViewModel { get; }

        public MessageBoxResult Result = MessageBoxResult.Cancel;

        public TextInputDialog(string title, string prompt, string defaultValue = "")
        {
            ViewModel = new TextInputViewModel(title, prompt, defaultValue);
            DataContext = ViewModel;
            InitializeComponent();
        }

        private void OKButton_Click(object sender, RoutedEventArgs e)
        {
            Result = MessageBoxResult.OK;
            Close();
        }
    }
}
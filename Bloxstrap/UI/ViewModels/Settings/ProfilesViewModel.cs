using CommunityToolkit.Mvvm.Input;
using System.Windows;
using System.Windows.Input;
using System.Collections.ObjectModel;
using Bloxstrap.Models.Persistable;
using Bloxstrap.UI.Elements.Dialogs;

namespace Bloxstrap.UI.ViewModels.Settings
{
    public class ProfilesViewModel : NotifyPropertyChangedViewModel
    {
        public ObservableCollection<Profile> Profiles => App.Profiles.Prop;

        private Profile? _selectedProfile;

        public Profile? SelectedProfile
        {
            get => _selectedProfile;
            set
            {
                _selectedProfile = value;
                OnPropertyChanged(nameof(SelectedProfile));
                OnPropertyChanged(nameof(IsProfileSelected));
                if (_selectedProfile != null)
                {
                    SelectedProfileName = _selectedProfile.Name;
                }
            }
        }

        public bool IsProfileSelected => SelectedProfile != null;

        private string _selectedProfileName;

        public string SelectedProfileName
        {
            get => _selectedProfileName;
            set
            {
                _selectedProfileName = value;
                OnPropertyChanged(nameof(SelectedProfileName));
            }
        }

        public ICommand CreateProfileCommand => new RelayCommand(CreateProfile);
        public ICommand SaveCurrentProfileCommand => new RelayCommand(SaveCurrentProfile);
        public ICommand RenameProfileCommand => new RelayCommand(RenameProfile);
        public ICommand DeleteProfileCommand => new RelayCommand(DeleteProfile);
        public ICommand SwitchToProfileCommand => new RelayCommand(SwitchToProfile);

        public ProfilesViewModel()
        {
            _selectedProfileName = App.Settings.Prop.ActiveProfileName;

            // Make sure Default profile exists
            if (App.Profiles.GetProfile("Default") is null)
            {
                App.Profiles.CreateProfile("Default");
            }

            // Set SelectedProfile to active profile
            SelectedProfile = App.Profiles.GetProfile(_selectedProfileName);
        }

        private void CreateProfile()
        {
            // Ask for profile name
            var dialog = new TextInputDialog("Create New Profile", "Enter profile name:", "New Profile");
            dialog.ShowDialog();
            if (dialog.Result != MessageBoxResult.OK || string.IsNullOrWhiteSpace(dialog.ViewModel.InputText))
                return;

            string name = dialog.ViewModel.InputText;

            // Check if profile already exists
            if (App.Profiles.GetProfile(name) is not null)
            {
                Frontend.ShowMessageBox($"A profile named \"{name}\" already exists!", MessageBoxImage.Error);
                return;
            }

            App.Profiles.CreateProfile(name);
            SelectedProfile = App.Profiles.GetProfile(name);
            SelectedProfileName = name;
        }

        private void SaveCurrentProfile()
        {
            App.Profiles.SaveCurrentProfile();
            Frontend.ShowMessageBox("Profile saved successfully!", MessageBoxImage.Information);
        }

        private void RenameProfile()
        {
            if (SelectedProfile is null)
                return;

            // Ask for new name
            var dialog = new TextInputDialog("Rename Profile", "Enter new profile name:", SelectedProfile.Name);
            dialog.ShowDialog();
            if (dialog.Result != MessageBoxResult.OK)
                return;

            string newName = dialog.ViewModel.InputText;

            if (string.IsNullOrWhiteSpace(newName) || newName == SelectedProfile.Name)
                return;

            // Check if profile name already exists
            if (App.Profiles.GetProfile(newName) is not null)
            {
                Frontend.ShowMessageBox($"A profile named \"{newName}\" already exists!", MessageBoxImage.Error);
                return;
            }

            SelectedProfile.Name = newName;
            if (SelectedProfileName == App.Settings.Prop.ActiveProfileName)
            {
                App.Settings.Prop.ActiveProfileName = newName;
                App.Settings.Save();
            }

            App.Profiles.Save();
            OnPropertyChanged(nameof(Profiles));
        }

        private void DeleteProfile()
        {
            if (SelectedProfile is null || SelectedProfile.Name == "Default")
            {
                if (SelectedProfile?.Name == "Default")
                {
                    Frontend.ShowMessageBox("You cannot delete the Default profile!", MessageBoxImage.Error);
                }
                return;
            }

            var result = Frontend.ShowMessageBox($"Are you sure you want to delete the profile \"{SelectedProfile.Name}\"?", MessageBoxImage.Warning, MessageBoxButton.YesNo);
            if (result != MessageBoxResult.Yes)
                return;

            App.Profiles.DeleteProfile(SelectedProfile.Name);

            if (SelectedProfileName == App.Settings.Prop.ActiveProfileName)
            {
                App.Settings.Prop.ActiveProfileName = "Default";
                App.Settings.Save();
            }

            SelectedProfileName = "Default";
            SelectedProfile = App.Profiles.GetProfile("Default");
            OnPropertyChanged(nameof(Profiles));
        }

        private void SwitchToProfile()
        {
            if (SelectedProfile is null)
                return;

            var result = Frontend.ShowMessageBox($"Are you sure you want to switch to the profile \"{SelectedProfile.Name}\"?\nThis will overwrite your current settings.", MessageBoxImage.Warning, MessageBoxButton.YesNo);
            if (result != MessageBoxResult.Yes)
                return;

            App.Profiles.SwitchToProfile(SelectedProfile.Name);
            Frontend.ShowMessageBox("Profile switched successfully!", MessageBoxImage.Information);
        }
    }
}

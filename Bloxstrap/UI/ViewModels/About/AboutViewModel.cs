using System.Diagnostics;
using System.IO;
using System.Windows;
using CommunityToolkit.Mvvm.Input;

namespace Bloxstrap.UI.ViewModels.About
{
    public class AboutViewModel : NotifyPropertyChangedViewModel
    {
        public string Version => string.Format(Strings.Menu_About_Version, App.Version);

        public BuildMetadataAttribute BuildMetadata => App.BuildMetadata;
            
        public string BuildTimestamp => BuildMetadata.Timestamp.ToFriendlyString();
        public string BuildCommitHashUrl => $"https://github.com/{App.ProjectRepository}/commit/{BuildMetadata.CommitHash}";

        public Visibility BuildInformationVisibility => App.IsProductionBuild ? Visibility.Collapsed : Visibility.Visible;
        public Visibility BuildCommitVisibility => App.IsActionBuild ? Visibility.Visible : Visibility.Collapsed;

        public IRelayCommand UpdateFromBuildCommand { get; }

        public AboutViewModel()
        {
            UpdateFromBuildCommand = new RelayCommand(DoUpdateFromBuild);
        }

        private void DoUpdateFromBuild()
        {
            try
            {
                // Get project directory
                string exePath = Process.GetCurrentProcess().MainModule?.FileName ?? "";
                string? projectDir = null;
                DirectoryInfo? dirInfo = Directory.GetParent(exePath);

                while (dirInfo != null)
                {
                    string slnPath = Path.Combine(dirInfo.FullName, "Fishstrap.sln");
                    if (File.Exists(slnPath))
                    {
                        projectDir = dirInfo.FullName;
                        break;
                    }
                    dirInfo = dirInfo.Parent;
                }

                if (string.IsNullOrEmpty(projectDir))
                {
                    Frontend.ShowMessageBox("Could not find Fishstrap project directory!", MessageBoxImage.Error);
                    return;
                }

                string buildOutputDir = Path.Combine(projectDir, "BuildOutput");
                string installDir = Paths.Base;

                if (!Directory.Exists(buildOutputDir))
                {
                    Frontend.ShowMessageBox("BuildOutput directory not found! Please build Fishstrap first!", MessageBoxImage.Error);
                    return;
                }

                // Copy files!
                CopyDirectory(buildOutputDir, installDir, true);
                Frontend.ShowMessageBox("Fishstrap has been updated successfully! Please restart Fishstrap for changes to take effect!", MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                Frontend.ShowMessageBox($"Failed to update Fishstrap: {ex.Message}", MessageBoxImage.Error);
            }
        }

        private void CopyDirectory(string sourceDir, string destinationDir, bool recursive)
        {
            var dir = new DirectoryInfo(sourceDir);
            if (!dir.Exists)
                throw new DirectoryNotFoundException($"Source directory not found: {dir.FullName}");

            DirectoryInfo[] dirs = dir.GetDirectories();
            Directory.CreateDirectory(destinationDir);

            foreach (FileInfo file in dir.GetFiles())
            {
                string targetFilePath = Path.Combine(destinationDir, file.Name);
                file.CopyTo(targetFilePath, true);
            }

            if (recursive)
            {
                foreach (DirectoryInfo subDir in dirs)
                {
                    string newDestinationDir = Path.Combine(destinationDir, subDir.Name);
                    CopyDirectory(subDir.FullName, newDestinationDir, true);
                }
            }
        }
    }
}

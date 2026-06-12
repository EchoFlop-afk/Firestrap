using System.Windows;
using System.Windows.Input;

using Microsoft.Win32;

using Windows.Win32;
using Windows.Win32.UI.Shell;
using Windows.Win32.Foundation;

using CommunityToolkit.Mvvm.Input;

using Bloxstrap.Models.SettingTasks;
using Bloxstrap.AppData;

namespace Bloxstrap.UI.ViewModels.Settings
{
    public class ModsViewModel : NotifyPropertyChangedViewModel
    {
        private void OpenModsFolder() => Process.Start("explorer.exe", Paths.Modifications);

        private readonly Dictionary<string, byte[]> FontHeaders = new()
        {
            { "ttf", new byte[4] { 0x00, 0x01, 0x00, 0x00 } },
            { "otf", new byte[4] { 0x4F, 0x54, 0x54, 0x4F } },
            { "ttc", new byte[4] { 0x74, 0x74, 0x63, 0x66 } } 
        };

        private void ManageCustomFont()
        {
            if (!String.IsNullOrEmpty(TextFontTask.NewState))
            {
                TextFontTask.NewState = "";
            }
            else
            {
                var dialog = new OpenFileDialog
                {
                    Filter = $"{Strings.Menu_FontFiles}|*.ttf;*.otf;*.ttc"
                };

                if (dialog.ShowDialog() != true)
                    return;

                string type = dialog.FileName.Substring(dialog.FileName.Length-3, 3).ToLowerInvariant();

                if (!FontHeaders.ContainsKey(type) 
                    || !FontHeaders.Any(x => File.ReadAllBytes(dialog.FileName).Take(4).SequenceEqual(x.Value)))
                {
                    Frontend.ShowMessageBox(Strings.Menu_Mods_Misc_CustomFont_Invalid, MessageBoxImage.Error);
                    return;
                }

                TextFontTask.NewState = dialog.FileName;
            }

            OnPropertyChanged(nameof(ChooseCustomFontVisibility));
            OnPropertyChanged(nameof(DeleteCustomFontVisibility));
        }

        public ICommand OpenModsFolderCommand => new RelayCommand(OpenModsFolder);

        public Visibility ChooseCustomFontVisibility => !String.IsNullOrEmpty(TextFontTask.NewState) ? Visibility.Collapsed : Visibility.Visible;

        public Visibility DeleteCustomFontVisibility => !String.IsNullOrEmpty(TextFontTask.NewState) ? Visibility.Visible : Visibility.Collapsed;

        public ICommand ManageCustomFontCommand => new RelayCommand(ManageCustomFont);

        public ICommand OpenCompatSettingsCommand => new RelayCommand(OpenCompatSettings);

        public ModPresetTask OldAvatarBackgroundTask { get; } = new("OldAvatarBackground", @"ExtraContent\places\Mobile.rbxl", "OldAvatarBackground.rbxl");

        public ModPresetTask OldCharacterSoundsTask { get; } = new("OldCharacterSounds", new()
        {
            { @"content\sounds\action_footsteps_plastic.mp3", "Sounds.OldWalk.mp3"  },
            { @"content\sounds\action_jump.mp3",              "Sounds.OldJump.mp3"  },
            { @"content\sounds\action_get_up.mp3",            "Sounds.OldGetUp.mp3" },
            { @"content\sounds\action_falling.mp3",           "Sounds.Empty.mp3"    },
            { @"content\sounds\action_jump_land.mp3",         "Sounds.Empty.mp3"    },
            { @"content\sounds\action_swim.mp3",              "Sounds.Empty.mp3"    },
            { @"content\sounds\impact_water.mp3",             "Sounds.Empty.mp3"    }
        });

        public EmojiModPresetTask EmojiFontTask { get; } = new();

        public EnumModPresetTask<Enums.CursorType> CursorTypeTask { get; } = new("CursorType", new()
        {
            {
                Enums.CursorType.From2006, new()
                {
                    { @"content\textures\Cursors\KeyboardMouse\ArrowCursor.png",    "Cursor.From2006.ArrowCursor.png"    },
                    { @"content\textures\Cursors\KeyboardMouse\ArrowFarCursor.png", "Cursor.From2006.ArrowFarCursor.png" }
                }
            },
            {
                Enums.CursorType.From2013, new()
                {
                    { @"content\textures\Cursors\KeyboardMouse\ArrowCursor.png",    "Cursor.From2013.ArrowCursor.png"    },
                    { @"content\textures\Cursors\KeyboardMouse\ArrowFarCursor.png", "Cursor.From2013.ArrowFarCursor.png" }
                }
            }
        });

        public FontModPresetTask TextFontTask { get; } = new();

        public bool EnableScreenshotBackup
        {
            get => App.Settings.Prop.EnableScreenshotBackup;
            set
            {
                App.Settings.Prop.EnableScreenshotBackup = value;
                OnPropertyChanged(nameof(EnableScreenshotBackup));
            }
        }

        public string ScreenshotBackupFolder
        {
            get => App.Settings.Prop.ScreenshotBackupFolder;
            set
            {
                App.Settings.Prop.ScreenshotBackupFolder = value;
                OnPropertyChanged(nameof(ScreenshotBackupFolder));
            }
        }

        public ICommand BrowseScreenshotBackupFolderCommand => new RelayCommand(BrowseScreenshotBackupFolder);

        public ICommand OpenScreenshotBackupFolderCommand => new RelayCommand(OpenScreenshotBackupFolder);

        private void BrowseScreenshotBackupFolder()
        {
            using var dialog = new System.Windows.Forms.FolderBrowserDialog();

            if (dialog.ShowDialog() != System.Windows.Forms.DialogResult.OK)
                return;

            ScreenshotBackupFolder = dialog.SelectedPath;
        }

        private void OpenScreenshotBackupFolder()
        {
            if (!String.IsNullOrEmpty(ScreenshotBackupFolder) && Directory.Exists(ScreenshotBackupFolder))
                Process.Start("explorer.exe", ScreenshotBackupFolder);
        }

        // new integration/features
        public bool EnableSpotifyIntegration
        {
            get => App.Settings.Prop.EnableSpotifyIntegration;
            set
            {
                App.Settings.Prop.EnableSpotifyIntegration = value;
                OnPropertyChanged(nameof(EnableSpotifyIntegration));
            }
        }

        public bool ShowRichPresencePlayerCount
        {
            get => App.Settings.Prop.ShowRichPresencePlayerCount;
            set
            {
                App.Settings.Prop.ShowRichPresencePlayerCount = value;
                OnPropertyChanged(nameof(ShowRichPresencePlayerCount));
            }
        }

        public bool ShowRichPresenceElapsedTime
        {
            get => App.Settings.Prop.ShowRichPresenceElapsedTime;
            set
            {
                App.Settings.Prop.ShowRichPresenceElapsedTime = value;
                OnPropertyChanged(nameof(ShowRichPresenceElapsedTime));
            }
        }

        public string CustomRPCButton1Text
        {
            get => App.Settings.Prop.CustomRPCButton1Text;
            set
            {
                App.Settings.Prop.CustomRPCButton1Text = value;
                OnPropertyChanged(nameof(CustomRPCButton1Text));
            }
        }

        public string CustomRPCButton2Text
        {
            get => App.Settings.Prop.CustomRPCButton2Text;
            set
            {
                App.Settings.Prop.CustomRPCButton2Text = value;
                OnPropertyChanged(nameof(CustomRPCButton2Text));
            }
        }

        private void OpenCompatSettings()
        {
            string path = new RobloxPlayerData().ExecutablePath;

            if (File.Exists(path))
                PInvoke.SHObjectProperties(HWND.Null, SHOP_TYPE.SHOP_FILEPATH, path, "Compatibility");
            else
                Frontend.ShowMessageBox(Strings.Common_RobloxNotInstalled, MessageBoxImage.Error);

        }
    }
}

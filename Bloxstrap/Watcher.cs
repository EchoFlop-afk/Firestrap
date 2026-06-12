using Bloxstrap.AppData;
using Bloxstrap.Integrations;

namespace Bloxstrap
{
    public class Watcher : IDisposable
    {
        private readonly InterProcessLock _lock = new("Watcher");

        private readonly WatcherData? _watcherData;
        
        private readonly NotifyIconWrapper? _notifyIcon;

        public readonly ActivityWatcher? ActivityWatcher;

        public readonly WindowManipulation? WindowManipulation;

        public readonly DiscordRichPresence? RichPresence;

        private FileSystemWatcher? _screenshotWatcher;

        public Watcher()
        {
            const string LOG_IDENT = "Watcher";


            if (!_lock.IsAcquired)
            {
                App.Logger.WriteLine(LOG_IDENT, "Watcher instance already exists");
                return;
            }

            string? watcherDataArg = App.LaunchSettings.WatcherFlag.Data;

            if (String.IsNullOrEmpty(watcherDataArg))
            {
#if DEBUG
                string path = new RobloxPlayerData().ExecutablePath;
                if (!File.Exists(path))
                    throw new ApplicationException("Roblox player is not been installed");

                using var gameClientProcess = Process.Start(path);

                while (gameClientProcess.MainWindowHandle == IntPtr.Zero)
                    Thread.Sleep(100);

                _watcherData = new() { ProcessId = gameClientProcess.Id, Handle = gameClientProcess.MainWindowHandle.ToInt64() };
#else
                throw new Exception("Watcher data not specified");
#endif
            }
            else
            {
                _watcherData = JsonSerializer.Deserialize<WatcherData>(Encoding.UTF8.GetString(Convert.FromBase64String(watcherDataArg)));
            }

            if (_watcherData is null)
                throw new Exception("Watcher data is invalid");

            WindowManipulation = new(_watcherData.Handle, _watcherData.ProcessId);

            if (App.Settings.Prop.EnableActivityTracking)
            {
                ActivityWatcher = new(_watcherData.LogFile);

                if (App.Settings.Prop.UseDisableAppPatch)
                {
                    ActivityWatcher.OnAppClose += delegate
                    {
                        App.Logger.WriteLine(LOG_IDENT, "Received desktop app exit, closing Roblox");
                        using var process = Process.GetProcessById(_watcherData.ProcessId);
                        process.CloseMainWindow();
                    };
                }

                if (App.Settings.Prop.UseDiscordRichPresence && !App.State.Prop.WatcherRunning)
                {
                    App.Logger.WriteLine(LOG_IDENT, "Running rpc");
                    RichPresence = new(ActivityWatcher);
                }
            }

            // Initialize screenshot backup watcher
            if (App.Settings.Prop.EnableScreenshotBackup && !String.IsNullOrEmpty(App.Settings.Prop.ScreenshotBackupFolder))
            {
                InitializeScreenshotWatcher();
            }

            _notifyIcon = new(this);
        }

        private void InitializeScreenshotWatcher()
        {
            const string LOG_IDENT = "Watcher::ScreenshotWatcher";
            
            string screenshotsPath = Path.Combine(Paths.LocalAppData, "Roblox", "Screenshots");
            
            if (!Directory.Exists(screenshotsPath))
            {
                App.Logger.WriteLine(LOG_IDENT, $"Creating screenshots directory: {screenshotsPath}");
                Directory.CreateDirectory(screenshotsPath);
            }

            if (!Directory.Exists(App.Settings.Prop.ScreenshotBackupFolder))
            {
                App.Logger.WriteLine(LOG_IDENT, $"Creating backup directory: {App.Settings.Prop.ScreenshotBackupFolder}");
                Directory.CreateDirectory(App.Settings.Prop.ScreenshotBackupFolder);
            }

            _screenshotWatcher = new FileSystemWatcher(screenshotsPath)
            {
                NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite,
                Filter = "*.png"
            };

            _screenshotWatcher.Created += OnScreenshotCreated;
            _screenshotWatcher.EnableRaisingEvents = true;

            App.Logger.WriteLine(LOG_IDENT, $"Watching for screenshots in {screenshotsPath}, backing up to {App.Settings.Prop.ScreenshotBackupFolder}");
        }

        private void OnScreenshotCreated(object sender, FileSystemEventArgs e)
        {
            const string LOG_IDENT = "Watcher::OnScreenshotCreated";

            try
            {
                // Wait for file to be fully written
                Thread.Sleep(500);

                string backupFolder = App.Settings.Prop.ScreenshotBackupFolder;
                if (File.Exists(e.FullPath) && !String.IsNullOrEmpty(backupFolder))
                {
                    string destPath = Path.Combine(backupFolder, e.Name!);
                    
                    // If file already exists, append a number
                    int counter = 1;
                    string fileNameWithoutExt = Path.GetFileNameWithoutExtension(e.Name!)!;
                    string fileExt = Path.GetExtension(e.Name!)!;
                    
                    while (File.Exists(destPath))
                    {
                        destPath = Path.Combine(App.Settings.Prop.ScreenshotBackupFolder, $"{fileNameWithoutExt}_{counter}{fileExt}");
                        counter++;
                    }

                    File.Copy(e.FullPath, destPath);
                    App.Logger.WriteLine(LOG_IDENT, $"Copied screenshot to {destPath}");
                }
            }
            catch (Exception ex)
            {
                App.Logger.WriteLine(LOG_IDENT, $"Failed to copy screenshot");
                App.Logger.WriteException(LOG_IDENT, ex);
            }
        }

        public void KillRobloxProcess() => CloseProcess(_watcherData!.ProcessId, true);

        public void CloseProcess(int pid, bool force = false)
        {
            const string LOG_IDENT = "Watcher::CloseProcess";

            try
            {
                using var process = Process.GetProcessById(pid);

                App.Logger.WriteLine(LOG_IDENT, $"Killing process '{process.ProcessName}' (pid={pid}, force={force})");

                if (process.HasExited)
                {
                    App.Logger.WriteLine(LOG_IDENT, $"PID {pid} has already exited");
                    return;
                }

                if (force)
                    process.Kill();
                else
                    process.CloseMainWindow();
            }
            catch (Exception ex)
            {
                App.Logger.WriteLine(LOG_IDENT, $"PID {pid} could not be closed");
                App.Logger.WriteException(LOG_IDENT, ex);
            }
        }

        public async Task Run()
        {
            if (!_lock.IsAcquired || _watcherData is null)
                return;

            ActivityWatcher?.Start();
            WindowManipulation?.ApplyWindowModifications();

            if (App.Settings.Prop.FakeBorderlessFullscreen)
                WindowManipulation?.FakeBorderless();

            while (Utilities.GetProcessesSafe().Any(x => x.Id == _watcherData.ProcessId))
                await Task.Delay(1000);

            if (_watcherData.AutoclosePids is not null)
            {
                foreach (int pid in _watcherData.AutoclosePids)
                    CloseProcess(pid);
            }

            if (App.LaunchSettings.TestModeFlag.Active)
                Process.Start(Paths.Process, "-settings -testmode");
        }

        public void Dispose()
        {
            App.Logger.WriteLine("Watcher::Dispose", "Disposing Watcher");

            _screenshotWatcher?.Dispose();
            _notifyIcon?.Dispose();
            RichPresence?.Dispose();

            App.State.Prop.WatcherRunning = false;

            GC.SuppressFinalize(this);
        }
    }
}

using System.Diagnostics;

namespace Bloxstrap.Integrations
{
    public class SpotifyIntegration : IDisposable
    {
        private Timer? _timer;

        public bool IsPlaying { get; private set; }

        public SpotifyIntegration()
        {
        }

        public void Start()
        {
            _timer = new Timer(CheckSpotify, null, 0, 2000);
        }

        private void CheckSpotify(object? state)
        {
            Process[] processes = Process.GetProcessesByName("Spotify");
            IsPlaying = processes.Length > 0;
        }

        public void Dispose()
        {
            _timer?.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}

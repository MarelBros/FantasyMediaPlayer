using System;
using System.Windows.Media;

namespace MediaPlayer.Services
{
    public class AudioPlayerService
    {
        private readonly System.Windows.Media.MediaPlayer _player = new System.Windows.Media.MediaPlayer();

        public bool IsPaused { get; private set; }
        public int CurrentIndex { get; private set; } = -1;

        public event EventHandler MediaEnded;

        public AudioPlayerService()
        {
            _player.MediaEnded += (s, e) => MediaEnded?.Invoke(this, EventArgs.Empty);
        }

        public void Play(string path, int index)
        {
            _player.Stop();
            _player.Open(new Uri(path));
            _player.Play();

            CurrentIndex = index;
            IsPaused = false;
        }

        public void TogglePause()
        {
            if (IsPaused)
            {
                _player.Play();
                IsPaused = false;
            }
            else
            {
                _player.Pause();
                IsPaused = true;
            }
        }

        public void Stop()
        {
            _player.Stop();
            CurrentIndex = -1;
            IsPaused = false;
        }

        public void SetVolume(double value)
        {
            _player.Volume = value;
        }
    }
}
using System;
using System.Collections.Generic;
using System.Windows.Media;

namespace MediaPlayer.Services
{
    public class SoundEffectsService
    {
        private readonly List<System.Windows.Media.MediaPlayer> _activePlayers = new();

        public void Play(string relativePath)
        {
            try
            {
                var player = new System.Windows.Media.MediaPlayer();
                player.Open(new Uri(relativePath, UriKind.Relative));
                player.Volume = 0.6;

                player.MediaEnded += (s, e) =>
                {
                    player.Close();
                    _activePlayers.Remove(player);
                };

                _activePlayers.Add(player);
                player.Play();
            }
            catch
            {
            
            }
        }
    }
}

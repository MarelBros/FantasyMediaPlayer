using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using MediaPlayer.Models;

namespace MediaPlayer.Services
{
    public class PlaylistService
    {
        public List<Song> Songs { get; private set; } = new List<Song>();

        public void Add(Song song)
        {
            Songs.Add(song);
        }

        public void RemoveAt(int index)
        {
            Songs.RemoveAt(index);
        }

        public void Clear()
        {
            Songs.Clear();
        }

        public void Save(string path)
        {
            string json = JsonSerializer.Serialize(Songs, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(path, json);
        }

        public void Load(string path)
        {
            string json = File.ReadAllText(path);
            Songs = JsonSerializer.Deserialize<List<Song>>(json) ?? new List<Song>();
        }
    }
}
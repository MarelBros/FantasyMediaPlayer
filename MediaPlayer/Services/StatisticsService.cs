using System.IO;
using System.Text.Json;
using MediaPlayer.Models;

namespace MediaPlayer.Services
{
    public class StatisticsService
    {
        private readonly string _filePath = "statistics.json";

        public AppStatistics Stats { get; private set; }

        public StatisticsService()
        {
            Load();
        }

        public void Load()
        {
            if (File.Exists(_filePath))
            {
                string json = File.ReadAllText(_filePath);
                Stats = JsonSerializer.Deserialize<AppStatistics>(json)
                        ?? new AppStatistics();
            }
            else
            {
                Stats = new AppStatistics();
            }
        }
        public void Reset()
        {
            Stats = new AppStatistics();
            Save();
        }
        public void Save()
        {
            string json = JsonSerializer.Serialize(Stats, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(_filePath, json);
        }

        public void IncrementAdded()
        {
            Stats.SongsAdded++;
            Save();
        }

        public void IncrementRemoved()
        {
            Stats.SongsRemoved++;
            Save();
        }

        public void IncrementOwlClicks()
        {
            Stats.OwlClicks++;
            Save();
        }

        public void IncrementMessageWindowOpened()
        {
            Stats.MessageWindowOpened++;
            Save();
        }
    }
}
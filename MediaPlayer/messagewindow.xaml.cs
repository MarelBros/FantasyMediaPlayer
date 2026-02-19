using MediaPlayer.Models;
using MediaPlayer.Services;
using Microsoft.Win32;
using System.IO;
using System.Windows;

namespace MediaPlayer
{
    public partial class messagewindow : Window
    {
        private readonly MainWindow _main;
        private readonly StatisticsService _statistics;

        public messagewindow(MainWindow main, StatisticsService statistics)
        {
            InitializeComponent();
            _main = main;
            _statistics = statistics;

            _statistics.IncrementMessageWindowOpened();
            ShowStatistics();
            TextBloc.Text = "TAB - открыть дневник\nESC - выйти из приложения\nF5/F9 - Сохранить/Загрузить плейлист";
        }
        private void ShowStatistics()
        {
            statsTextBlock.Text =
                $"Добавлено песен: {_statistics.Stats.SongsAdded}\n" +
                $"Удалено песен: {_statistics.Stats.SongsRemoved}\n" +
                $"Нажатий на сову: {_statistics.Stats.OwlClicks}\n" +
                $"Открытий дневника: {_statistics.Stats.MessageWindowOpened}";
        }
        private void closer_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void pathadd_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Multiselect = true,
                Filter = "Audio files (*.mp3;*.wav)|*.mp3;*.wav"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                foreach (string filename in openFileDialog.FileNames)
                {
                    Song song = new Song
                    {
                        Title = Path.GetFileName(filename),
                        FilePath = filename
                    };

                    _main.AddSong(song);
                }

                this.Close();
            }
        }

        private void Resetter_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
        "Вы уверены, что хотите сбросить статистику?",
        "Подтверждение",
        MessageBoxButton.YesNo,
        MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                _statistics.Reset();
                ShowStatistics();

                MessageBox.Show("Статистика сброшена.");
            }
        }
    }
}

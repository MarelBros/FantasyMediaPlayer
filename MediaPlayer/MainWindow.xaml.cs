using Microsoft.Win32;
using System;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Resources;
using MediaPlayer.Models;
using MediaPlayer.Services;
using MediaPlayer.Helpers;

namespace MediaPlayer
{
    public partial class MainWindow : Window
    {
        public ICommand OpenMessageCommand { get; }
        public ICommand CloseAppCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand LoadCommand { get; }
        private readonly PlaylistService _playlist = new PlaylistService();
        private readonly AudioPlayerService _audio = new AudioPlayerService();
        private readonly StatisticsService _statistics = new StatisticsService();
        private readonly SoundEffectsService _soundEffects = new SoundEffectsService();

        private double volume = 0.5;

        private messagewindow _myWindow;

        private bool _isWandMode = false;
        private bool _repeatMode = false;

        private Song _holdedSong;

        public MainWindow()
        {
            InitializeComponent();
            OpenMessageCommand = new RelayCommand(_ => OpenMessageWindow());
            CloseAppCommand = new RelayCommand(_ => Application.Current.Shutdown());
            SaveCommand = new RelayCommand(_ => SavePlaylist_Click(null, null));
            LoadCommand = new RelayCommand(_ => LoadPlaylist_Click(null, null));

            DataContext = this;
            _holdedSong = new Song();
            myMediaElement.Play();

            _audio.MediaEnded += Audio_MediaEnded;
        }

     
        // Открытие окна добавления
   
        private void Rectangle_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (_myWindow == null || !_myWindow.IsLoaded)
            {
                _soundEffects.Play("Resources/Sounds/message.mp3");
                _myWindow = new messagewindow(this, _statistics);
                _myWindow.Show();
            }
            else
            {
                _myWindow.Activate();
                _myWindow.WindowState = WindowState.Normal;
            }
        }

        private void OpenMessageWindow()
        {
            if (_myWindow == null || !_myWindow.IsLoaded)
            {
                _myWindow = new messagewindow(this, _statistics);
                _soundEffects.Play("Resources/Sounds/message.mp3");
                _myWindow.Show();
            }
            else
            {
                _myWindow.Activate();
                _myWindow.WindowState = WindowState.Normal;
            }
        }
        public void AddSong(Song song)
        {
            _holdedSong = song;
        }

     
        // Фоновое видео
     
        private void MyMediaElement_MediaEnded(object sender, RoutedEventArgs e)
        {
            myMediaElement.Position = TimeSpan.Zero;
            myMediaElement.Play();
        }

       
        // Добавление трека в плейлист
      
        private void RectangleOwl_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            _soundEffects.Play("Resources/Sounds/owl.wav"); ;
            _statistics.IncrementOwlClicks();
            if (string.IsNullOrEmpty(_holdedSong?.Title))
                return;
            _soundEffects.Play("Resources/Sounds/page.mp3");
            try
            {
                if (!File.Exists(_holdedSong.FilePath))
                    throw new Exception("Файл не существует.");

                _playlist.Add(_holdedSong);
                PlayListFiles.Items.Add(_holdedSong);

                new endmessage("Файл успешно загружен!").Show();
            }
            catch (Exception ex)
            {
                new endmessage("Ошибка при открытии файла:\n" + ex.Message).Show();
            }

            _holdedSong = new Song();
            _statistics.IncrementAdded();
        }

    
        // Wand mode
     
        private void Wand_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            _isWandMode = !_isWandMode;

            if (_isWandMode)
            {
                try
                {
                    if (_isWandMode)
                    {
                        Uri cursorUri = new Uri("pack://application:,,,/Resources/Normal Select.cur", UriKind.Absolute);
                        StreamResourceInfo sri = Application.GetResourceStream(cursorUri);
                        if (sri != null)
                        {
                            this.Cursor = new Cursor(sri.Stream);
                        }
                    }
                    else
                    {
                        this.Cursor = Cursors.Arrow;
                    }
                }
                catch
                {
                    MessageBox.Show("Ошибка загрузки курсора.");
                }
            }
            else
            {
                this.Cursor = Cursors.Arrow;
            }
        }

        private void Border_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            _isWandMode = false;
            this.Cursor = Cursors.Arrow;
        }

      
        // Воспроизведение 
     
        private void crystalball_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (!_isWandMode)
                return;

            int index = PlayListFiles.SelectedIndex;

            if (index < 0 || index >= _playlist.Songs.Count)
                return;

            crystalball.Fill.Opacity = 20;

            if (index == _audio.CurrentIndex)
            {
                _audio.TogglePause();
                return;
            }

            try
            {
                var song = _playlist.Songs[index];
                _audio.Play(song.FilePath, index);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка воспроизведения: " + ex.Message);
                StopPlayback();
            }
        }

        private void StopPlayback()
        {
            _audio.Stop();
            _isWandMode = false;
            this.Cursor = Cursors.Arrow;
            crystalball.Fill.Opacity = 0;
        }

     
        // Repeat 
    
        private void Repeat_potion_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            _soundEffects.Play("Resources/Sounds/potion.wav");
            _repeatMode = !_repeatMode;
       
        }

        private void Audio_MediaEnded(object sender, EventArgs e)
        {
            if (!_repeatMode || _playlist.Songs.Count == 0)
                return;

            int next = _audio.CurrentIndex + 1;

            if (next >= _playlist.Songs.Count)
                next = 0;

            var song = _playlist.Songs[next];
            _audio.Play(song.FilePath, next);

            PlayListFiles.SelectedIndex = next;
        }

      
        // Удаление трека 
     
        private void PlayListFiles_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            int index = PlayListFiles.SelectedIndex;

            if (index < 0 || index >= _playlist.Songs.Count)
                return;

            if (index == _audio.CurrentIndex && !_audio.IsPaused)
            {
                MessageBox.Show("Невозможно удалить трек, он сейчас играет!");
                return;
            }

            _playlist.RemoveAt(index);
            PlayListFiles.Items.RemoveAt(index);
            _statistics.IncrementRemoved();

            if (index == _audio.CurrentIndex)
                _audio.Stop();
        }

      
        // Сохранение плейлиста
       
        private void SavePlaylist_Click(object sender, RoutedEventArgs e)
        {
            if (_playlist.Songs.Count == 0)
            {
                MessageBox.Show("Плейлист пуст.");
                return;
            }

            SaveFileDialog dialog = new SaveFileDialog
            {
                Filter = "JSON file (*.json)|*.json",
                DefaultExt = ".json"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    _playlist.Save(dialog.FileName);
                    MessageBox.Show("Плейлист сохранён.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка сохранения: " + ex.Message);
                }
            }
        }
        private void myMediaElement_MouseEnter(object sender, MouseEventArgs e) { Describer.Text = string.Empty; }
        private void Book_MouseEnter(object sender, MouseEventArgs e) { Describer.Text = "Дневник - используется для загрузки музыки и просмотра статистики"; }
        private void Owl_MouseEnter(object sender, MouseEventArgs e) { Describer.Text = "Сова - добавляет музыку в плейлист после загрузки"; }


        // Загрузка плейлиста
    
        private void LoadPlaylist_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Filter = "JSON file (*.json)|*.json"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    _playlist.Load(dialog.FileName);

                    PlayListFiles.Items.Clear();

                    foreach (var song in _playlist.Songs)
                    {
                        if (File.Exists(song.FilePath))
                            PlayListFiles.Items.Add(song);
                    }

                    MessageBox.Show("Плейлист загружен.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки: " + ex.Message);
                }
            }
        }

        private void Sounddown_potion_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            _soundEffects.Play("Resources/Sounds/potion.wav");
            _audio.SetVolume(volume += 0.1);
        }

        private void Soundup_potion_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            _soundEffects.Play("Resources/Sounds/potion.wav");
            _audio.SetVolume(volume -= 0.1);
        }

        private void crystalball_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (!_isWandMode)
                return;
            StopPlayback();
        }

        private void Wand_MouseEnter(object sender, MouseEventArgs e)
        {
            Describer.Text = "Палочка - используйте с волшебным шаром для управления музыкой\nЛКМ - пауза, ПКМ - стоп";
        }

        private void Repeat_potion_MouseEnter(object sender, MouseEventArgs e)
        {
            if (_repeatMode)
            {
                Describer.Text = "Зелье повтора - используйте чтобы поставить плейлист на повтор\nСостояние: действует";
            
            }
            else
            {
                Describer.Text = "Зелье повтора - используйте чтобы поставить плейлист на повтор\nСостояние: не действует";
            
            }
                
        }

        private void Soundup_potion_MouseEnter(object sender, MouseEventArgs e)
        {
            Describer.Text = "Зелье звук+ - используйте чтобы увеличить громкость";
        }

        private void Sounddown_potion_MouseEnter(object sender, MouseEventArgs e)
        {
            Describer.Text = "Зелье звук- - используйте чтобы уменьшить громкость";
        }
    }
}

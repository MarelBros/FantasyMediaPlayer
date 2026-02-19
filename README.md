# FantasyMediaPlayer

Медиаплеер на C# с фантастическим интерфейсом.

## Описание

FantasyMediaPlayer — это десктопный медиаплеер, написанный на C#, который сочетает функциональность с погружающим эстетическим оформлением в стиле фентези. Он предоставляет увлекательный интерфейс для воспроизведения и управления вашими аудиофайлами.

## Возможности

- 🎵 Поддержка воспроизведения аудио 
- 🎨 Фентези дизайн пользовательского интерфейса
- 📁 Управление файлами и навигация по папкам
- 🎚️ Управление громкостью и воспроизведением
- 📊 Поддержка плейлистов

## Требования

- .NET Framework (версия будет указана)
- Windows OS

## Установка

1. Клонируйте репозиторий:
   ```bash
   git clone https://github.com/MarelBros/FantasyMediaPlayer.git
2. Перейдите в директорию проекта:
   ```bash
   cd FantasyMediaPlayer
4. Постройте проект с помощью Visual Studio или .NET CLI:
   ```bash
   dotnet build

## Структура проекта
   ```bash
   /Services
   AudioPlayerService.cs
   SoundEffectsService.cs
   StatisticsService.cs

/Resources
   /Sounds

MainWindow.xaml
messagewindow.xaml
endmessage.xaml
 ```
## Формат статистики
```bash
statistics.json
```
```bash
{
  "SongsAdded": 12,
  "SongsRemoved": 3,
  "OwlClicks": 27,
  "MessageWindowOpened": 5
}
```
## Технологии
- C#

- WPF

- .NET

- JSON Serialization

- MediaPlayer / MediaElement

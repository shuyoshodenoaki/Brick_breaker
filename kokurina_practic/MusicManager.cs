using System;
using System.IO;
using WMPLib; // Подключаем Windows Media Player

namespace kokurina_practic
{
    public static class MusicManager
    {
        private static WindowsMediaPlayer player = new WindowsMediaPlayer();
        private static string currentTrack = "";

        public static void PlayMenuMusic()
        {
            if (currentTrack == "menu") return;
            PlayFromResource(Properties.Resources.music_menu, "menu_music.wav", "menu");
        }

        public static void PlayGameMusic()
        {
            if (currentTrack == "game") return;
            PlayFromResource(Properties.Resources.music_game, "game_music.wav", "game");
        }

        private static void PlayFromResource(UnmanagedMemoryStream stream, string fileName, string trackName)
        {
            try
            {
                player.controls.stop(); // Останавливаем старую музыку

                // Сохраняем ресурс во временный файл 
                string tempPath = Path.Combine(Path.GetTempPath(), fileName);

                // Перезаписываем файл, если его нет
                if (!File.Exists(tempPath) || new FileInfo(tempPath).Length != stream.Length)
                {
                    using (FileStream fs = new FileStream(tempPath, FileMode.Create))
                    {
                        stream.Position = 0;
                        stream.CopyTo(fs);
                    }
                }

                player.URL = tempPath;
                player.settings.volume = 15;
                player.settings.setMode("loop", true); // Бесконечный цикл
                player.controls.play();

                currentTrack = trackName;
            }
            catch
            {
                // Если произошла ошибка, игра не вылетит
            }
        }
            public static void StopMusic()
        {
            try
            {
                player.controls.stop(); // Останавливаем плеер
                currentTrack = "";      // Сбрасываем текущий трек
            }
            catch { }
        }
    }
    
}
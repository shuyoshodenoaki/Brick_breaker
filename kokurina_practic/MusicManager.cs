using System.Media;

namespace kokurina_practic
{
    public static class MusicManager
    {
        private static SoundPlayer player = new SoundPlayer();
        private static string currentTrack = "";

        public static void PlayMenuMusic()
        {
            if (currentTrack == "menu") return;
            player.Stop();
            player.Stream = Properties.Resources.music_menu;
            player.PlayLooping();
            currentTrack = "menu";
        }

        public static void PlayGameMusic()
        {
            if (currentTrack == "game") return;
            player.Stop();
            player.Stream = Properties.Resources.music_game;
            player.PlayLooping();
            currentTrack = "game";
        }
    }
}
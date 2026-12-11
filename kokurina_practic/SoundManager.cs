using System;
using System.Media;
using kokurina_practic.Properties; // Важно: подключаем пространство имен с ресурсами

namespace kokurina_practic
{
    public static class SoundManager
    {
        // Переменные для звуков (они должны быть ВНУТРИ класса)
        public static SoundPlayer PaddleHit = new SoundPlayer(Resources.sfx_paddle);
        public static SoundPlayer BrickHit = new SoundPlayer(Resources.sfx_hit_brick);
        public static SoundPlayer BrickBreak = new SoundPlayer(Resources.sfx_break_brick);
        public static SoundPlayer Explosion = new SoundPlayer(Resources.sfx_explosion);
        public static SoundPlayer Bonus = new SoundPlayer(Resources.sfx_bonus);
        public static SoundPlayer Win = new SoundPlayer(Resources.sfx_win);
        public static SoundPlayer GameOver = new SoundPlayer(Resources.sfx_gameover);

        // Метод для воспроизведения
        public static void PlaySound(SoundPlayer sound)
        {
            if (sound != null)
            {
                sound.Play();
            }
        }
    }
}
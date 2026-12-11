using System;
using System.IO;
using System.Media;
using kokurina_practic.Properties;

namespace kokurina_practic
{
    public static class SoundManager
    {
        
        public static SoundPlayer PaddleHit = new SoundPlayer(Resources.sfx_paddle);
        public static SoundPlayer BrickHit = new SoundPlayer(Resources.sfx_hit_brick);
        public static SoundPlayer BrickBreak = new SoundPlayer(Resources.sfx_break_brick);
        public static SoundPlayer Explosion = new SoundPlayer(Resources.sfx_explosion);
        public static SoundPlayer Bonus = new SoundPlayer(Resources.sfx_bonus);
        public static SoundPlayer Win = new SoundPlayer(Resources.sfx_win);
        public static SoundPlayer GameOver = new SoundPlayer(Resources.sfx_gameover);

        public static void PlaySound(SoundPlayer sound)
        {
            if (sound == null) return;
            Stream source = sound.Stream;
            if (source == null) return;
            if (source.CanSeek) source.Position = 0;
            var oneShot = new SoundPlayer(source);
            oneShot.Play();
        }
    }
}
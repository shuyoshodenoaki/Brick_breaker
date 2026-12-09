using System.Drawing;

namespace kokurina_practic
{
    public class Paddle
    {
        public int X, Y, Width, Height;
        public int Speed = 10;
        public bool MoveLeft, MoveRight;

        public Paddle(int x, int y, int w, int h)
        {
            X = x; Y = y; Width = w; Height = h;
        }

        public void Update(int screenWidth)
        {
            if (MoveLeft && X > 0) X -= Speed;
            if (MoveRight && X < screenWidth - Width) X += Speed;
        }
    }

    public class Ball
    {
        public float X, Y;
        public int Size;
        public float SpeedX, SpeedY;
        public float BaseSpeed;

        public Ball(int x, int y, int size, float speed)
        {
            X = x; Y = y; Size = size;
            BaseSpeed = speed;
            SpeedX = speed; SpeedY = -speed;
        }

        public void Update()
        {
            X += SpeedX; Y += SpeedY;
        }
    }

    public class Brick
    {
        public int X, Y, Width, Height;
        public int Health;
        public int BonusType; // ДОБАВЛЕНО: 0 - нет бонуса, 1 - жизнь, 2 - расширение

        public Brick(int x, int y, int w, int h, int health)
        {
            X = x; Y = y; Width = w; Height = h;
            Health = health;
            BonusType = 0; // По умолчанию бонуса нет
        }
    }

    // класс для падающих бонусов
    public class Bonus
    {
        public int X, Y;
        public int Size = 25;
        public int Speed = 4;
        public int Type; // 1 - жизнь, 2 - расширение

        public Bonus(int x, int y, int type)
        {
            X = x; Y = y; Type = type;
        }

        public void Update()
        {
            Y += Speed;
        }
    }
}
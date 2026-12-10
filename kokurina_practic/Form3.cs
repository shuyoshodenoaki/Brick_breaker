using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace kokurina_practic
{
    public partial class Form3 : Form
    {
        private Timer gameTimer;
        private Paddle paddle;
        private Ball ball;
        private List<Brick> bricks;

        private List<Bonus> bonuses;
        private Random random = new Random();

        private int score = 0;
        private int lives = 3;
        private bool isGameOver = false;
        private int currentDifficulty;

        // Переменные для временного бонуса
        private int defaultPaddleWidth; // Запоминаем обычную ширину платформы
        private int widenTicks = 0;     // Таймер действия бонуса (в тиках)

        // ДОБАВЛЕНО: Таймер для всплывающего текста "+1 ЖИЗНЬ"
        private int lifeNotificationTicks = 0;

        private int screenWidth = 800;
        private int screenHeight = 600;

        public Form3() : this(1) { }
       
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (gameTimer != null)
            {
                gameTimer.Stop();
                gameTimer.Dispose();
            }
            base.OnFormClosing(e);
        }
        public Form3(int difficulty)
        {
            this.Text = "Brick Breaker";
            this.ClientSize = new Size(screenWidth, screenHeight);
            this.DoubleBuffered = true;
            this.KeyPreview = true;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            //Фон
            this.BackgroundImage = Properties.Resources.bg;
            this.BackgroundImageLayout = ImageLayout.Stretch;

            this.KeyDown += Form3_KeyDown;
            this.KeyUp += Form3_KeyUp;

            currentDifficulty = difficulty;
            InitGame();
        }

        private void InitGame()
        {
            float ballSpeed;
            int paddleWidth;

            //параметры сложностей
            switch (currentDifficulty)
            {
                case 0: ballSpeed = 3.5f; paddleWidth = 140; lives = 5; break;
                case 1: ballSpeed = 7.0f; paddleWidth = 100; lives = 3; break;
                case 2: ballSpeed = 12.0f; paddleWidth = 60; lives = 1; break;
                default: ballSpeed = 5.0f; paddleWidth = 100; lives = 3; break;
            }

            // Запоминаем стандартную ширину для этой сложности
            defaultPaddleWidth = paddleWidth;
            widenTicks = 0;

            // ДОБАВЛЕНО: Сбрасываем таймер уведомления
            lifeNotificationTicks = 0;

            score = 0;
            isGameOver = false;

            paddle = new Paddle(screenWidth / 2 - paddleWidth / 2, screenHeight - 40, paddleWidth, 15);
            ball = new Ball(screenWidth / 2, screenHeight / 2, 20, ballSpeed);
            bricks = new List<Brick>();
            bonuses = new List<Bonus>();

            int rows = 5;
            int cols = 10;
            int brickWidth = 70;
            int brickHeight = 25;
            int padding = 5;
            int offsetX = (screenWidth - (cols * (brickWidth + padding))) / 2;
            int offsetY = 50;

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    int health = 1;

                    if (currentDifficulty == 0)
                    {
                        health = (r == 0) ? 2 : 1;
                    }
                    else if (currentDifficulty == 1)
                    {
                        if (r == 0) health = 3;
                        else if (r < 3) health = 2;
                        else health = 1;
                    }
                    else if (currentDifficulty == 2)
                    {
                        if (r < 2) health = 3;
                        else if (r < 4) health = 2;
                        else health = 1;
                    }

                    // 3 взрывных блока (красных) на среднем и сложном уровнях
                    if (currentDifficulty > 0)
                    {
                        if (r == 1 && c == 2) health = -1;
                        if (r == 1 && c == 7) health = -1;
                        if (r == 3 && c == 4) health = -1;
                    }

                    Brick newBrick = new Brick(offsetX + c * (brickWidth + padding),
                                               offsetY + r * (brickHeight + padding),
                                               brickWidth, brickHeight, health);

                    // Шанс 25%, что в разрушаемом кирпиче будет бонус
                    if (health > 0 && random.Next(100) < 25)
                    {
                        newBrick.BonusType = random.Next(1, 3);
                    }

                    bricks.Add(newBrick);
                }
            }

            gameTimer = new Timer();
            gameTimer.Interval = 16;
            gameTimer.Tick += GameLoop;
            gameTimer.Start();
        }

        private void GameLoop(object sender, EventArgs e)
        {
            if (isGameOver) return;

            // Логика отсчета времени для бонуса платформы
            if (widenTicks > 0)
            {
                widenTicks--;
                if (widenTicks <= 0)
                {
                    // Время вышло! Возвращаем платформу к обычному размеру
                    paddle.X += (paddle.Width - defaultPaddleWidth) / 2; // Центрируем обратно
                    paddle.Width = defaultPaddleWidth;
                }
            }

            // ДОБАВЛЕНО: Отсчет времени для надписи "+1 ЖИЗНЬ"
            if (lifeNotificationTicks > 0)
            {
                lifeNotificationTicks--;
            }

            paddle.Update(screenWidth);
            ball.Update();

            if (ball.X <= 0 || ball.X + ball.Size >= screenWidth) ball.SpeedX *= -1;
            if (ball.Y <= 0) ball.SpeedY *= -1;

            if (ball.Y > screenHeight)
            {
                lives--;
                if (lives <= 0)
                {
                    isGameOver = true;
                    gameTimer.Stop();
                    MessageBox.Show($"Слабость. Попробуйте снова. \nВаш счет: {score}", "GAME OVER");
                    Form1 form1 = new Form1();
                    form1.Show();
                    this.Close();
                }
                else
                {
                    ResetBall();
                }
            }

            Rectangle paddleRect = new Rectangle(paddle.X, paddle.Y, paddle.Width, paddle.Height);
            Rectangle ballRect = new Rectangle((int)ball.X, (int)ball.Y, ball.Size, ball.Size);

            if (paddleRect.IntersectsWith(ballRect) && ball.SpeedY > 0)
            {
                float hitPos = (ball.X + ball.Size / 2f - paddle.X) / paddle.Width;
                float maxAngle = 1.05f;
                float angle = (hitPos - 0.5f) * 2 * maxAngle;

                ball.SpeedX = (float)Math.Sin(angle) * ball.BaseSpeed;
                ball.SpeedY = -(float)Math.Cos(angle) * ball.BaseSpeed;
            }

            for (int i = bricks.Count - 1; i >= 0; i--)
            {
                Rectangle brickRect = new Rectangle(bricks[i].X, bricks[i].Y, bricks[i].Width, bricks[i].Height);

                if (brickRect.IntersectsWith(ballRect))
                {
                    if (ball.X + ball.Size - ball.SpeedX < brickRect.Left || ball.X - ball.SpeedX > brickRect.Right)
                        ball.SpeedX *= -1;
                    else
                        ball.SpeedY *= -1;

                    // ЛОГИКА ВЗРЫВНОГО БЛОКА
                    if (bricks[i].Health == -1)
                    {
                        Rectangle explosionArea = new Rectangle(
                            bricks[i].X - bricks[i].Width,
                            bricks[i].Y - bricks[i].Height,
                            bricks[i].Width * 3,
                            bricks[i].Height * 3
                        );

                        for (int j = bricks.Count - 1; j >= 0; j--)
                        {
                            Rectangle otherBrickRect = new Rectangle(bricks[j].X, bricks[j].Y, bricks[j].Width, bricks[j].Height);

                            if (explosionArea.IntersectsWith(otherBrickRect))
                            {
                                if (bricks[j].BonusType > 0)
                                {
                                    bonuses.Add(new Bonus(bricks[j].X + bricks[j].Width / 2 - 12, bricks[j].Y, bricks[j].BonusType));
                                }
                                bricks.RemoveAt(j);
                                score += 5;
                            }
                        }
                        score += 15;
                    }
                    else if (bricks[i].Health > 0)
                    {
                        bricks[i].Health--;
                        score += 5;

                        if (bricks[i].Health <= 0)
                        {
                            score += 10;

                            if (bricks[i].BonusType > 0)
                            {
                                bonuses.Add(new Bonus(bricks[i].X + bricks[i].Width / 2 - 12, bricks[i].Y, bricks[i].BonusType));
                            }
                            bricks.RemoveAt(i);
                        }
                    }
                    break;
                }
            }

            // Логика падения и поимки бонусов
            for (int i = bonuses.Count - 1; i >= 0; i--)
            {
                bonuses[i].Update();
                Rectangle bonusRect = new Rectangle(bonuses[i].X, bonuses[i].Y, bonuses[i].Size, bonuses[i].Size);

                if (paddleRect.IntersectsWith(bonusRect))
                {
                    if (bonuses[i].Type == 1)
                    {
                        lives++;

                        // ДОБАВЛЕНО: Включаем показ текста "+1 ЖИЗНЬ" (120 тиков = ~2 секунды)
                        lifeNotificationTicks = 120;
                    }
                    else if (bonuses[i].Type == 2)
                    {
                        // Теперь платформа становится шире на 80 пикселей
                        // И мы ставим таймер на 300 тиков (примерно 5 секунд)
                        if (paddle.Width <= defaultPaddleWidth + 20)
                        {
                            paddle.Width = defaultPaddleWidth + 80;
                            paddle.X -= 40; // Сдвигаем влево, чтобы осталась по центру
                        }
                        widenTicks = 300; // Сбрасываем таймер (если поймали второй бонус)
                    }
                    bonuses.RemoveAt(i);
                }
                else if (bonuses[i].Y > screenHeight)
                {
                    bonuses.RemoveAt(i);
                }
            }

            //Победа
            if (bricks.Count == 0)
            {
                isGameOver = true;
                gameTimer.Stop();
                MessageBox.Show($"Братан ты крут) \nВаш счет: {score}", "ПОБЕДА!");
                Form1 form1 = new Form1();
                form1.Show();
                this.Hide();
            }

            Invalidate();
        }

        private void ResetBall()
        {
            float startSpeed = (currentDifficulty == 0) ? 3.5f : (currentDifficulty == 2) ? 7.0f : 5.0f;
            ball.X = screenWidth / 2;
            ball.Y = screenHeight / 2;
            ball.SpeedX = startSpeed;
            ball.SpeedY = -startSpeed;

            // Если игрок потерял жизнь, бонус расширения сбрасывается
            if (widenTicks > 0)
            {
                widenTicks = 0;
                paddle.X += (paddle.Width - defaultPaddleWidth) / 2;
                paddle.Width = defaultPaddleWidth;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;

            g.DrawImage(Properties.Resources.paddle, paddle.X, paddle.Y, paddle.Width, paddle.Height);
            g.DrawImage(Properties.Resources.ball, ball.X, ball.Y, ball.Size, ball.Size);

            foreach (var brick in bricks)
            {
                Image brickImg = null;

                switch (brick.Health)
                {
                    case 3: brickImg = Properties.Resources.bricks1; break;
                    case 2: brickImg = Properties.Resources.bricks2; break;
                    case 1: brickImg = Properties.Resources.bricks3; break;
                    case -1: brickImg = Properties.Resources.bricks4; break;
                }

                if (brickImg != null)
                    g.DrawImage(brickImg, brick.X, brick.Y, brick.Width, brick.Height);
                else
                    g.FillRectangle(Brushes.White, brick.X, brick.Y, brick.Width, brick.Height);

                if (brick.BonusType > 0)
                {
                    Brush markerColor = brick.BonusType == 1 ? Brushes.Red : Brushes.Lime;
                    g.FillEllipse(markerColor, brick.X + brick.Width / 2 - 5, brick.Y + brick.Height / 2 - 5, 10, 10);
                }
            }

            foreach (var bonus in bonuses)
            {
                /* ====================================================================
                   КОД ДЛЯ БУДУЩИХ ТЕКСТУРОК БОНУСОВ 
                   
                   if (bonus.Type == 1)
                       g.DrawImage(Properties.Resources.bonus_life, bonus.X, bonus.Y, bonus.Size, bonus.Size);
                   else if (bonus.Type == 2)
                       g.DrawImage(Properties.Resources.bonus_paddle, bonus.X, bonus.Y, bonus.Size, bonus.Size);
                       
                   ==================================================================== */

                if (bonus.Type == 1)
                    g.DrawImage(Properties.Resources.bonus_life, bonus.X, bonus.Y, bonus.Size, bonus.Size);
                else if (bonus.Type == 2)
                    g.FillEllipse(Brushes.Lime, bonus.X, bonus.Y, bonus.Size, bonus.Size);
            }

            // Интерфейс
            g.DrawString($"Очки: {score}", new Font("Impact", 14), Brushes.White, 10, 10);
            g.DrawString($"Жизни: {lives}", new Font("Impact", 14), Brushes.White, screenWidth - 120, 10);

            // Показываем игроку, сколько еще действует бонус
            if (widenTicks > 0)
            {
                int secondsLeft = widenTicks / 60;
                g.DrawString($"Супер-платформа: {secondsLeft}с", new Font("Impact", 12), Brushes.Lime, screenWidth / 2 - 80, 40);
            }

            //Отрисовка надписи "+1 ЖИЗНЬ" по центру экрана
            if (lifeNotificationTicks > 0)
            {
                // Делаем так, чтобы текст немного пульсировал (менял размер)
                float scale = 1.0f + (float)Math.Sin(lifeNotificationTicks * 0.2f) * 0.2f;
                Font lifeFont = new Font("Impact", 24 * scale, FontStyle.Bold);

                // Рисуем черную тень (чтобы читалось на фоне), а сверху красный текст
                g.DrawString("+1 ЖИЗНЬ!", lifeFont, Brushes.Black, screenWidth / 2 - 70 + 2, screenHeight / 2 - 20 + 2);
                g.DrawString("+1 ЖИЗНЬ!", lifeFont, Brushes.Red, screenWidth / 2 - 70, screenHeight / 2 - 20);
            }

            string diffText = currentDifficulty == 0 ? "Нуб" : (currentDifficulty == 1 ? "Нормис" : "Про");
            g.DrawString($"Режим: {diffText}", new Font("Impact", 12), Brushes.LightGray, screenWidth / 2 - 40, 10);

            g.DrawString("Нажмите Esc для выхода в меню", new Font("Impact", 10), Brushes.Gray, 10, screenHeight - 25);
        }

        private void Form3_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left || e.KeyCode == Keys.A) paddle.MoveLeft = true;
            if (e.KeyCode == Keys.Right || e.KeyCode == Keys.D) paddle.MoveRight = true;

            if (e.KeyCode == Keys.Escape)
            {

                if (gameTimer != null) gameTimer.Stop();
                this.Close();
                Form1 form1 = new Form1();
                form1.Show();
                
            }
        }

        private void Form3_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left || e.KeyCode == Keys.A) paddle.MoveLeft = false;
            if (e.KeyCode == Keys.Right || e.KeyCode == Keys.D) paddle.MoveRight = false;
        }
    }
}
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.IO; // Для иконки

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

        private int currentLevel;

        private int defaultPaddleWidth;
        private int widenTicks = 0;
        private int lifeNotificationTicks = 0;

        private int screenWidth = 800;
        private int screenHeight = 600;

        private float customSpeed;
        private int customWidth;
        private bool isPaused = false;

        public Form3() : this(1, 1) { }

        public Form3(int difficulty, int level, float speed = 0, int width = 0)
        {
            this.Text = "Brick Breaker";
            this.ClientSize = new Size(screenWidth, screenHeight);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Иконка
            if (Properties.Resources.iconkisya != null)
            {
                using (MemoryStream ms = new MemoryStream(Properties.Resources.iconkisya))
                {
                    this.Icon = new Icon(ms);
                }
            }

            this.DoubleBuffered = true;
            this.KeyPreview = true;

            this.BackgroundImage = Properties.Resources.bg;
            this.BackgroundImageLayout = ImageLayout.Stretch;

            MusicManager.PlayGameMusic();

            this.KeyDown += Form3_KeyDown;
            this.KeyUp += Form3_KeyUp;

            currentDifficulty = difficulty;
            currentLevel = level;
            customSpeed = speed;
            customWidth = width;

            InitGame();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (gameTimer != null)
            {
                gameTimer.Stop();
                gameTimer.Dispose();
            }
            base.OnFormClosing(e);
        }

        private void InitGame()
        {
            float ballSpeed;
            int paddleWidth;

            switch (currentDifficulty)
            {
                case 0: ballSpeed = 9f; paddleWidth = 140; lives = 5; break;
                case 1: ballSpeed = 7.0f; paddleWidth = 100; lives = 3; break;
                case 2: ballSpeed = 12.0f; paddleWidth = 60; lives = 1; break;
                default: ballSpeed = 5.0f; paddleWidth = 100; lives = 3; break;
            }

            if (customSpeed > 0) ballSpeed = customSpeed;
            if (customWidth > 0) paddleWidth = customWidth;

            defaultPaddleWidth = paddleWidth;
            widenTicks = 0;
            lifeNotificationTicks = 0;

            score = 0;
            isGameOver = false;

            paddle = new Paddle(screenWidth / 2 - paddleWidth / 2, screenHeight - 40, paddleWidth, 20);
            ball = new Ball(screenWidth / 2, screenHeight / 2, 25, ballSpeed);
            bricks = new List<Brick>();
            bonuses = new List<Bonus>();

            SetupLevel();

            gameTimer = new Timer();
            gameTimer.Interval = 16;
            gameTimer.Tick += GameLoop;
            gameTimer.Start();
        }

        private void SetupLevel()
        {
            bricks.Clear();
            bonuses.Clear();

            int bonusChance;
            switch (currentDifficulty)
            {
                case 0: bonusChance = 50; break;
                case 1: bonusChance = 25; break;
                case 2: bonusChance = 10; break;
                default: bonusChance = 25; break;
            }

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
                    bool placeBrick = true;

                    if (currentLevel == 2)
                    {
                        if (currentDifficulty == 0)
                        {
                            placeBrick = ((r + c) % 2 == 0);
                        }
                        else if (currentDifficulty == 1)
                        {
                            placeBrick = (c >= r && c < cols - r);
                        }
                        else if (currentDifficulty == 2)
                        {
                            placeBrick = (r >= 1 && r <= 3 && c >= 2 && c <= 7) || ((r == 1 || r == 3) && (c == 1 || c == 8));
                        }
                    }

                    if (!placeBrick) continue;

                    int health = 1;
                    if (currentDifficulty == 0)
                    {
                        health = (r == 0 && currentLevel == 1) ? 2 : 1;
                    }
                    else if (currentDifficulty == 1)
                    {
                        if (r == 0) health = 3;
                        else if (r < 3) health = 2;
                    }
                    else if (currentDifficulty == 2)
                    {
                        if (r < 2) health = 3;
                        else if (r < 4) health = 2;
                    }

                    if (currentDifficulty > 0 && currentLevel == 2)
                    {
                        if (r == 2 && c == 4) health = -1;
                    }
                    else if (currentDifficulty > 0 && currentLevel == 1)
                    {
                        if (r == 1 && c == 2) health = -1;
                        if (r == 1 && c == 7) health = -1;
                        if (r == 3 && c == 4) health = -1;
                    }

                    Brick newBrick = new Brick(offsetX + c * (brickWidth + padding),
                                               offsetY + r * (brickHeight + padding),
                                               brickWidth, brickHeight, health);

                    if (health > 0 && random.Next(100) < bonusChance)
                    {
                        if (currentDifficulty == 0 && random.Next(100) < 70)
                            newBrick.BonusType = 2;
                        else
                            newBrick.BonusType = random.Next(1, 3);
                    }
                    bricks.Add(newBrick);
                }
            }
        }

        private void GameLoop(object sender, EventArgs e)
        {
            if (isGameOver || isPaused) return;

            if (widenTicks > 0)
            {
                widenTicks--;
                if (widenTicks <= 0)
                {
                    paddle.X += (paddle.Width - defaultPaddleWidth) / 2;
                    paddle.Width = defaultPaddleWidth;
                }
            }

            if (lifeNotificationTicks > 0) lifeNotificationTicks--;

            paddle.Update(screenWidth);
            ball.Update();

            if (ball.X <= 0 || ball.X + ball.Size >= screenWidth) ball.SpeedX *= -1;
            if (ball.Y <= 0) ball.SpeedY *= -1;

            // ПРОИГРЫШ
            if (ball.Y > screenHeight)
            {
                lives--;
                if (lives <= 0)
                {
                    isGameOver = true;
                    gameTimer.Stop();

                    MusicManager.StopMusic();
                    SoundManager.PlaySound(SoundManager.GameOver);

                    this.Hide();
                    FormGameOver gameOver = new FormGameOver(false, score);

                    // Если нажали "Играть снова"
                    if (gameOver.ShowDialog() == DialogResult.Retry)
                    {
                        Form3 newGame = new Form3(currentDifficulty, currentLevel, customSpeed, customWidth);
                        newGame.Show();
                    }
                    // Если нажали "В меню"
                    else
                    {
                        MusicManager.PlayMenuMusic();
                        Form1 form1 = new Form1();
                        form1.Show();
                    }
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
                SoundManager.PlaySound(SoundManager.PaddleHit);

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

                    if (bricks[i].Health == -1)
                    {
                        SoundManager.PlaySound(SoundManager.Explosion);

                        Rectangle explosionArea = new Rectangle(bricks[i].X - bricks[i].Width, bricks[i].Y - bricks[i].Height, bricks[i].Width * 3, bricks[i].Height * 3);
                        for (int j = bricks.Count - 1; j >= 0; j--)
                        {
                            Rectangle otherBrickRect = new Rectangle(bricks[j].X, bricks[j].Y, bricks[j].Width, bricks[j].Height);
                            if (explosionArea.IntersectsWith(otherBrickRect))
                            {
                                if (bricks[j].BonusType > 0) bonuses.Add(new Bonus(bricks[j].X + bricks[j].Width / 2 - 12, bricks[j].Y, bricks[j].BonusType));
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
                        SoundManager.PlaySound(SoundManager.BrickHit);

                        if (bricks[i].Health <= 0)
                        {
                            SoundManager.PlaySound(SoundManager.BrickBreak);
                            score += 10;
                            if (bricks[i].BonusType > 0) bonuses.Add(new Bonus(bricks[i].X + bricks[i].Width / 2 - 12, bricks[i].Y, bricks[i].BonusType));
                            bricks.RemoveAt(i);
                        }
                    }
                    break;
                }
            }

            for (int i = bonuses.Count - 1; i >= 0; i--)
            {
                bonuses[i].Update();
                Rectangle bonusRect = new Rectangle(bonuses[i].X, bonuses[i].Y, bonuses[i].Size, bonuses[i].Size);

                if (paddleRect.IntersectsWith(bonusRect))
                {
                    SoundManager.PlaySound(SoundManager.Bonus);

                    if (bonuses[i].Type == 1)
                    {
                        lives++;
                        lifeNotificationTicks = 120;
                    }
                    else if (bonuses[i].Type == 2)
                    {
                        if (paddle.Width <= defaultPaddleWidth + 20)
                        {
                            paddle.Width = defaultPaddleWidth + 80;
                            paddle.X -= 40;
                        }
                        widenTicks = 300;
                    }
                    bonuses.RemoveAt(i);
                }
                else if (bonuses[i].Y > screenHeight) bonuses.RemoveAt(i);
            }

            // ПОБЕДА
            if (bricks.Count == 0)
            {
                isGameOver = true;
                gameTimer.Stop();

                MusicManager.StopMusic();
                SoundManager.PlaySound(SoundManager.Win);

                this.Hide();
                FormGameOver gameOver = new FormGameOver(true, score);

                // Если нажали "Играть снова"
                if (gameOver.ShowDialog() == DialogResult.Retry)
                {
                    Form3 newGame = new Form3(currentDifficulty, currentLevel, customSpeed, customWidth);
                    newGame.Show();
                }
                // Если нажали "В меню"
                else
                {
                    MusicManager.PlayMenuMusic();
                    Form1 form1 = new Form1();
                    form1.Show();
                }
                this.Close();
            }

            Invalidate();
        }

        private void ResetBall()
        {
            float startSpeed = (currentDifficulty == 0) ? 3.5f : (currentDifficulty == 2) ? 7.0f : 5.0f;
            if (customSpeed > 0) startSpeed = customSpeed;

            ball.X = screenWidth / 2;
            ball.Y = screenHeight / 2;
            ball.SpeedX = startSpeed;
            ball.SpeedY = -startSpeed;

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

                if (brickImg != null) g.DrawImage(brickImg, brick.X, brick.Y, brick.Width, brick.Height);
                else g.FillRectangle(Brushes.White, brick.X, brick.Y, brick.Width, brick.Height);

                if (brick.BonusType > 0)
                {
                    if (brick.BonusType == 1) g.DrawImage(Properties.Resources.bonus_life, brick.X + brick.Width / 2 - 12, brick.Y + brick.Height / 2 - 12, 24, 24);
                    else if (brick.BonusType == 2) g.DrawImage(Properties.Resources.bonus_paddle, brick.X + brick.Width / 2 - 12, brick.Y + brick.Height / 2 - 12, 24, 24);
                }
            }

            foreach (var bonus in bonuses)
            {
                if (bonus.Type == 1) g.DrawImage(Properties.Resources.bonus_life, bonus.X, bonus.Y, bonus.Size, bonus.Size);
                else if (bonus.Type == 2) g.DrawImage(Properties.Resources.bonus_paddle, bonus.X, bonus.Y, bonus.Size, bonus.Size);
            }

            g.DrawString($"Очки: {score}", new Font("Impact", 14), Brushes.White, 10, 10);
            g.DrawString($"Жизни: {lives}", new Font("Impact", 14), Brushes.White, screenWidth - 120, 10);

            g.DrawString($"Уровень: {currentLevel}", new Font("Impact", 14), Brushes.Gray, screenWidth - 120, screenHeight - 30);

            if (widenTicks > 0)
            {
                int secondsLeft = (widenTicks + 59) / 60;
                string text = $"Супер-платформа: {secondsLeft}с";
                Font font = new Font("Impact", 16, FontStyle.Bold);
                SizeF textSize = g.MeasureString(text, font);
                float posX = screenWidth / 2 - textSize.Width / 2;
                float posY = 35;

                g.DrawString(text, font, Brushes.Black, posX + 2, posY + 2);
                g.DrawString(text, font, Brushes.Lime, posX, posY);
            }

            if (lifeNotificationTicks > 0)
            {
                float scale = 1.0f + (float)Math.Sin(lifeNotificationTicks * 0.2f) * 0.2f;
                Font lifeFont = new Font("Impact", 24 * scale, FontStyle.Bold);
                SizeF textSize = g.MeasureString("+1 ЖИЗНЬ!", lifeFont);
                float posX = screenWidth / 2 - textSize.Width / 2;
                float posY = screenHeight / 2 - 50;

                g.DrawString("+1 ЖИЗНЬ!", lifeFont, Brushes.Black, posX + 2, posY + 2);
                g.DrawString("+1 ЖИЗНЬ!", lifeFont, Brushes.Red, posX, posY);
            }

            string diffText = currentDifficulty == 0 ? "Нуб" : (currentDifficulty == 1 ? "Нормис" : "Про");
            g.DrawString($"Режим: {diffText}", new Font("Impact", 12), Brushes.LightGray, screenWidth / 2 - 40, 10);

            g.DrawString("Нажмите Esc для паузы", new Font("Impact", 10), Brushes.Gray, 10, screenHeight - 25);

            if (isPaused)
            {
                using (Brush overlay = new SolidBrush(Color.FromArgb(180, 0, 0, 0)))
                {
                    g.FillRectangle(overlay, 0, 0, screenWidth, screenHeight);
                }

                Font pauseFont = new Font("Impact", 36, FontStyle.Bold);
                Font infoFont = new Font("Impact", 20, FontStyle.Regular);

                SizeF pauseSize = g.MeasureString("ПАУЗА", pauseFont);
                g.DrawString("ПАУЗА", pauseFont, Brushes.White, screenWidth / 2 - pauseSize.Width / 2, screenHeight / 2 - 100);

                string[] lines = {
                    "Нажмите Esc, чтобы продолжить",
                    "Нажмите 1, чтобы выйти в меню",
                    "Нажмите 2, чтобы закрыть игру"
                };
                Brush[] colors = { Brushes.LightGray, Brushes.Lime, Brushes.Red };

                for (int i = 0; i < lines.Length; i++)
                {
                    SizeF lineSize = g.MeasureString(lines[i], infoFont);
                    g.DrawString(lines[i], infoFont, colors[i], screenWidth / 2 - lineSize.Width / 2, screenHeight / 2 - 20 + (i * 40));
                }
            }
        }

        private void Form3_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left || e.KeyCode == Keys.A) paddle.MoveLeft = true;
            if (e.KeyCode == Keys.Right || e.KeyCode == Keys.D) paddle.MoveRight = true;

            if (e.KeyCode == Keys.Escape)
            {
                isPaused = !isPaused;
                Invalidate();
            }

            if (isPaused)
            {
                if (e.KeyCode == Keys.D1 || e.KeyCode == Keys.NumPad1)
                {
                    if (gameTimer != null) gameTimer.Stop();
                    MusicManager.StopMusic();
                    MusicManager.PlayMenuMusic();
                    this.Close();
                    Form1 form1 = new Form1();
                    form1.Show();
                }

                if (e.KeyCode == Keys.D2 || e.KeyCode == Keys.NumPad2)
                {
                    Environment.Exit(0);
                }
            }
        }

        private void Form3_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left || e.KeyCode == Keys.A) paddle.MoveLeft = false;
            if (e.KeyCode == Keys.Right || e.KeyCode == Keys.D) paddle.MoveRight = false;
        }
    }
}
using System;
using System.Drawing;
using System.Windows.Forms;

namespace kokurina_practic
{
    public partial class FormGameOver : Form
    {
        public FormGameOver(bool isWin, int score)
        {
            // Настройки самого окна
            this.Text = isWin ? "Победа!" : "Игра Окончена";
            this.Size = new Size(450, 300);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None; // Убираем стандартные рамки Windows
            this.BackColor = Color.FromArgb(25, 25, 35); // Темный космический фон

            // Рамка вокруг окна
            this.Paint += (s, e) =>
            {
                ControlPaint.DrawBorder(e.Graphics, this.ClientRectangle,
                    isWin ? Color.Lime : Color.Red, 3, ButtonBorderStyle.Solid,
                    isWin ? Color.Lime : Color.Red, 3, ButtonBorderStyle.Solid,
                    isWin ? Color.Lime : Color.Red, 3, ButtonBorderStyle.Solid,
                    isWin ? Color.Lime : Color.Red, 3, ButtonBorderStyle.Solid);
            };

            // Заголовок (ПОБЕДА или ПОРАЖЕНИЕ)
            Label lblTitle = new Label();
            lblTitle.Text = isWin ? "ПОБЕДА!" : "ИГРА ОКОНЧЕНА";
            lblTitle.Font = new Font("Impact", 32, FontStyle.Bold);
            lblTitle.ForeColor = isWin ? Color.Lime : Color.Red;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point((this.Width - 300) / 2, 40); // Примерно по центру
            this.Controls.Add(lblTitle);

            // Отображение счета
            Label lblScore = new Label();
            lblScore.Text = $"Ваш счет: {score}";
            lblScore.Font = new Font("Impact", 20, FontStyle.Regular);
            lblScore.ForeColor = Color.White;
            lblScore.AutoSize = true;
            lblScore.Location = new Point((this.Width - 150) / 2, 120);
            this.Controls.Add(lblScore);

            // Кнопка в меню
            Button btnMenu = new Button();
            btnMenu.Text = "В ГЛАВНОЕ МЕНЮ";
            btnMenu.Font = new Font("Impact", 16, FontStyle.Regular);
            btnMenu.Size = new Size(250, 50);
            btnMenu.Location = new Point((this.Width - 250) / 2, 200);
            btnMenu.BackColor = isWin ? Color.DarkGreen : Color.DarkRed;
            btnMenu.ForeColor = Color.White;
            btnMenu.FlatStyle = FlatStyle.Flat;
            btnMenu.FlatAppearance.BorderSize = 0;
            btnMenu.Cursor = Cursors.Hand;

            // Действие на кнопку
            btnMenu.Click += (s, e) => { this.Close(); };
            this.Controls.Add(btnMenu);
        }
    }
}
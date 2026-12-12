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
            this.Size = new Size(450, 400); // Увеличили высоту, чтобы влезли две кнопки
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.FromArgb(25, 25, 35);

            // Рамка вокруг окна
            this.Paint += (s, e) =>
            {
                ControlPaint.DrawBorder(e.Graphics, this.ClientRectangle,
                    isWin ? Color.Lime : Color.Red, 3, ButtonBorderStyle.Solid,
                    isWin ? Color.Lime : Color.Red, 3, ButtonBorderStyle.Solid,
                    isWin ? Color.Lime : Color.Red, 3, ButtonBorderStyle.Solid,
                    isWin ? Color.Lime : Color.Red, 3, ButtonBorderStyle.Solid);
            };

            // Заголовок
            Label lblTitle = new Label();
            lblTitle.Text = isWin ? "ПОБЕДА!" : "ИГРА ОКОНЧЕНА";
            lblTitle.Font = new Font("Impact", 32, FontStyle.Bold);
            lblTitle.ForeColor = isWin ? Color.Lime : Color.Red;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point((this.Width - 300) / 2, 40);
            this.Controls.Add(lblTitle);

            // Отображение счета
            Label lblScore = new Label();
            lblScore.Text = $"Ваш счет: {score}";
            lblScore.Font = new Font("Impact", 20, FontStyle.Regular);
            lblScore.ForeColor = Color.White;
            lblScore.AutoSize = true;
            lblScore.Location = new Point((this.Width - 150) / 2, 100);
            this.Controls.Add(lblScore);

            // Кнопка "Играть снова"
            Button btnRetry = new Button();
            btnRetry.Text = "ИГРАТЬ СНОВА";
            btnRetry.Font = new Font("Impact", 16, FontStyle.Bold);
            btnRetry.Size = new Size(250, 50);
            btnRetry.Location = new Point((this.Width - 250) / 2, 170);
            btnRetry.BackColor = isWin ? Color.DarkGreen : Color.DarkRed;
            btnRetry.ForeColor = Color.White;
            btnRetry.FlatStyle = FlatStyle.Flat;
            btnRetry.FlatAppearance.BorderSize = 0;
            btnRetry.Cursor = Cursors.Hand;

            // При нажатии отправляем сигнал Retry (перезапуск)
            btnRetry.Click += (s, e) => { this.DialogResult = DialogResult.Retry; this.Close(); };
            this.Controls.Add(btnRetry);

            // Кнопка в меню
            Button btnMenu = new Button();
            btnMenu.Text = "В ГЛАВНОЕ МЕНЮ";
            btnMenu.Font = new Font("Impact", 16, FontStyle.Bold);
            btnMenu.Size = new Size(250, 50);
            btnMenu.Location = new Point((this.Width - 250) / 2, 240);
            btnMenu.BackColor = Color.DimGray;
            btnMenu.ForeColor = Color.White;
            btnMenu.FlatStyle = FlatStyle.Flat;
            btnMenu.FlatAppearance.BorderSize = 0;
            btnMenu.Cursor = Cursors.Hand;

            // При нажатии отправляем сигнал OK (выход в меню)
            btnMenu.Click += (s, e) => { this.DialogResult = DialogResult.OK; this.Close(); };
            this.Controls.Add(btnMenu);
        }
    }
}
using System;
using System.Windows.Forms;

namespace kokurina_practic
{
    public partial class FormSettings : Form
    {
        private int selectedDifficulty;

        public FormSettings(int difficulty)
        {
            InitializeComponent();
            selectedDifficulty = difficulty;

            // Ставим стандартные значения ползунков
            trackBarSpeed.Value = 7;
            trackBarWidth.Value = 100;

            lblSpeed.Text = $"Скорость: {trackBarSpeed.Value}";
            lblWidth.Text = $"Ширина: {trackBarWidth.Value}";

            // ПРИНУДИТЕЛЬНАЯ ПРИВЯЗКА КНОПОК
            this.btnPlay.Click += new EventHandler(btnPlay_Click);
            this.btnBack.Click += new EventHandler(btnBack_Click);

            // Привязка ползунков к обновлению текста
            trackBarSpeed.Scroll += (s, ev) => lblSpeed.Text = $"Скорость: {trackBarSpeed.Value}";
            trackBarWidth.Scroll += (s, ev) => lblWidth.Text = $"Ширина: {trackBarWidth.Value}";
        }


        private void FormSettings_Load(object sender, EventArgs e)
        {
            
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            // Запускаем игру
            Form3 game = new Form3(selectedDifficulty, trackBarSpeed.Value, trackBarWidth.Value);
            game.Show();
            this.Close();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            // Возвращаемся в меню
            Form1 form1 = new Form1();
            form1.Show();
            this.Close();
        }
    }
}
using System;
using System.Windows.Forms;

namespace kokurina_practic
{
    public partial class FormSettings : Form
    {
        private int selectedDifficulty;
        private int selectedLevel;

        public FormSettings(int difficulty, int level)
        {
            InitializeComponent();
            selectedDifficulty = difficulty;
            selectedLevel = level;

            switch (selectedDifficulty)
            {
                case 0: trackBarSpeed.Value = 9; trackBarWidth.Value = 140; break;
                case 1: trackBarSpeed.Value = 7; trackBarWidth.Value = 100; break;
                case 2: trackBarSpeed.Value = 12; trackBarWidth.Value = 60; break;
            }

            lblSpeed.Text = $"Скорость: {trackBarSpeed.Value}";
            lblWidth.Text = $"Ширина: {trackBarWidth.Value}";

            this.btnPlay.Click += new EventHandler(btnPlay_Click);
            this.btnBack.Click += new EventHandler(btnBack_Click);

            trackBarSpeed.Scroll += (s, ev) => lblSpeed.Text = $"Скорость: {trackBarSpeed.Value}";
            trackBarWidth.Scroll += (s, ev) => lblWidth.Text = $"Ширина: {trackBarWidth.Value}";
        }

        // ВОТ ЭТОТ МЕТОД НУЖЕН ДИЗАЙНЕРУ
        private void FormSettings_Load(object sender, EventArgs e) { }
        private void lblWidth_Click(object sender, EventArgs e) { }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            Form3 game = new Form3(selectedDifficulty, selectedLevel, trackBarSpeed.Value, trackBarWidth.Value);
            game.Show();
            this.Close();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            new FormLevelSelect(selectedDifficulty).Show();
            this.Close();
        }
    }
}
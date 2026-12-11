using System;
using System.Windows.Forms;

namespace kokurina_practic
{
    public partial class FormLevelSelect : Form
    {
        private int selectedDifficulty;

        // Форма принимает сложность, которую выбрали в Form2
        public FormLevelSelect(int difficulty)
        {
            InitializeComponent();
            selectedDifficulty = difficulty;
            this.Text = "Выбор уровня";

            // Привязываем кнопки
            btnLevel1.Click += (s, e) => OpenSettings(1);
            btnLevel2.Click += (s, e) => OpenSettings(2);
            btnBack.Click += (s, e) => { new Form2().Show(); this.Close(); };
        }

        private void OpenSettings(int level)
        {
            // Передаем сложность и выбранный уровень в настройки
            FormSettings settings = new FormSettings(selectedDifficulty, level);
            settings.Show();
            this.Close();
        }
    }
}
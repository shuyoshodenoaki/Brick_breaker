using System;
using System.Windows.Forms;

namespace kokurina_practic
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        // ВОТ ЭТИ ДВА МЕТОДА НУЖНЫ ДИЗАЙНЕРУ (ошибки пропадут)
        private void Form2_Load(object sender, EventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }

        private void button2_Click(object sender, EventArgs e) // Нуб
        {
            FormLevelSelect levelSelect = new FormLevelSelect(0);
            levelSelect.Show();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e) // Нормис
        {
            FormLevelSelect levelSelect = new FormLevelSelect(1);
            levelSelect.Show();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e) // Про
        {
            FormLevelSelect levelSelect = new FormLevelSelect(2);
            levelSelect.Show();
            this.Close();
        }

        private void button4_Click(object sender, EventArgs e) // Назад в меню
        {
            new Form1().Show();
            this.Close();
        }
    }
}
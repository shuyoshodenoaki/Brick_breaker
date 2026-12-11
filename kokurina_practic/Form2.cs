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

        private void Form2_Load(object sender, EventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }

        // Нуб
        private void button2_Click(object sender, EventArgs e)
        {
            FormSettings settings = new FormSettings(0); // 0 - Нуб
            settings.Show();
            this.Close(); // Закрываем текущую форму
        }

        // Назад в меню
        private void button4_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Close();
        }

        // Нормис
        private void button1_Click(object sender, EventArgs e)
        {
            FormSettings settings = new FormSettings(1); // 1 - Нормис
            settings.Show();
            this.Close();
        }

        // Про
        private void button3_Click(object sender, EventArgs e)
        {
            FormSettings settings = new FormSettings(2); // 2 - Про
            settings.Show();
            this.Close();
        }
    }
}
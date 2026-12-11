using System;
using System.Windows.Forms;

namespace kokurina_practic
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            MusicManager.PlayMenuMusic(); // Включаем музыку меню
        }

        private void Form1_Load(object sender, EventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }

        private void button2_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.Show();
            Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Просто открываем форму выбора сложности. Музыка НЕ останавливается.
            Form2 form2 = new Form2();
            form2.Show();
            Hide();
        }
    }
}
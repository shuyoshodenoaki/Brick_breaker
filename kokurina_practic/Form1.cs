using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace kokurina_practic
{
    
    public partial class Form1 : Form

    {
        private System.Media.SoundPlayer menuPlayer;
        public Form1()
        {
            InitializeComponent();

            // Включаем музыку меню
            menuPlayer = new System.Media.SoundPlayer(Properties.Resources.music_menu);
            menuPlayer.PlayLooping(); // PlayLooping означает, что музыка будет играть по кругу
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
        {
            Environment.Exit(0);
        }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.Show();
            Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            menuPlayer.Stop(); // <--- Останавливаем музыку меню
            Form2 form2 = new Form2();
            form2.Show();
            Hide();
            // Когда игра закрылась и мы вернулись в меню - включаем музыку обратно
            menuPlayer.PlayLooping();
        }
    }
}

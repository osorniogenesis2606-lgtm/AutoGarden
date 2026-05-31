using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AutoGarden
{
    public partial class Secciones : Form
    {
        public Secciones()
        {
            InitializeComponent();
        }

        private void Secciones_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

            Medicinal medi = new Medicinal();
            medi.Show();

        }

        private void button12_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Ornamental ver = new Ornamental();
            ver.Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Fruta fruti = new Fruta();
            fruti.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Verdura ver = new Verdura();
            ver.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Captus cap = new Captus();
            cap.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Plantasverdes verde = new Plantasverdes();
            verde.Show();
        }
    }
}

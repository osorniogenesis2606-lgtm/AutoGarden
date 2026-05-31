using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AutoGarden
{
    public partial class Splash : Form
    {
        public Splash()
        {
            InitializeComponent();
        }

        private void Splash_Load(object sender, EventArgs e)
        {
            axWindowsMediaPlayer1.URL = "SONIDO CARGA.mp3";

            axWindowsMediaPlayer1.settings.setMode("loop", true);

            axWindowsMediaPlayer1.Ctlcontrols.play();

            timer1.Start();
        }

        int progreso = 0;

        private void timer1_Tick(object sender, EventArgs e)
        {
            progreso++;

            progressBar1.Value = progreso;

            if (progressBar1.Value == 100)
            {
                timer1.Stop();

                MenuAutoGarden abrir = new MenuAutoGarden();
                abrir.Show();

                this.Hide();

                abrir.FormClosed += (s, args) => Application.Exit();

                axWindowsMediaPlayer1.Ctlcontrols.stop();
            }
        }

        private void progressBar1_Click(object sender, EventArgs e)
        {

        }
    }
}

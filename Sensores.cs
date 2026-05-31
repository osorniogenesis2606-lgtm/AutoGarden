using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AutoGarden
{
    public partial class Sensores : Form
    {
        public Sensores()
        {
            InitializeComponent();
        }

        Random r = new Random();

        private void timer1_Tick(object sender, EventArgs e)
        {
            int temperatura = r.Next(20, 35);
            int humedad = r.Next(40, 90);
            double ph = Math.Round(r.NextDouble() * (8 - 5) + 5, 1);

            lblTemperatura.Text = "Temperatura: " + temperatura + " °C";

            lblHumedad.Text = "Humedad: " + humedad + " %";

            lblPh.Text = "pH del suelo: " + ph;
        }

        private void lblHumedad_Click(object sender, EventArgs e)
        {

        }

        private void Sensores_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            int temperatura = r.Next(30, 45);
            int humedad = r.Next(50, 100);
            double ph = Math.Round(r.NextDouble() * (9 - 6) + 6, 2);

            lbltem2.Text = "Temperatura: " + temperatura + " °C";

            lblhum2.Text = "Humedad: " + humedad + " %";

            lblph2.Text = "pH del suelo: " + ph;
        }

        private void timer3_Tick(object sender, EventArgs e)
        {
            int temperatura = r.Next(20, 35);
            int humedad = r.Next(30, 100);
            double ph = Math.Round(r.NextDouble() * (5 - 3) + 6, 2);

            lbltem3.Text = "Temperatura: " + temperatura + " °C";

            lblhum3.Text = "Humedad: " + humedad + " %";

            lblph3.Text = "pH del suelo: " + ph;
        }

        private void timer4_Tick(object sender, EventArgs e)
        {
            int temperatura = r.Next(20, 35);
            int humedad = r.Next(70, 100);
            double ph = Math.Round(r.NextDouble() * (9 - 5) + 6, 8);

            lbltem4.Text = "Temperatura: " + temperatura + " °C";

            lblhum4.Text = "Humedad: " + humedad + " %";

            lblph4.Text = "pH del suelo: " + ph;
        }

        private void timer5_Tick(object sender, EventArgs e)
        {
            int temperatura = r.Next(20, 35);
            int humedad = r.Next(60, 100);
            double ph = Math.Round(r.NextDouble() * (8 - 2) + 4, 9);

            lbltem5.Text = "Temperatura: " + temperatura + " °C";

            lblhum5.Text = "Humedad: " + humedad + " %";

            lblph5.Text = "pH del suelo: " + ph;
        }

        private void timer6_Tick(object sender, EventArgs e)
        {
            int temperatura = r.Next(20, 35);
            int humedad = r.Next(15, 100);
            double ph = Math.Round(r.NextDouble() * (8 - 3) + 5, 2);

            lbltem6.Text = "Temperatura: " + temperatura + " °C";

            lblhum6.Text = "Humedad: " + humedad + " %";

            lblph6.Text = "pH del suelo: " + ph;
        }
    }
}

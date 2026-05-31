using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AutoGarden
{
    public partial class Fruta : Form
    {
        private List<Control> listaControles = new List<Control>();
        public Fruta()
        {
            InitializeComponent();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Fruta_Load(object sender, EventArgs e)
        {



            comboBox1.Items.Add("Manzana");
            comboBox1.Items.Add("Banana");
            comboBox1.Items.Add("Naranja");
            comboBox1.Items.Add("Fresa");
            comboBox1.Items.Add("Uva");
            comboBox1.Items.Add("Piña");
            comboBox1.Items.Add("Mango");
            comboBox1.Items.Add("Pera");
            comboBox1.Items.Add("Sandía");
            comboBox1.Items.Add("Melón");
            comboBox1.Items.Add("Kiwi");
            comboBox1.Items.Add("Papaya");
            comboBox1.Items.Add("Guayaba");
            comboBox1.Items.Add("Durazno");
            comboBox1.Items.Add("Ciruela");
            comboBox1.Items.Add("Cereza");
            comboBox1.Items.Add("Frambuesa");
            comboBox1.Items.Add("Mora");
            comboBox1.Items.Add("Limón");
            comboBox1.Items.Add("Toronja");
            comboBox1.Items.Add("Mandarina");
            comboBox1.Items.Add("Coco");
            comboBox1.Items.Add("Granada");
            comboBox1.Items.Add("Higo");
            comboBox1.Items.Add("Tamarindo");
            comboBox1.Items.Add("Lichi");
            comboBox1.Items.Add("Maracuyá");
            comboBox1.Items.Add("Carambola");
            comboBox1.Items.Add("Chabacano");
            comboBox1.Items.Add("Zarzamora");





        }

        //private int indiceControl = 0;

        private void timer1_Tick(object sender, EventArgs e)
        {



        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

            string fruta = comboBox1.SelectedItem.ToString();

            switch (fruta)
            {
                case "Manzana":
                    lblInformacion.Text =
                        "Humedad ideal: 60% - 75%\n" +
                        "pH ideal: 6.0 - 7.0\n" +
                        "Temperatura ideal: 18°C - 24°C\n" +
                        "Cuidados especiales: Requiere buena poda y bastante luz solar.";
                    pictureBox1.Image = Properties.Resources.manzana;
                    break;

                case "Banana":
                    lblInformacion.Text =
                        "Humedad ideal: 75% - 90%\n" +
                        "pH ideal: 5.5 - 7.0\n" +
                        "Temperatura ideal: 26°C - 30°C\n" +
                        "Cuidados especiales: Necesita mucha agua y clima cálido.";
                    pictureBox1.Image = Properties.Resources.platano;
                    break;

                case "Naranja":
                    lblInformacion.Text =
                        "Humedad ideal: 50% - 70%\n" +
                        "pH ideal: 6.0 - 7.5\n" +
                        "Temperatura ideal: 20°C - 30°C\n" +
                        "Cuidados especiales: Evitar exceso de riego.";
                    pictureBox1.Image = Properties.Resources.naranja;
                    break;

                case "Fresa":
                    lblInformacion.Text =
                        "Humedad ideal: 60% - 80%\n" +
                        "pH ideal: 5.5 - 6.5\n" +
                        "Temperatura ideal: 15°C - 25°C\n" +
                        "Cuidados especiales: Necesita suelo húmedo pero no encharcado.";
                    pictureBox1.Image = Properties.Resources.fresa;
                    break;

                case "Uva":
                    lblInformacion.Text =
                        "Humedad ideal: 50% - 70%\n" +
                        "pH ideal: 5.5 - 7.0\n" +
                        "Temperatura ideal: 18°C - 30°C\n" +
                        "Cuidados especiales: Requiere soporte y poda frecuente.";
                    pictureBox1.Image = Properties.Resources.uva;
                    break;

                case "Piña":
                    lblInformacion.Text =
                        "Humedad ideal: 70% - 85%\n" +
                        "pH ideal: 4.5 - 6.5\n" +
                        "Temperatura ideal: 22°C - 32°C\n" +
                        "Cuidados especiales: Necesita clima cálido y poca agua acumulada.";
                    pictureBox1.Image = Properties.Resources.piña;
                    break;

                case "Mango":
                    lblInformacion.Text =
                        "Humedad ideal: 50% - 70%\n" +
                        "pH ideal: 5.5 - 7.5\n" +
                        "Temperatura ideal: 24°C - 35°C\n" +
                        "Cuidados especiales: Mucho sol y espacio amplio.";
                    pictureBox1.Image = Properties.Resources.mango;
                    break;

                case "Pera":
                    lblInformacion.Text =
                        "Humedad ideal: 60% - 75%\n" +
                        "pH ideal: 6.0 - 7.0\n" +
                        "Temperatura ideal: 18°C - 24°C\n" +
                        "Cuidados especiales: Necesita poda regular.";
                    pictureBox1.Image = Properties.Resources.pera;
                    break;

                case "Sandía":
                    lblInformacion.Text =
                        "Humedad ideal: 60% - 80%\n" +
                        "pH ideal: 6.0 - 7.5\n" +
                        "Temperatura ideal: 22°C - 30°C\n" +
                        "Cuidados especiales: Mucho espacio y abundante luz solar.";
                    pictureBox1.Image = Properties.Resources.sandia;
                    break;

                case "Melón":
                    lblInformacion.Text =
                        "Humedad ideal: 60% - 75%\n" +
                        "pH ideal: 6.0 - 6.8\n" +
                        "Temperatura ideal: 20°C - 30°C\n" +
                        "Cuidados especiales: Evitar exceso de humedad.";
                    pictureBox1.Image = Properties.Resources.melon;
                    break;

                case "Kiwi":
                    lblInformacion.Text =
                        "Humedad ideal: 70% - 85%\n" +
                        "pH ideal: 5.0 - 6.5\n" +
                        "Temperatura ideal: 14°C - 24°C\n" +
                        "Cuidados especiales: Requiere soporte para crecer.";
                    pictureBox1.Image = Properties.Resources.kiwi;
                    break;

                case "Papaya":
                    lblInformacion.Text =
                        "Humedad ideal: 70% - 90%\n" +
                        "pH ideal: 5.5 - 7.0\n" +
                        "Temperatura ideal: 22°C - 32°C\n" +
                        "Cuidados especiales: Sensible al frío.";
                    pictureBox1.Image = Properties.Resources.papaya;
                    break;

                case "Guayaba":
                    lblInformacion.Text =
                        "Humedad ideal: 50% - 75%\n" +
                        "pH ideal: 5.0 - 7.0\n" +
                        "Temperatura ideal: 20°C - 30°C\n" +
                        "Cuidados especiales: Necesita bastante luz.";
                    pictureBox1.Image = Properties.Resources.guayaba;
                    break;

                case "Durazno":
                    lblInformacion.Text =
                        "Humedad ideal: 50% - 70%\n" +
                        "pH ideal: 6.0 - 7.0\n" +
                        "Temperatura ideal: 15°C - 25°C\n" +
                        "Cuidados especiales: Requiere poda y buen drenaje.";
                    pictureBox1.Image = Properties.Resources.durazno;
                    break;

                case "Ciruela":
                    lblInformacion.Text =
                        "Humedad ideal: 60% - 70%\n" +
                        "pH ideal: 5.5 - 6.5\n" +
                        "Temperatura ideal: 18°C - 28°C\n" +
                        "Cuidados especiales: Necesita buena ventilación.";
                    pictureBox1.Image = Properties.Resources.ciruela;
                    break;

                case "Cereza":
                    lblInformacion.Text =
                        "Humedad ideal: 50% - 65%\n" +
                        "pH ideal: 6.0 - 7.0\n" +
                        "Temperatura ideal: 10°C - 24°C\n" +
                        "Cuidados especiales: Sensible al exceso de calor.";
                    pictureBox1.Image = Properties.Resources.cereza;
                    break;

                case "Frambuesa":
                    lblInformacion.Text =
                        "Humedad ideal: 65% - 80%\n" +
                        "pH ideal: 5.5 - 6.5\n" +
                        "Temperatura ideal: 15°C - 24°C\n" +
                        "Cuidados especiales: Necesita riego constante.";
                    pictureBox1.Image = Properties.Resources.frambuesa;
                    break;

                case "Mora":
                    lblInformacion.Text =
                        "Humedad ideal: 60% - 80%\n" +
                        "pH ideal: 5.5 - 6.5\n" +
                        "Temperatura ideal: 16°C - 28°C\n" +
                        "Cuidados especiales: Requiere soporte y poda.";
                    pictureBox1.Image = Properties.Resources.mora;
                    break;

                case "Limón":
                    lblInformacion.Text =
                        "Humedad ideal: 50% - 70%\n" +
                        "pH ideal: 5.5 - 6.5\n" +
                        "Temperatura ideal: 20°C - 30°C\n" +
                        "Cuidados especiales: Mucha luz solar.";
                    pictureBox1.Image = Properties.Resources.limon;
                    break;

                case "Toronja":
                    lblInformacion.Text =
                        "Humedad ideal: 50% - 70%\n" +
                        "pH ideal: 6.0 - 7.0\n" +
                        "Temperatura ideal: 20°C - 30°C\n" +
                        "Cuidados especiales: Evitar heladas.";
                    pictureBox1.Image = Properties.Resources.toronja;
                    break;

                case "Mandarina":
                    lblInformacion.Text =
                        "Humedad ideal: 50% - 70%\n" +
                        "pH ideal: 6.0 - 7.5\n" +
                        "Temperatura ideal: 18°C - 28°C\n" +
                        "Cuidados especiales: Necesita buen drenaje.";
                    pictureBox1.Image = Properties.Resources.mandarina;
                    break;

                case "Coco":
                    lblInformacion.Text =
                        "Humedad ideal: 70% - 90%\n" +
                        "pH ideal: 5.0 - 8.0\n" +
                        "Temperatura ideal: 24°C - 32°C\n" +
                        "Cuidados especiales: Necesita clima tropical.";
                    pictureBox1.Image = Properties.Resources.coco;
                    break;

                case "Granada":
                    lblInformacion.Text =
                        "Humedad ideal: 40% - 60%\n" +
                        "pH ideal: 5.5 - 7.2\n" +
                        "Temperatura ideal: 20°C - 32°C\n" +
                        "Cuidados especiales: Tolera sequía moderada.";
                    pictureBox1.Image = Properties.Resources.granada;
                    break;

                case "Higo":
                    lblInformacion.Text =
                        "Humedad ideal: 50% - 65%\n" +
                        "pH ideal: 6.0 - 7.8\n" +
                        "Temperatura ideal: 18°C - 30°C\n" +
                        "Cuidados especiales: Poco riego en invierno.";
                    pictureBox1.Image = Properties.Resources.higo;
                    break;

                case "Tamarindo":
                    lblInformacion.Text =
                        "Humedad ideal: 50% - 70%\n" +
                        "pH ideal: 5.5 - 7.5\n" +
                        "Temperatura ideal: 25°C - 35°C\n" +
                        "Cuidados especiales: Necesita mucho sol.";
                    pictureBox1.Image = Properties.Resources.tamarindo;
                    break;

                case "Lichi":
                    lblInformacion.Text =
                        "Humedad ideal: 70% - 85%\n" +
                        "pH ideal: 5.0 - 6.5\n" +
                        "Temperatura ideal: 20°C - 30°C\n" +
                        "Cuidados especiales: Sensible al viento fuerte.";
                    pictureBox1.Image = Properties.Resources.lichi;
                    break;

                case "Maracuyá":
                    lblInformacion.Text =
                        "Humedad ideal: 60% - 80%\n" +
                        "pH ideal: 5.5 - 6.5\n" +
                        "Temperatura ideal: 18°C - 28°C\n" +
                        "Cuidados especiales: Requiere soporte para enredarse.";
                    pictureBox1.Image = Properties.Resources.maracuya;
                    break;

                case "Carambola":
                    lblInformacion.Text =
                        "Humedad ideal: 70% - 85%\n" +
                        "pH ideal: 4.5 - 6.5\n" +
                        "Temperatura ideal: 22°C - 32°C\n" +
                        "Cuidados especiales: Sensible al frío.";
                    pictureBox1.Image = Properties.Resources.carambola;
                    break;

                case "Chabacano":
                    lblInformacion.Text =
                        "Humedad ideal: 50% - 65%\n" +
                        "pH ideal: 6.0 - 7.5\n" +
                        "Temperatura ideal: 15°C - 25°C\n" +
                        "Cuidados especiales: Requiere poda anual.";
                    pictureBox1.Image = Properties.Resources.chabacano;
                    break;

                case "Zarzamora":
                    lblInformacion.Text =
                        "Humedad ideal: 60% - 80%\n" +
                        "pH ideal: 5.5 - 6.5\n" +
                        "Temperatura ideal: 16°C - 26°C\n" +
                        "Cuidados especiales: Necesita soporte y riego constante.";
                    pictureBox1.Image = Properties.Resources.zarzamora;
                    break;

                default:
                    lblInformacion.Text = "Información no disponible.";
                    break;
            }
        }
    }
}

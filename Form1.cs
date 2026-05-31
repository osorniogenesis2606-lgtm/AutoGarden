namespace AutoGarden
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            Secciones frm = new Secciones();

            frm.Show();

            // button para hacer llamar a mi segundo froms:
            //Secciones frm = new Secciones();
            //frm.ShowDialog(); // bloquea el anterior
        }

        private void encargadoToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Grafica grafi = new Grafica();

            grafi.Show();


        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void lblEstado_Click(object sender, EventArgs e)
        {


        }
        private async void btnRiego_Click(object sender, EventArgs e)
        {

        }

        private void cmbSeccion_SelectedIndexChanged(object sender, EventArgs e)
        {



        }

        private void lblTiempo_Click(object sender, EventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void direccionToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void contactoToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Sensores frm = new Sensores();

            frm.Show();

            //sensores
            //Sensores abrir = new Sensores();

            //abrir.FormClosed += (s, args) => this.Show();

            //abrir.Show();

            //this.Hide();
        }

        private void riegoManualToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Riego frm = new Riego();

            frm.Show();

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void picRiego_Click(object sender, EventArgs e)
        {

        }

        private void sOBREAUTOGARDENToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void seccionesDeNuestroInvernaderoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Secciones frm = new Secciones();

            frm.Show();
        }

        private void tiposDePlantasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Tiposdeplantas frm = new Tiposdeplantas();

            frm.Show();
        }

        private void notificacionesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Notificaciones frm = new Notificaciones();

            frm.Show();
        }

        private void riegoAutomáticoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Riegoautomatico frm = new Riegoautomatico();

            frm.Show();
        }

        private void programaciónDeRiegoToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void historialDeRiegoToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void administrarInvernaderosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AgregarPlantas Invernadero = new AgregarPlantas();
            Invernadero.Show();
        }

        private void controlDeInvernaderosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmClasificacionPlanta Clasi = new FrmClasificacionPlanta();
            Clasi.Show();
        }

        private void temperaturaAltaToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void registroDeInvernaderosToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }




}


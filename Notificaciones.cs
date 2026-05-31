using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AutoGarden
{
    public partial class Notificaciones : Form
    {
        public Notificaciones()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Creamos una lista temporal para guardar los que vamos a borrar
            List<Control> controlesParaEliminar = new List<Control>();

            // 1. Recorremos TODOS los controles que están en el formulario o panel
            foreach (Control control in this.Controls)
            {
                // ¿Es un GroupBox? Y ¿Está seleccionado (color verde)?
                if (control is GroupBox && control.BackColor == Color.LightGreen)
                {
                    // Lo agregamos a nuestra lista para borrar
                    controlesParaEliminar.Add(control);
                }
            }

            // 2. Si encontramos elementos seleccionados, los eliminamos de la pantalla
            if (controlesParaEliminar.Count > 0)
            {
                foreach (Control gbox in controlesParaEliminar)
                {
                    this.Controls.Remove(gbox); // Lo quita de la pantalla
                    gbox.Dispose();             // Libera la memoria (destruye sus hijos internos)
                }
                MessageBox.Show("Notificaciones eliminadas con éxito.");
            }
            else
            {
                MessageBox.Show("Por favor, selecciona al menos una notificación (haz clic para que se ponga verde).");
            }
        }

        private void groupBoxNotificacion_Enter(object sender, EventArgs e)
        {
            if (groupBoxNotificacion.BackColor == Color.White || groupBoxNotificacion.BackColor == SystemColors.Control)
            {
                groupBoxNotificacion.BackColor = Color.LightGreen;
            }
            else
            {
                groupBoxNotificacion.BackColor = Color.White;
            }


        }

        private void CambiarEstadoSeleccion(object sender, EventArgs e)
        {
            Control controlClickeado = (Control)sender;
            GroupBox gboxObjetivo = null;

            // Si hicieron clic en el GroupBox directamente
            if (controlClickeado is GroupBox)
            {
                gboxObjetivo = (GroupBox)controlClickeado;
            }
            // Si hicieron clic en el PictureBox o Label, buscamos a su "papá" (el GroupBox contenedor)
            else if (controlClickeado.Parent is GroupBox)
            {
                gboxObjetivo = (GroupBox)controlClickeado.Parent;
            }

            // Cambiamos el color del GroupBox correcto
            if (gboxObjetivo != null)
            {
                if (gboxObjetivo.BackColor == Color.LightGreen)
                {
                    gboxObjetivo.BackColor = Color.White; // Deseleccionar
                }
                else
                {
                    gboxObjetivo.BackColor = Color.LightGreen; // Seleccionar
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void groupBoxNotificacion2_Enter(object sender, EventArgs e)
        {


        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Notificaciones_Load(object sender, EventArgs e)
        {

        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Numerics;
using System.Text;
using System.Windows.Forms;

namespace AutoGarden
{
    public partial class AgregarPlantas : Form
    {
        // -----------------------------------------------------------------------------------------
        // PUNTO CUBIERTO: INSTANCIACIÓN DE CLASES PROPIAS PARA RESOLVER TU PROBLEMA
        // Aquí estás creando un objeto ('planta') de la clase 'GestionPlanta', la cual es una clase 
        // propia del proyecto diseñada para manejar la lógica de tu aplicación AutoGarden.
        // -----------------------------------------------------------------------------------------
        GestionPlanta planta = new GestionPlanta();

        public AgregarPlantas()
        {
            InitializeComponent();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            // -----------------------------------------------------------------------------------------
            // PUNTO CUBIERTO: INSTANCIACIÓN DE CLASES PROPIAS
            // Creación de una instancia del formulario 'FrmClasificacionPlanta' para interactuar con él.
            // -----------------------------------------------------------------------------------------
            FrmClasificacionPlanta frm = new FrmClasificacionPlanta();
            frm.Show();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            // -----------------------------------------------------------------------------------------
            // PUNTO CUBIERTO: USO DE EXCEPCIONES
            // Utilizas la estructura try-catch para capturar errores inesperados en tiempo de ejecución
            // al intentar eliminar un elemento, evitando que la aplicación se cierre abruptamente.
            // -----------------------------------------------------------------------------------------
            try
            {
                if (lstPlantas.SelectedIndex == -1)
                {
                    MessageBox.Show(
                        "Seleccione una planta para eliminar.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return;
                }

                planta.EliminarPlanta(lstPlantas);

                MessageBox.Show(
                    "Planta eliminada correctamente.",
                    "Éxito",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                // Aquí se atrapa cualquier excepción y se le muestra el mensaje de error al usuario.
                MessageBox.Show(
                    "Ocurrió un error: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnAbrirClasificacion_Click(object sender, EventArgs e)
        {
            // -----------------------------------------------------------------------------------------
            // PUNTO CUBIERTO: USO DE EXCEPCIONES
            // Bloque try-catch para gestionar de manera segura la validación y el proceso de agregar
            // una nueva planta al sistema a través del objeto 'planta'.
            // -----------------------------------------------------------------------------------------
            try
            {
                // Validar campos vacíos
                if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                    string.IsNullOrWhiteSpace(txtTipo.Text) ||
                    string.IsNullOrWhiteSpace(txtTemperatura.Text) ||
                    string.IsNullOrWhiteSpace(txtHumedad.Text) ||
                    string.IsNullOrWhiteSpace(txtPh.Text))
                {
                    MessageBox.Show(
                        "Por favor complete todos los campos.",
                        "Campos Vacíos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // Validar que sean números
                if (!double.TryParse(txtTemperatura.Text, out _) ||
                    !double.TryParse(txtHumedad.Text, out _) ||
                    !double.TryParse(txtPh.Text, out _))
                {
                    MessageBox.Show(
                        "Temperatura, Humedad y pH deben ser valores numéricos.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return;
                }

                // Agregar planta
                planta.AgregarPlanta(
                    txtNombre,
                    txtTipo,
                    txtTemperatura,
                    txtHumedad,
                    txtPh,
                    lstPlantas);

                MessageBox.Show(
                    "Planta agregada correctamente.",
                    "Éxito",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // Limpiar campos
                txtNombre.Clear();
                txtTipo.Clear();
                txtTemperatura.Clear();
                txtHumedad.Clear();
                txtPh.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ocurrió un error: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void AgregarPlantas_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // -----------------------------------------------------------------------------------------
            // PUNTO CUBIERTO: USO DE EXCEPCIONES
            // Bloque try-catch que previene fallos al realizar operaciones con los ítems de la lista
            // y al intentar desplegar el creador de documentos.
            // -----------------------------------------------------------------------------------------
            try
            {
                if (lstPlantas.Items.Count == 0)
                {
                    MessageBox.Show(
                        "No hay plantas registradas.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // -----------------------------------------------------------------------------------------
                // PUNTO CUBIERTO: INSTANCIACIÓN DE CLASES PROPIAS
                // Se crea la instancia de la clase 'GenerarDoc' encargada de estructurar el reporte de plantas.
                // -----------------------------------------------------------------------------------------
                GenerarDoc gd = new GenerarDoc();

                foreach (var item in lstPlantas.Items)
                {
                    gd.plantas.Add(item.ToString());
                }

                gd.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ocurrió un error al generar el documento: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}

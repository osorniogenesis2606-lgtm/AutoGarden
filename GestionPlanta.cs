using System;
using System.Collections.Generic;
using System.Text;

namespace AutoGarden
{
    //CLASE PRINCIPAL DE MI PROYECTO AUTOGARDEN
    internal class GestionPlanta
    {
            // PROPIEDADES
            public string Nombre { get; set; }
            public string Tipo { get; set; }
            public string TemperaturaIdeal { get; set; }
            public string HumedadIdeal { get; set; }
            public string PhIdeal { get; set; }

            // LISTA PRINCIPAL
            public static List<GestionPlanta> lstPlantas = new List<GestionPlanta>();
            // MÉTODO AGREGAR
 
        public void AgregarPlanta(
                TextBox txtNombre,
                TextBox txtTipo,
                TextBox txtTemperatura,
                TextBox txtHumedad,
                TextBox txtPh,
                ListBox lstDatos)
            {
                // VALIDAR CAMPOS
                if (txtNombre.Text.Trim() == "" ||
                    txtTipo.Text.Trim() == "" ||
                    txtTemperatura.Text.Trim() == "" ||
                    txtHumedad.Text.Trim() == "" ||
                    txtPh.Text.Trim() == "")
                {
                    MessageBox.Show(
                        "Complete todos los campos",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

            // CREAR OBJETO
            // -----------------------------------------------------------------------------------------
            // PUNTO CUBIERTO: INSTANCIACIÓN DE CLASES PROPIAS PARA RESOLVER TU PROBLEMA
            // Aquí estás instanciando un objeto ('planta') de la misma clase 'GestionPlanta'.
            // Cada vez que se presiona el botón agregar, se reserva un espacio en memoria para guardar
            // los atributos específicos de una planta.
            // -----------------------------------------------------------------------------------------
            GestionPlanta planta = new GestionPlanta();

                planta.Nombre = txtNombre.Text;
                planta.Tipo = txtTipo.Text;
                planta.TemperaturaIdeal = txtTemperatura.Text;
                planta.HumedadIdeal = txtHumedad.Text;
                planta.PhIdeal = txtPh.Text;

                // GUARDAR EN LISTA
                lstPlantas.Add(planta);

                // MOSTRAR EN LISTBOX
                lstDatos.Items.Add(
                    planta.Nombre + " | " +
                    planta.Tipo + " | " +
                    planta.TemperaturaIdeal + "°C");

                // LIMPIAR
                txtNombre.Clear();
                txtTipo.Clear();
                txtTemperatura.Clear();
                txtHumedad.Clear();
                txtPh.Clear();

                txtNombre.Focus();
            }

            // MÉTODO ELIMINAR
            public void EliminarPlanta(ListBox lstDatos)
            {
                if (lstDatos.SelectedIndex >= 0)
                {
                    lstPlantas.RemoveAt(lstDatos.SelectedIndex);

                    lstDatos.Items.RemoveAt(lstDatos.SelectedIndex);

                    MessageBox.Show(
                        "Planta eliminada",
                        "AutoGarden",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(
                        "Seleccione una planta",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
        }


    public partial class FrmClasificacionPlanta : Form
    {

    }

}
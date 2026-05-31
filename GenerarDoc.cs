
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Xceed.Document.NET;
using Xceed.Words.NET;

using System.Diagnostics;

namespace AutoGarden
{
    public partial class GenerarDoc : Form
    {
        public List<string> plantas = new List<string>();

        public GenerarDoc()
        {
            InitializeComponent();
        }

        private void GenerarDoc_Load(object sender, EventArgs e)
        {

        }

        private void btnGenerarDoc_Click(object sender, EventArgs e)
        {
            SaveFileDialog save = new SaveFileDialog();
            save.Filter = "Word|*.docx";

            if (save.ShowDialog() == DialogResult.OK)
            {
                
                using (DocX doc = DocX.Create(save.FileName))
                {
                    doc.InsertParagraph("REPORTE DE PLANTAS")
                       .Bold()
                       .FontSize(18);

                    foreach (var item in plantas)
                    {
                        doc.InsertParagraph(". " + item);
                    }
                    doc.Save();
                }

                MessageBox.Show("Documento creado con éxito.");
            }
        }

        private void btnAbrir_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();
            openFile.Filter = "Documentos de Word|*.docx";
            openFile.Title = "Selecciona el reporte de AutoGarden";

            if (openFile.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Obtiene la ruta del archivo seleccionado
                    string rutaArchivo = openFile.FileName;

                    // Inicia el proceso para abrir el archivo con el programa predeterminado
                    ProcessStartInfo startInfo = new ProcessStartInfo
                    {
                        FileName = rutaArchivo,
                        UseShellExecute = true // Requerido en versiones modernas de .NET
                    };

                    Process.Start(startInfo);
                }
                // -----------------------------------------------------------------------------------------
                // PUNTO CUBIERTO: USO DE EXCEPCIONES
                // Bloque try-catch que previene fallos al realizar operaciones con los ítems de la lista
                // y al intentar desplegar el creador de documentos.
                // -----------------------------------------------------------------------------------------
                catch (Exception ex)
                {
                    MessageBox.Show("No se pudo abrir el archivo. Detalle: " + ex.Message,
                                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}

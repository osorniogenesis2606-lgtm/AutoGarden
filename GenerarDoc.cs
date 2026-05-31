
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Xceed.Words.NET;
// Elimina o comenta la línea de Xceed e introduce esta:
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
                // Usando Novacode, esta línea ya no pedirá ninguna licencia
                using (DocX doc = DocX.Create(save.FileName))
                {
                    doc.InsertParagraph("REPORTE DE PLANTAS")
                       .Bold()
                       .FontSize(18);

                    foreach (var item in plantas)
                    {
                        doc.InsertParagraph(". " + item);
                    }

                    // Es una buena práctica guardar explicitamente el documento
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
                catch (Exception ex)
                {
                    MessageBox.Show("No se pudo abrir el archivo. Detalle: " + ex.Message,
                                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }




        }
    }
}

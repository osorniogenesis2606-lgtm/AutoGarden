using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace AutoGarden
{
    public partial class Grafica : Form
    {
        //GRAFICA
        public Grafica()
        {
            InitializeComponent();
        }

        private void Grafica_Load(object sender, EventArgs e)
        {
            CargarGraficaPastel();
        }

        private void CargarGraficaPastel()
        {
            // 1. Limpieza inicial
            chart1.Series.Clear();
            chart1.Titles.Clear();

            // 2. Hacer transparentes TODOS los fondos del componente
            chart1.BackColor = Color.Transparent;

            if (chart1.ChartAreas.Count > 0)
            {
                chart1.ChartAreas[0].BackColor = Color.Transparent;

                // Opcional: Esto le quita los márgenes internos innecesarios al área del pastel
                chart1.ChartAreas[0].Position = new ElementPosition(5, 15, 65, 80);
            }

            if (chart1.Legends.Count > 0)
            {
                chart1.Legends[0].BackColor = Color.Transparent; // Leyenda transparente
                chart1.Legends[0].Docking = Docking.Right;
            }

            // 3. Configuración del Título
            Title titulo = new Title();
            titulo.Text = "Cantidad de Plantas por Categoría";
            titulo.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            titulo.ForeColor = Color.ForestGreen;
            chart1.Titles.Add(titulo);

            // 4. Configuración de la Serie
            Series serie = new Series("Plantas");
            serie.ChartType = SeriesChartType.Pie;

            // Al usar etiquetas afuera ("Outside"), 85 o 90 es el tamaño máximo recomendado 
            // para que no se encoja de golpe el círculo.
            serie["PieRadius"] = "85";

            // Datos
            serie.Points.AddXY("Flores Ornamentales", 8);
            serie.Points.AddXY("Frutas", 5);
            serie.Points.AddXY("Verduras", 6);
            serie.Points.AddXY("Cactus", 4);
            serie.Points.AddXY("Medicinales", 7);
            serie.Points.AddXY("Plantas Verdes", 6);

            serie.IsValueShownAsLabel = true;

            // Etiquetas externas
            serie["PieLabelStyle"] = "Outside";
            serie.Label = "#VALX\n#PERCENT{P1}";

            // Agregar serie al control
            chart1.Series.Add(serie);
        }
    }
}

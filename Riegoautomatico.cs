using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AutoGarden
{

    public partial class Riegoautomatico : Form
    {
        // Variables de estado del sistema
        private int humedadActual = 25; // Iniciamos en 25% como en tu imagen
        private const int HumedadMinima = 30; // Umbral para activar el riego
        private const int HumedadOptima = 80; // Meta a alcanzar
        private bool sistemaAutomaticoActivo = true; // Control de modo
        private bool bombaEncendida = false;


        // El motor de nuestra simulación
        public Riegoautomatico()
        {
            InitializeComponent();
            InicializarControlador();
        }

        private void InicializarControlador()
        {
            timer1.Interval = 1000;
            timer1.Tick -= TimerSimulacion_Tick; // Evita duplicar el evento por si acaso
            timer1.Tick += TimerSimulacion_Tick;
            timer1.Start();

            // Registrar un mensaje inicial para probar de inmediato si escribe
            RegistrarLog("Sistema de monitoreo iniciado correctamente.");

            ActualizarInterfaz();
        }
        private void TimerSimulacion_Tick(object sender, EventArgs e)
        {
            // 1. Simulación del entorno física/bomba
            if (bombaEncendida)
            {
                // Si la bomba está encendida, la humedad sube de 5 en 5%
                humedadActual += 5;
                if (humedadActual > 100) humedadActual = 100;
            }
            else
            {
                // Si está apagada, el suelo se seca lentamente (baja de 1 en 1%)
                humedadActual -= 1;
                if (humedadActual < 0) humedadActual = 0;
            }

            // 2. Lógica del Modo Automático
            if (sistemaAutomaticoActivo)
            {
                if (humedadActual < HumedadMinima && !bombaEncendida)
                {
                    // Alerta: Humedad baja detectada -> Encender bomba
                    bombaEncendida = true;
                    RegistrarLog("Humedad baja detectada. Bomba de riego ACTIVADA.");
                }
                else if (humedadActual >= HumedadOptima && bombaEncendida)
                {
                    // Éxito: Humedad óptima alcanzada -> Apagar bomba
                    bombaEncendida = false;
                    RegistrarLog("Humedad óptima alcanzada. Bomba de riego APAGADA.");
                }
            }

            // 3. Refrescar los componentes visuales de la pantalla
            ActualizarInterfaz();
        }

        private void ActualizarInterfaz()
        {
            // Actualizar textos de porcentaje y estados (Cambia los nombres por tus componentes reales)
            lblHumedadPorcentaje.Text = $"{humedadActual}%";
            progressBarHumedad.Value = humedadActual;

            // Cambiar etiquetas de alertas según el nivel de humedad
            if (humedadActual < HumedadMinima)
            {
                lblHumedadEstado.Text = "Humedad baja";
                lblMensajeInformativo.Text = "El área necesita agua. Se activará el riego automáticamente.";
            }
            else if (humedadActual >= HumedadMinima && humedadActual < HumedadOptima)
            {
                lblHumedadEstado.Text = "Humedad regular";
                lblMensajeInformativo.Text = "Monitoreando el área...";
            }
            else
            {
                lblHumedadEstado.Text = "Humedad adecuada";
                lblMensajeInformativo.Text = "El área cuenta con la humedad ideal.";
            }

            // Reflejar el estado físico de la bomba de agua
            if (bombaEncendida)
            {
                lblBombaEstado.Text = "ENCENDIDA";
                lblBombaCaudal.Text = "12 L / min";
                // Aquí podrías iniciar una animación o cambiar la imagen de la bomba a una activa
            }
            else
            {
                lblBombaEstado.Text = "APAGADA";
                lblBombaCaudal.Text = "0 L / min";
            }
        }
        private void RegistrarLog(string mensaje)
        {
            // Simula el cuadro de "Estado del sistema" agregando la hora actual exacta
            //string horaActual = DateTime.Now.ToString("hh:mm:ss tt");
            // txtEstadoSistemaLog.AppendText($"[{horaActual}] {mensaje}{Environment.NewLine}");
            string horaActual = DateTime.Now.ToString("hh:mm:ss tt");
            txtEstadoSistemaLog.AppendText($"[{horaActual}] {mensaje}{Environment.NewLine}");

            // ESTA LÍNEA HACE EL TRUCO: Fuerza al cuadro a desplazarse hacia abajo
            txtEstadoSistemaLog.ScrollToCaret();





        }

        /// <summary>
        /// EVENTOS DE LOS BOTONES DE CONTROL DE TU INTERFAZ
        /// </summary>
        private void btnIniciarRiegoAutomatico_Click(object sender, EventArgs e)
        {
            
        }

        private void btnPausarRiego_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            RegistrarLog("Simulación pausada.");
        }

        private void btnRiegoManual_Click(object sender, EventArgs e)
        {
            
        }

        private void btnIniciarRiegoAutomatico_Click_1(object sender, EventArgs e)
        {
            sistemaAutomaticoActivo = true;
            timer1.Start();
            RegistrarLog("Modo automático activado por el usuario.");
        }

        private void btnDetenerRiego_Click(object sender, EventArgs e)
        {
            
        }

        private void btnRiegoManual_Click_1(object sender, EventArgs e)
        {

            Riego frm = new Riego();

            frm.Show();


        }
    }
}

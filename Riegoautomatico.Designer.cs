namespace AutoGarden
{
    partial class Riegoautomatico
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Riegoautomatico));
            panel1 = new Panel();
            lblHumedadEstado = new Label();
            lblHumedadPorcentaje = new Label();
            progressBarHumedad = new ProgressBar();
            panel2 = new Panel();
            lblBombaCaudal = new Label();
            lblBombaEstado = new Label();
            pictureBox1 = new PictureBox();
            txtEstadoSistemaLog = new TextBox();
            btnIniciarRiegoAutomatico = new Button();
            btnPausarRiego = new Button();
            btnRiegoManual = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            lblMensajeInformativo = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.WhiteSmoke;
            panel1.Controls.Add(lblHumedadEstado);
            panel1.Controls.Add(lblHumedadPorcentaje);
            panel1.Controls.Add(progressBarHumedad);
            panel1.Location = new Point(116, 50);
            panel1.Name = "panel1";
            panel1.Size = new Size(464, 228);
            panel1.TabIndex = 0;
            // 
            // lblHumedadEstado
            // 
            lblHumedadEstado.AutoSize = true;
            lblHumedadEstado.Font = new Font("Palatino Linotype", 19.8000011F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblHumedadEstado.ForeColor = Color.Green;
            lblHumedadEstado.Location = new Point(81, 98);
            lblHumedadEstado.Name = "lblHumedadEstado";
            lblHumedadEstado.Size = new Size(279, 45);
            lblHumedadEstado.TabIndex = 2;
            lblHumedadEstado.Text = "\"Humedad Baja\"";
            // 
            // lblHumedadPorcentaje
            // 
            lblHumedadPorcentaje.AutoSize = true;
            lblHumedadPorcentaje.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblHumedadPorcentaje.ForeColor = Color.Green;
            lblHumedadPorcentaje.Location = new Point(175, 27);
            lblHumedadPorcentaje.Name = "lblHumedadPorcentaje";
            lblHumedadPorcentaje.Size = new Size(122, 62);
            lblHumedadPorcentaje.TabIndex = 1;
            lblHumedadPorcentaje.Text = "25%";
            // 
            // progressBarHumedad
            // 
            progressBarHumedad.Location = new Point(41, 158);
            progressBarHumedad.Name = "progressBarHumedad";
            progressBarHumedad.Size = new Size(380, 48);
            progressBarHumedad.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.BackColor = Color.WhiteSmoke;
            panel2.Controls.Add(lblBombaCaudal);
            panel2.Controls.Add(lblBombaEstado);
            panel2.Controls.Add(pictureBox1);
            panel2.Location = new Point(654, 50);
            panel2.Name = "panel2";
            panel2.Size = new Size(467, 228);
            panel2.TabIndex = 3;
            // 
            // lblBombaCaudal
            // 
            lblBombaCaudal.AutoSize = true;
            lblBombaCaudal.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblBombaCaudal.ForeColor = Color.Green;
            lblBombaCaudal.Location = new Point(228, 110);
            lblBombaCaudal.Name = "lblBombaCaudal";
            lblBombaCaudal.Size = new Size(215, 46);
            lblBombaCaudal.TabIndex = 4;
            lblBombaCaudal.Text = "\"12 L / min\"";
            // 
            // lblBombaEstado
            // 
            lblBombaEstado.AutoSize = true;
            lblBombaEstado.Font = new Font("Palatino Linotype", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblBombaEstado.ForeColor = Color.Green;
            lblBombaEstado.Location = new Point(223, 59);
            lblBombaEstado.Name = "lblBombaEstado";
            lblBombaEstado.Size = new Size(220, 30);
            lblBombaEstado.TabIndex = 3;
            lblBombaEstado.Text = "Encendida/Apagada";
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources.bombariego;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(217, 228);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // txtEstadoSistemaLog
            // 
            txtEstadoSistemaLog.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            txtEstadoSistemaLog.ForeColor = Color.Green;
            txtEstadoSistemaLog.Location = new Point(116, 341);
            txtEstadoSistemaLog.Multiline = true;
            txtEstadoSistemaLog.Name = "txtEstadoSistemaLog";
            txtEstadoSistemaLog.ReadOnly = true;
            txtEstadoSistemaLog.ScrollBars = ScrollBars.Vertical;
            txtEstadoSistemaLog.Size = new Size(464, 34);
            txtEstadoSistemaLog.TabIndex = 4;
            // 
            // btnIniciarRiegoAutomatico
            // 
            btnIniciarRiegoAutomatico.BackColor = Color.Green;
            btnIniciarRiegoAutomatico.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnIniciarRiegoAutomatico.ForeColor = Color.FromArgb(192, 255, 192);
            btnIniciarRiegoAutomatico.Location = new Point(667, 321);
            btnIniciarRiegoAutomatico.Name = "btnIniciarRiegoAutomatico";
            btnIniciarRiegoAutomatico.Size = new Size(247, 83);
            btnIniciarRiegoAutomatico.TabIndex = 5;
            btnIniciarRiegoAutomatico.Text = "Iniciar Riego \r\nAutomatico";
            btnIniciarRiegoAutomatico.UseVisualStyleBackColor = false;
            btnIniciarRiegoAutomatico.Click += btnIniciarRiegoAutomatico_Click_1;
            // 
            // btnPausarRiego
            // 
            btnPausarRiego.BackColor = Color.Green;
            btnPausarRiego.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnPausarRiego.ForeColor = Color.FromArgb(192, 255, 192);
            btnPausarRiego.Location = new Point(807, 426);
            btnPausarRiego.Name = "btnPausarRiego";
            btnPausarRiego.Size = new Size(247, 83);
            btnPausarRiego.TabIndex = 6;
            btnPausarRiego.Text = "Pausar Riego";
            btnPausarRiego.UseVisualStyleBackColor = false;
            btnPausarRiego.Click += btnPausarRiego_Click;
            // 
            // btnRiegoManual
            // 
            btnRiegoManual.BackColor = Color.Green;
            btnRiegoManual.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnRiegoManual.ForeColor = Color.FromArgb(192, 255, 192);
            btnRiegoManual.Location = new Point(920, 321);
            btnRiegoManual.Name = "btnRiegoManual";
            btnRiegoManual.Size = new Size(247, 83);
            btnRiegoManual.TabIndex = 8;
            btnRiegoManual.Text = "Riego Manual ";
            btnRiegoManual.UseVisualStyleBackColor = false;
            btnRiegoManual.Click += btnRiegoManual_Click_1;
            // 
            // lblMensajeInformativo
            // 
            lblMensajeInformativo.AutoSize = true;
            lblMensajeInformativo.BackColor = Color.White;
            lblMensajeInformativo.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblMensajeInformativo.ForeColor = Color.Green;
            lblMensajeInformativo.Location = new Point(66, 397);
            lblMensajeInformativo.Name = "lblMensajeInformativo";
            lblMensajeInformativo.Size = new Size(60, 217);
            lblMensajeInformativo.TabIndex = 9;
            lblMensajeInformativo.Text = "*      \r\n  \r\n\r\n\r\n\r\n\r\n\r\n";
            // 
            // Riegoautomatico
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.boton_invernadero_listo1;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1235, 762);
            Controls.Add(lblMensajeInformativo);
            Controls.Add(btnRiegoManual);
            Controls.Add(btnPausarRiego);
            Controls.Add(btnIniciarRiegoAutomatico);
            Controls.Add(txtEstadoSistemaLog);
            Controls.Add(panel2);
            Controls.Add(panel1);
            DoubleBuffered = true;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Riegoautomatico";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Riego Automatico";
            Load += Riegoautomatico_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label lblHumedadPorcentaje;
        private ProgressBar progressBarHumedad;
        private Label lblHumedadEstado;
        private Panel panel2;
        private Label lblBombaEstado;
        private PictureBox pictureBox1;
        private Label lblBombaCaudal;
        private TextBox txtEstadoSistemaLog;
        private Button btnIniciarRiegoAutomatico;
        private Button btnPausarRiego;
        private Button btnRiegoManual;
        private System.Windows.Forms.Timer timer1;
        private Label lblMensajeInformativo;
    }
}
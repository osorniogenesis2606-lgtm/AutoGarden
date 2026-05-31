namespace AutoGarden
{
    partial class Riego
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Riego));
            lblEstado = new Label();
            lblTiempo = new Label();
            progressBar5 = new ProgressBar();
            cmbSeccion = new ComboBox();
            btnRegar = new Button();
            SuspendLayout();
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.BackColor = Color.Transparent;
            lblEstado.Font = new Font("MV Boli", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEstado.Location = new Point(26, 255);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(20, 26);
            lblEstado.TabIndex = 0;
            lblEstado.Text = "*";
            // 
            // lblTiempo
            // 
            lblTiempo.AutoSize = true;
            lblTiempo.BackColor = Color.Transparent;
            lblTiempo.Font = new Font("MV Boli", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTiempo.Location = new Point(26, 281);
            lblTiempo.Name = "lblTiempo";
            lblTiempo.Size = new Size(20, 26);
            lblTiempo.TabIndex = 1;
            lblTiempo.Text = "*";
            // 
            // progressBar5
            // 
            progressBar5.Location = new Point(26, 365);
            progressBar5.Name = "progressBar5";
            progressBar5.Size = new Size(284, 29);
            progressBar5.TabIndex = 2;
            // 
            // cmbSeccion
            // 
            cmbSeccion.BackColor = Color.FromArgb(192, 255, 192);
            cmbSeccion.Font = new Font("Britannic Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbSeccion.ForeColor = Color.Green;
            cmbSeccion.FormattingEnabled = true;
            cmbSeccion.Location = new Point(61, 209);
            cmbSeccion.Name = "cmbSeccion";
            cmbSeccion.Size = new Size(227, 34);
            cmbSeccion.TabIndex = 3;
            // 
            // btnRegar
            // 
            btnRegar.BackColor = Color.FromArgb(192, 255, 192);
            btnRegar.Font = new Font("Britannic Bold", 13.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnRegar.Location = new Point(100, 312);
            btnRegar.Name = "btnRegar";
            btnRegar.Size = new Size(128, 47);
            btnRegar.TabIndex = 4;
            btnRegar.Text = "Regar";
            btnRegar.UseVisualStyleBackColor = false;
            btnRegar.Click += btnRegar_Click;
            // 
            // Riego
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Riego_manual_listo;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(352, 450);
            Controls.Add(btnRegar);
            Controls.Add(cmbSeccion);
            Controls.Add(progressBar5);
            Controls.Add(lblTiempo);
            Controls.Add(lblEstado);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Riego";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Riego Autogarden";
            Load += Riego_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblEstado;
        private Label lblTiempo;
        private ProgressBar progressBar5;
        private ComboBox cmbSeccion;
        private Button btnRegar;
    }
}
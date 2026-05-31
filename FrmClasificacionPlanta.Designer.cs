namespace AutoGarden
{



    partial class FrmClasificacionPlanta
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AutoGarden.FrmClasificacionPlanta));
            lblDatoExtra = new Label();
            txtDatoEspecial = new TextBox();
            cmbTipoPlanta = new ComboBox();
            btnFinalizar = new Button();
            txtHumedad = new TextBox();
            txtPh = new TextBox();
            txtTemperatura = new TextBox();
            txtTipo = new TextBox();
            txtNombre = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label6 = new Label();
            label7 = new Label();
            chkEspinas = new CheckBox();
            SuspendLayout();
            // 
            // lblDatoExtra
            // 
            lblDatoExtra.AutoSize = true;
            lblDatoExtra.BackColor = Color.Transparent;
            lblDatoExtra.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDatoExtra.ForeColor = Color.Green;
            lblDatoExtra.Location = new Point(649, 227);
            lblDatoExtra.Name = "lblDatoExtra";
            lblDatoExtra.Size = new Size(145, 28);
            lblDatoExtra.TabIndex = 0;
            lblDatoExtra.Text = "Dato Especial:";
            lblDatoExtra.Click += label1_Click;
            // 
            // txtDatoEspecial
            // 
            txtDatoEspecial.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            txtDatoEspecial.ForeColor = Color.LightPink;
            txtDatoEspecial.Location = new Point(608, 267);
            txtDatoEspecial.Name = "txtDatoEspecial";
            txtDatoEspecial.Size = new Size(210, 34);
            txtDatoEspecial.TabIndex = 1;
            // 
            // cmbTipoPlanta
            // 
            cmbTipoPlanta.BackColor = Color.FromArgb(192, 255, 192);
            cmbTipoPlanta.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            cmbTipoPlanta.ForeColor = Color.LightPink;
            cmbTipoPlanta.FormattingEnabled = true;
            cmbTipoPlanta.Items.AddRange(new object[] { "Fruta", "", "", "Verdura", "", "", "Flor Ornamental", "", "", "Planta Verde", "", "", "Cactus" });
            cmbTipoPlanta.Location = new Point(209, 486);
            cmbTipoPlanta.Name = "cmbTipoPlanta";
            cmbTipoPlanta.Size = new Size(316, 36);
            cmbTipoPlanta.TabIndex = 2;
            cmbTipoPlanta.SelectedIndexChanged += cmbTipo_SelectedIndexChanged;
            // 
            // btnFinalizar
            // 
            btnFinalizar.BackColor = Color.Green;
            btnFinalizar.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFinalizar.ForeColor = Color.GreenYellow;
            btnFinalizar.Location = new Point(649, 457);
            btnFinalizar.Name = "btnFinalizar";
            btnFinalizar.Size = new Size(112, 45);
            btnFinalizar.TabIndex = 3;
            btnFinalizar.Text = "Registrar";
            btnFinalizar.UseVisualStyleBackColor = false;
            btnFinalizar.Click += btnFinalizarRegistro_Click;
            // 
            // txtHumedad
            // 
            txtHumedad.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtHumedad.ForeColor = Color.LightPink;
            txtHumedad.Location = new Point(329, 395);
            txtHumedad.MaxLength = 20;
            txtHumedad.Name = "txtHumedad";
            txtHumedad.Size = new Size(196, 34);
            txtHumedad.TabIndex = 19;
            // 
            // txtPh
            // 
            txtPh.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtPh.ForeColor = Color.LightPink;
            txtPh.Location = new Point(262, 350);
            txtPh.MaxLength = 20;
            txtPh.Name = "txtPh";
            txtPh.Size = new Size(263, 34);
            txtPh.TabIndex = 18;
            // 
            // txtTemperatura
            // 
            txtTemperatura.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtTemperatura.ForeColor = Color.LightPink;
            txtTemperatura.Location = new Point(358, 306);
            txtTemperatura.MaxLength = 20;
            txtTemperatura.Name = "txtTemperatura";
            txtTemperatura.Size = new Size(167, 34);
            txtTemperatura.TabIndex = 17;
            // 
            // txtTipo
            // 
            txtTipo.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtTipo.ForeColor = Color.LightPink;
            txtTipo.Location = new Point(228, 261);
            txtTipo.MaxLength = 20;
            txtTipo.Name = "txtTipo";
            txtTipo.Size = new Size(297, 34);
            txtTipo.TabIndex = 16;
            // 
            // txtNombre
            // 
            txtNombre.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtNombre.ForeColor = Color.LightPink;
            txtNombre.Location = new Point(263, 221);
            txtNombre.MaxLength = 20;
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(262, 34);
            txtNombre.TabIndex = 15;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Green;
            label5.Location = new Point(163, 401);
            label5.Name = "label5";
            label5.Size = new Size(160, 28);
            label5.TabIndex = 14;
            label5.Text = "Humedad Ideal:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Green;
            label4.Location = new Point(163, 356);
            label4.Name = "label4";
            label4.Size = new Size(93, 28);
            label4.TabIndex = 13;
            label4.Text = "Ph ideal:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Green;
            label3.Location = new Point(163, 312);
            label3.Name = "label3";
            label3.Size = new Size(189, 28);
            label3.TabIndex = 12;
            label3.Text = "Temperatura ideal:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Green;
            label2.Location = new Point(163, 267);
            label2.Name = "label2";
            label2.Size = new Size(59, 28);
            label2.TabIndex = 11;
            label2.Text = "Tipo:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Green;
            label6.Location = new Point(163, 227);
            label6.Name = "label6";
            label6.Size = new Size(94, 28);
            label6.TabIndex = 10;
            label6.Text = "Nombre:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.Green;
            label7.Location = new Point(49, 486);
            label7.Name = "label7";
            label7.Size = new Size(154, 28);
            label7.TabIndex = 20;
            label7.Text = "Tipo de Planta:";
            // 
            // chkEspinas
            // 
            chkEspinas.AutoSize = true;
            chkEspinas.BackColor = Color.Transparent;
            chkEspinas.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            chkEspinas.ForeColor = Color.Green;
            chkEspinas.Location = new Point(614, 350);
            chkEspinas.Name = "chkEspinas";
            chkEspinas.Size = new Size(180, 32);
            chkEspinas.TabIndex = 21;
            chkEspinas.Text = "¿Tiene Espinas?";
            chkEspinas.UseVisualStyleBackColor = false;
            chkEspinas.Visible = false;
            // 
            // FrmClasificacionPlanta
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.clasificaciondeplantas;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(982, 627);
            Controls.Add(chkEspinas);
            Controls.Add(label7);
            Controls.Add(txtHumedad);
            Controls.Add(txtPh);
            Controls.Add(txtTemperatura);
            Controls.Add(txtTipo);
            Controls.Add(txtNombre);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label6);
            Controls.Add(btnFinalizar);
            Controls.Add(cmbTipoPlanta);
            Controls.Add(txtDatoEspecial);
            Controls.Add(lblDatoExtra);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmClasificacionPlanta";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmClasificacionPlanta";
            Load += FrmClasificacionPlanta_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDatoExtra;
        private TextBox txtDatoEspecial;
        private ComboBox cmbTipoPlanta;
        private Button btnFinalizar;
        private TextBox txtHumedad;
        private TextBox txtPh;
        private TextBox txtTemperatura;
        private TextBox txtTipo;
        private TextBox txtNombre;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label6;
        private Label label7;
        private CheckBox chkEspinas;
    }
}
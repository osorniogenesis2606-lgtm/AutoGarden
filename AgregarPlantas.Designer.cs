namespace AutoGarden
{
    partial class AgregarPlantas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AgregarPlantas));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtNombre = new TextBox();
            txtTipo = new TextBox();
            txtTemperatura = new TextBox();
            txtPh = new TextBox();
            txtHumedad = new TextBox();
            btnSiguiente = new Button();
            btnEliminar = new Button();
            lstPlantas = new ListBox();
            btnAgregar = new Button();
            btnGenerar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Green;
            label1.Location = new Point(63, 283);
            label1.Name = "label1";
            label1.Size = new Size(94, 28);
            label1.TabIndex = 0;
            label1.Text = "Nombre:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Green;
            label2.Location = new Point(63, 323);
            label2.Name = "label2";
            label2.Size = new Size(59, 28);
            label2.TabIndex = 1;
            label2.Text = "Tipo:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Green;
            label3.Location = new Point(63, 368);
            label3.Name = "label3";
            label3.Size = new Size(189, 28);
            label3.TabIndex = 2;
            label3.Text = "Temperatura ideal:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Green;
            label4.Location = new Point(63, 412);
            label4.Name = "label4";
            label4.Size = new Size(93, 28);
            label4.TabIndex = 3;
            label4.Text = "Ph ideal:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Green;
            label5.Location = new Point(63, 457);
            label5.Name = "label5";
            label5.Size = new Size(160, 28);
            label5.TabIndex = 4;
            label5.Text = "Humedad Ideal:";
            // 
            // txtNombre
            // 
            txtNombre.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtNombre.ForeColor = Color.LightPink;
            txtNombre.Location = new Point(163, 277);
            txtNombre.MaxLength = 20;
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(262, 34);
            txtNombre.TabIndex = 5;
            // 
            // txtTipo
            // 
            txtTipo.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtTipo.ForeColor = Color.LightPink;
            txtTipo.Location = new Point(128, 317);
            txtTipo.MaxLength = 20;
            txtTipo.Name = "txtTipo";
            txtTipo.Size = new Size(297, 34);
            txtTipo.TabIndex = 6;
            // 
            // txtTemperatura
            // 
            txtTemperatura.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtTemperatura.ForeColor = Color.LightPink;
            txtTemperatura.Location = new Point(258, 362);
            txtTemperatura.MaxLength = 20;
            txtTemperatura.Name = "txtTemperatura";
            txtTemperatura.Size = new Size(167, 34);
            txtTemperatura.TabIndex = 7;
            // 
            // txtPh
            // 
            txtPh.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtPh.ForeColor = Color.LightPink;
            txtPh.Location = new Point(162, 406);
            txtPh.MaxLength = 20;
            txtPh.Name = "txtPh";
            txtPh.Size = new Size(263, 34);
            txtPh.TabIndex = 8;
            // 
            // txtHumedad
            // 
            txtHumedad.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtHumedad.ForeColor = Color.LightPink;
            txtHumedad.Location = new Point(229, 451);
            txtHumedad.MaxLength = 20;
            txtHumedad.Name = "txtHumedad";
            txtHumedad.Size = new Size(196, 34);
            txtHumedad.TabIndex = 9;
            // 
            // btnSiguiente
            // 
            btnSiguiente.BackColor = Color.Green;
            btnSiguiente.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSiguiente.ForeColor = Color.GreenYellow;
            btnSiguiente.Location = new Point(454, 440);
            btnSiguiente.Name = "btnSiguiente";
            btnSiguiente.Size = new Size(115, 45);
            btnSiguiente.TabIndex = 10;
            btnSiguiente.Text = "Siguiente";
            btnSiguiente.UseVisualStyleBackColor = false;
            btnSiguiente.Click += btnAgregar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.Green;
            btnEliminar.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEliminar.ForeColor = Color.GreenYellow;
            btnEliminar.Location = new Point(162, 663);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(115, 45);
            btnEliminar.TabIndex = 11;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // lstPlantas
            // 
            lstPlantas.BackColor = Color.LightGreen;
            lstPlantas.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lstPlantas.ForeColor = Color.Green;
            lstPlantas.FormattingEnabled = true;
            lstPlantas.Location = new Point(63, 514);
            lstPlantas.Name = "lstPlantas";
            lstPlantas.Size = new Size(506, 116);
            lstPlantas.TabIndex = 12;
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = Color.Green;
            btnAgregar.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAgregar.ForeColor = Color.GreenYellow;
            btnAgregar.Location = new Point(295, 663);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(115, 45);
            btnAgregar.TabIndex = 13;
            btnAgregar.Text = "Agregar planta";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAbrirClasificacion_Click;
            // 
            // btnGenerar
            // 
            btnGenerar.BackColor = Color.Green;
            btnGenerar.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGenerar.ForeColor = Color.GreenYellow;
            btnGenerar.Location = new Point(162, 725);
            btnGenerar.Name = "btnGenerar";
            btnGenerar.Size = new Size(253, 68);
            btnGenerar.TabIndex = 14;
            btnGenerar.Text = "Generar Documento";
            btnGenerar.UseVisualStyleBackColor = false;
            btnGenerar.Click += button1_Click;
            // 
            // AgregarPlantas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.agregar_plantas;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(637, 900);
            Controls.Add(btnGenerar);
            Controls.Add(btnAgregar);
            Controls.Add(lstPlantas);
            Controls.Add(btnEliminar);
            Controls.Add(btnSiguiente);
            Controls.Add(txtHumedad);
            Controls.Add(txtPh);
            Controls.Add(txtTemperatura);
            Controls.Add(txtTipo);
            Controls.Add(txtNombre);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AgregarPlantas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AdministrarInvernadero";
            Load += AgregarPlantas_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtNombre;
        private TextBox txtTipo;
        private TextBox txtTemperatura;
        private TextBox txtPh;
        private TextBox txtHumedad;
        private Button btnSiguiente;
        private Button btnEliminar;
        private ListBox lstPlantas;
        private Button btnAgregar;
        private Button btnGenerar;
    }
}
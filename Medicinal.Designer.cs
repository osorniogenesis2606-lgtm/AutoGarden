namespace AutoGarden
{
    partial class Medicinal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Medicinal));
            lblnombre = new Label();
            comboBox1 = new ComboBox();
            lblInformacion = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblnombre
            // 
            lblnombre.AutoSize = true;
            lblnombre.Font = new Font("Harrington", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblnombre.ForeColor = Color.FromArgb(0, 192, 0);
            lblnombre.Location = new Point(102, 211);
            lblnombre.Name = "lblnombre";
            lblnombre.Size = new Size(366, 35);
            lblnombre.TabIndex = 0;
            lblnombre.Text = "Medicinales Disponibles:";
            // 
            // comboBox1
            // 
            comboBox1.BackColor = Color.FromArgb(192, 255, 192);
            comboBox1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            comboBox1.ForeColor = Color.Black;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(101, 276);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(367, 39);
            comboBox1.TabIndex = 1;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // lblInformacion
            // 
            lblInformacion.AutoSize = true;
            lblInformacion.BackColor = Color.WhiteSmoke;
            lblInformacion.Font = new Font("Tahoma", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblInformacion.Location = new Point(41, 353);
            lblInformacion.Name = "lblInformacion";
            lblInformacion.Size = new Size(27, 28);
            lblInformacion.TabIndex = 2;
            lblInformacion.Text = "*";
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Location = new Point(162, 575);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(187, 159);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // Medicinal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.medicinalmargen;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(559, 824);
            Controls.Add(pictureBox1);
            Controls.Add(lblInformacion);
            Controls.Add(comboBox1);
            Controls.Add(lblnombre);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Medicinal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Medicinal";
            Load += Medicinal_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblnombre;
        private ComboBox comboBox1;
        private Label lblInformacion;
        private PictureBox pictureBox1;
    }
}
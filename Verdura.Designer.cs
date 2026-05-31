namespace AutoGarden
{
    partial class Verdura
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Verdura));
            label1 = new Label();
            comboBox1 = new ComboBox();
            lblInformacion = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Harrington", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(0, 192, 0);
            label1.Location = new Point(162, 188);
            label1.Name = "label1";
            label1.Size = new Size(330, 35);
            label1.TabIndex = 0;
            label1.Text = "Verduras Disponibles:";
            // 
            // comboBox1
            // 
            comboBox1.BackColor = Color.FromArgb(192, 255, 192);
            comboBox1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(162, 239);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(330, 39);
            comboBox1.TabIndex = 1;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // lblInformacion
            // 
            lblInformacion.AutoSize = true;
            lblInformacion.BackColor = Color.WhiteSmoke;
            lblInformacion.Font = new Font("Tahoma", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblInformacion.Location = new Point(130, 303);
            lblInformacion.Name = "lblInformacion";
            lblInformacion.Size = new Size(27, 28);
            lblInformacion.TabIndex = 2;
            lblInformacion.Text = "*";
            lblInformacion.Click += label2_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Location = new Point(213, 451);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(179, 137);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // Verdura
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.verduramargen;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(598, 745);
            Controls.Add(pictureBox1);
            Controls.Add(lblInformacion);
            Controls.Add(comboBox1);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Verdura";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Verdura";
            Load += Verdura_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox comboBox1;
        private Label lblInformacion;
        private PictureBox pictureBox1;
    }
}
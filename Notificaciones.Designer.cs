namespace AutoGarden
{
    partial class Notificaciones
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Notificaciones));
            pictureBox1 = new PictureBox();
            label1 = new Label();
            groupBoxNotificacion = new GroupBox();
            button1 = new Button();
            groupBoxNotificacion2 = new GroupBox();
            label2 = new Label();
            pictureBox2 = new PictureBox();
            groupBox1 = new GroupBox();
            label3 = new Label();
            pictureBox3 = new PictureBox();
            groupBox2 = new GroupBox();
            label4 = new Label();
            pictureBox4 = new PictureBox();
            groupBox3 = new GroupBox();
            label5 = new Label();
            pictureBox5 = new PictureBox();
            groupBox4 = new GroupBox();
            label6 = new Label();
            pictureBox6 = new PictureBox();
            groupBox5 = new GroupBox();
            label7 = new Label();
            pictureBox7 = new PictureBox();
            label8 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBoxNotificacion.SuspendLayout();
            groupBoxNotificacion2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources.planta1;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(6, 6);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(77, 64);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Click += CambiarEstadoSeleccion;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.White;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Green;
            label1.Location = new Point(89, 6);
            label1.Name = "label1";
            label1.Size = new Size(293, 60);
            label1.TabIndex = 1;
            label1.Text = "Plantas Ornamentales\r\nRequiere riego para mantener sus flores \r\nradiantes.  3 min";
            label1.Click += CambiarEstadoSeleccion;
            // 
            // groupBoxNotificacion
            // 
            groupBoxNotificacion.BackColor = Color.White;
            groupBoxNotificacion.Controls.Add(label1);
            groupBoxNotificacion.Controls.Add(pictureBox1);
            groupBoxNotificacion.Location = new Point(90, 102);
            groupBoxNotificacion.Name = "groupBoxNotificacion";
            groupBoxNotificacion.Size = new Size(404, 73);
            groupBoxNotificacion.TabIndex = 2;
            groupBoxNotificacion.TabStop = false;
            groupBoxNotificacion.Enter += CambiarEstadoSeleccion;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(192, 255, 192);
            button1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.Green;
            button1.Location = new Point(204, 698);
            button1.Name = "button1";
            button1.Size = new Size(149, 46);
            button1.TabIndex = 3;
            button1.Text = "Eliminar";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // groupBoxNotificacion2
            // 
            groupBoxNotificacion2.BackColor = Color.White;
            groupBoxNotificacion2.Controls.Add(label2);
            groupBoxNotificacion2.Controls.Add(pictureBox2);
            groupBoxNotificacion2.Location = new Point(90, 181);
            groupBoxNotificacion2.Name = "groupBoxNotificacion2";
            groupBoxNotificacion2.Size = new Size(404, 73);
            groupBoxNotificacion2.TabIndex = 3;
            groupBoxNotificacion2.TabStop = false;
            groupBoxNotificacion2.Enter += CambiarEstadoSeleccion;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.White;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Green;
            label2.Location = new Point(89, 10);
            label2.Name = "label2";
            label2.Size = new Size(293, 60);
            label2.TabIndex = 1;
            label2.Text = "Frutas\r\nRequiere riego para mantener sus flores \r\nradiantes.  5 min";
            label2.Click += CambiarEstadoSeleccion;
            // 
            // pictureBox2
            // 
            pictureBox2.BackgroundImage = Properties.Resources.button_fruta1;
            pictureBox2.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox2.Location = new Point(6, 6);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(77, 64);
            pictureBox2.TabIndex = 0;
            pictureBox2.TabStop = false;
            pictureBox2.Click += CambiarEstadoSeleccion;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.White;
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(pictureBox3);
            groupBox1.Location = new Point(90, 260);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(404, 73);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Enter += CambiarEstadoSeleccion;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.White;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Green;
            label3.Location = new Point(89, 10);
            label3.Name = "label3";
            label3.Size = new Size(293, 60);
            label3.TabIndex = 1;
            label3.Text = "Plantas verdes\r\nRequiere riego para mantener sus flores \r\nradiantes.  13 min";
            label3.Click += CambiarEstadoSeleccion;
            // 
            // pictureBox3
            // 
            pictureBox3.BackgroundImage = Properties.Resources.button_palmas1;
            pictureBox3.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox3.Location = new Point(6, 6);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(77, 64);
            pictureBox3.TabIndex = 0;
            pictureBox3.TabStop = false;
            pictureBox3.Click += CambiarEstadoSeleccion;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.White;
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(pictureBox4);
            groupBox2.Location = new Point(90, 339);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(404, 73);
            groupBox2.TabIndex = 5;
            groupBox2.TabStop = false;
            groupBox2.Enter += CambiarEstadoSeleccion;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.White;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Green;
            label4.Location = new Point(89, 10);
            label4.Name = "label4";
            label4.Size = new Size(293, 60);
            label4.TabIndex = 1;
            label4.Text = "Frutas\r\nRequiere riego para mantener sus flores \r\nradiantes.  22 min";
            label4.Click += CambiarEstadoSeleccion;
            // 
            // pictureBox4
            // 
            pictureBox4.BackgroundImage = Properties.Resources.button_captus;
            pictureBox4.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox4.Location = new Point(6, 6);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(77, 64);
            pictureBox4.TabIndex = 0;
            pictureBox4.TabStop = false;
            pictureBox4.Click += CambiarEstadoSeleccion;
            // 
            // groupBox3
            // 
            groupBox3.BackColor = Color.White;
            groupBox3.Controls.Add(label5);
            groupBox3.Controls.Add(pictureBox5);
            groupBox3.Location = new Point(90, 418);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(404, 73);
            groupBox3.TabIndex = 6;
            groupBox3.TabStop = false;
            groupBox3.Enter += CambiarEstadoSeleccion;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.White;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Green;
            label5.Location = new Point(89, 10);
            label5.Name = "label5";
            label5.Size = new Size(293, 60);
            label5.TabIndex = 1;
            label5.Text = "Frutas\r\nRequiere riego para mantener sus flores \r\nradiantes.  26 min";
            label5.Click += CambiarEstadoSeleccion;
            // 
            // pictureBox5
            // 
            pictureBox5.BackgroundImage = Properties.Resources.button_verduras;
            pictureBox5.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox5.Location = new Point(6, 6);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(77, 64);
            pictureBox5.TabIndex = 0;
            pictureBox5.TabStop = false;
            pictureBox5.Click += CambiarEstadoSeleccion;
            // 
            // groupBox4
            // 
            groupBox4.BackColor = Color.White;
            groupBox4.Controls.Add(label6);
            groupBox4.Controls.Add(pictureBox6);
            groupBox4.Location = new Point(90, 497);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(404, 73);
            groupBox4.TabIndex = 7;
            groupBox4.TabStop = false;
            groupBox4.Enter += CambiarEstadoSeleccion;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.White;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Green;
            label6.Location = new Point(89, 10);
            label6.Name = "label6";
            label6.Size = new Size(293, 60);
            label6.TabIndex = 1;
            label6.Text = "Frutas\r\nRequiere riego para mantener sus flores \r\nradiantes.  30 min";
            label6.Enter += CambiarEstadoSeleccion;
            // 
            // pictureBox6
            // 
            pictureBox6.BackgroundImage = Properties.Resources.button_medicinales1;
            pictureBox6.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox6.Location = new Point(6, 6);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(77, 64);
            pictureBox6.TabIndex = 0;
            pictureBox6.TabStop = false;
            pictureBox6.Click += CambiarEstadoSeleccion;
            // 
            // groupBox5
            // 
            groupBox5.BackColor = Color.White;
            groupBox5.Controls.Add(label7);
            groupBox5.Controls.Add(pictureBox7);
            groupBox5.Location = new Point(90, 576);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(404, 73);
            groupBox5.TabIndex = 8;
            groupBox5.TabStop = false;
            groupBox5.Enter += CambiarEstadoSeleccion;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.White;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.Green;
            label7.Location = new Point(89, 10);
            label7.Name = "label7";
            label7.Size = new Size(293, 60);
            label7.TabIndex = 1;
            label7.Text = "Frutas\r\nRequiere riego para mantener sus flores \r\nradiantes.  1 h";
            label7.Click += CambiarEstadoSeleccion;
            // 
            // pictureBox7
            // 
            pictureBox7.BackgroundImage = Properties.Resources.Button_rosas1;
            pictureBox7.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox7.Location = new Point(6, 6);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(77, 64);
            pictureBox7.TabIndex = 0;
            pictureBox7.TabStop = false;
            pictureBox7.Click += CambiarEstadoSeleccion;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.Font = new Font("Forte", 28.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.Green;
            label8.Location = new Point(125, 27);
            label8.Name = "label8";
            label8.Size = new Size(320, 51);
            label8.TabIndex = 9;
            label8.Text = "Notificaciones";
            // 
            // Notificaciones
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.fonfonoti;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(587, 804);
            Controls.Add(label8);
            Controls.Add(groupBox5);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(groupBoxNotificacion2);
            Controls.Add(button1);
            Controls.Add(groupBoxNotificacion);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Notificaciones";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Notificaciones";
            Load += Notificaciones_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBoxNotificacion.ResumeLayout(false);
            groupBoxNotificacion.PerformLayout();
            groupBoxNotificacion2.ResumeLayout(false);
            groupBoxNotificacion2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private GroupBox groupBoxNotificacion;
        private Button button1;
        private GroupBox groupBoxNotificacion2;
        private Label label2;
        private PictureBox pictureBox2;
        private GroupBox groupBox1;
        private Label label3;
        private PictureBox pictureBox3;
        private GroupBox groupBox2;
        private Label label4;
        private PictureBox pictureBox4;
        private GroupBox groupBox3;
        private Label label5;
        private PictureBox pictureBox5;
        private GroupBox groupBox4;
        private Label label6;
        private PictureBox pictureBox6;
        private GroupBox groupBox5;
        private Label label7;
        private PictureBox pictureBox7;
        private Label label8;
    }
}
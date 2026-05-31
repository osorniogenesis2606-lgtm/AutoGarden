namespace AutoGarden
{
    partial class Sensores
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Sensores));
            lblTemperatura = new Label();
            lblHumedad = new Label();
            lblPh = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            pictureBox1 = new PictureBox();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            pictureBox2 = new PictureBox();
            lblph2 = new Label();
            lbltem2 = new Label();
            lblhum2 = new Label();
            groupBox3 = new GroupBox();
            pictureBox3 = new PictureBox();
            lblph3 = new Label();
            lbltem3 = new Label();
            lblhum3 = new Label();
            groupBox4 = new GroupBox();
            pictureBox4 = new PictureBox();
            lblph4 = new Label();
            lbltem4 = new Label();
            lblhum4 = new Label();
            groupBox5 = new GroupBox();
            pictureBox5 = new PictureBox();
            lblph5 = new Label();
            lbltem5 = new Label();
            lblhum5 = new Label();
            groupBox6 = new GroupBox();
            pictureBox6 = new PictureBox();
            lblph6 = new Label();
            lbltem6 = new Label();
            lblhum6 = new Label();
            timer2 = new System.Windows.Forms.Timer(components);
            timer3 = new System.Windows.Forms.Timer(components);
            timer4 = new System.Windows.Forms.Timer(components);
            timer5 = new System.Windows.Forms.Timer(components);
            timer6 = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            groupBox6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            SuspendLayout();
            // 
            // lblTemperatura
            // 
            lblTemperatura.AutoSize = true;
            lblTemperatura.BackColor = Color.Transparent;
            lblTemperatura.Font = new Font("Viner Hand ITC", 13.8F, FontStyle.Bold);
            lblTemperatura.ForeColor = Color.White;
            lblTemperatura.Location = new Point(-11, 11);
            lblTemperatura.Name = "lblTemperatura";
            lblTemperatura.Size = new Size(222, 37);
            lblTemperatura.TabIndex = 0;
            lblTemperatura.Text = "Temperatura: 0°C";
            // 
            // lblHumedad
            // 
            lblHumedad.AutoSize = true;
            lblHumedad.BackColor = Color.Transparent;
            lblHumedad.Font = new Font("Viner Hand ITC", 13.8F, FontStyle.Bold);
            lblHumedad.ForeColor = Color.White;
            lblHumedad.Location = new Point(0, 60);
            lblHumedad.Name = "lblHumedad";
            lblHumedad.Size = new Size(168, 37);
            lblHumedad.TabIndex = 1;
            lblHumedad.Text = "Humedad: 0%";
            lblHumedad.Click += lblHumedad_Click;
            // 
            // lblPh
            // 
            lblPh.AutoSize = true;
            lblPh.BackColor = Color.Transparent;
            lblPh.Font = new Font("Viner Hand ITC", 13.8F, FontStyle.Bold);
            lblPh.ForeColor = Color.White;
            lblPh.Location = new Point(0, 107);
            lblPh.Name = "lblPh";
            lblPh.Size = new Size(183, 37);
            lblPh.TabIndex = 2;
            lblPh.Text = "PH del suelo: 0";
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources.button_captus;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(213, 11);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(139, 133);
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.Transparent;
            groupBox1.Controls.Add(pictureBox1);
            groupBox1.Controls.Add(lblPh);
            groupBox1.Controls.Add(lblTemperatura);
            groupBox1.Controls.Add(lblHumedad);
            groupBox1.Location = new Point(94, 72);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(352, 145);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.Transparent;
            groupBox2.Controls.Add(pictureBox2);
            groupBox2.Controls.Add(lblph2);
            groupBox2.Controls.Add(lbltem2);
            groupBox2.Controls.Add(lblhum2);
            groupBox2.Location = new Point(94, 239);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(352, 145);
            groupBox2.TabIndex = 5;
            groupBox2.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.BackgroundImage = Properties.Resources.button_fruta;
            pictureBox2.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox2.Location = new Point(213, 11);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(139, 133);
            pictureBox2.TabIndex = 3;
            pictureBox2.TabStop = false;
            // 
            // lblph2
            // 
            lblph2.AutoSize = true;
            lblph2.BackColor = Color.Transparent;
            lblph2.Font = new Font("Viner Hand ITC", 13.8F, FontStyle.Bold);
            lblph2.ForeColor = Color.White;
            lblph2.Location = new Point(0, 107);
            lblph2.Name = "lblph2";
            lblph2.Size = new Size(183, 37);
            lblph2.TabIndex = 2;
            lblph2.Text = "PH del suelo: 0";
            // 
            // lbltem2
            // 
            lbltem2.AutoSize = true;
            lbltem2.BackColor = Color.Transparent;
            lbltem2.Font = new Font("Viner Hand ITC", 13.8F, FontStyle.Bold);
            lbltem2.ForeColor = Color.White;
            lbltem2.Location = new Point(-11, 11);
            lbltem2.Name = "lbltem2";
            lbltem2.Size = new Size(222, 37);
            lbltem2.TabIndex = 0;
            lbltem2.Text = "Temperatura: 0°C";
            // 
            // lblhum2
            // 
            lblhum2.AutoSize = true;
            lblhum2.BackColor = Color.Transparent;
            lblhum2.Font = new Font("Viner Hand ITC", 13.8F, FontStyle.Bold);
            lblhum2.ForeColor = Color.White;
            lblhum2.Location = new Point(0, 60);
            lblhum2.Name = "lblhum2";
            lblhum2.Size = new Size(168, 37);
            lblhum2.TabIndex = 1;
            lblhum2.Text = "Humedad: 0%";
            // 
            // groupBox3
            // 
            groupBox3.BackColor = Color.Transparent;
            groupBox3.Controls.Add(pictureBox3);
            groupBox3.Controls.Add(lblph3);
            groupBox3.Controls.Add(lbltem3);
            groupBox3.Controls.Add(lblhum3);
            groupBox3.Location = new Point(94, 415);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(352, 145);
            groupBox3.TabIndex = 6;
            groupBox3.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.BackgroundImage = Properties.Resources.button_medicinales;
            pictureBox3.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox3.Location = new Point(213, 11);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(139, 133);
            pictureBox3.TabIndex = 3;
            pictureBox3.TabStop = false;
            // 
            // lblph3
            // 
            lblph3.AutoSize = true;
            lblph3.BackColor = Color.Transparent;
            lblph3.Font = new Font("Viner Hand ITC", 13.8F, FontStyle.Bold);
            lblph3.ForeColor = Color.White;
            lblph3.Location = new Point(0, 107);
            lblph3.Name = "lblph3";
            lblph3.Size = new Size(183, 37);
            lblph3.TabIndex = 2;
            lblph3.Text = "PH del suelo: 0";
            // 
            // lbltem3
            // 
            lbltem3.AutoSize = true;
            lbltem3.BackColor = Color.Transparent;
            lbltem3.Font = new Font("Viner Hand ITC", 13.8F, FontStyle.Bold);
            lbltem3.ForeColor = Color.White;
            lbltem3.Location = new Point(-11, 11);
            lbltem3.Name = "lbltem3";
            lbltem3.Size = new Size(222, 37);
            lbltem3.TabIndex = 0;
            lbltem3.Text = "Temperatura: 0°C";
            // 
            // lblhum3
            // 
            lblhum3.AutoSize = true;
            lblhum3.BackColor = Color.Transparent;
            lblhum3.Font = new Font("Viner Hand ITC", 13.8F, FontStyle.Bold);
            lblhum3.ForeColor = Color.White;
            lblhum3.Location = new Point(0, 60);
            lblhum3.Name = "lblhum3";
            lblhum3.Size = new Size(168, 37);
            lblhum3.TabIndex = 1;
            lblhum3.Text = "Humedad: 0%";
            // 
            // groupBox4
            // 
            groupBox4.BackColor = Color.Transparent;
            groupBox4.Controls.Add(pictureBox4);
            groupBox4.Controls.Add(lblph4);
            groupBox4.Controls.Add(lbltem4);
            groupBox4.Controls.Add(lblhum4);
            groupBox4.Location = new Point(479, 72);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(352, 145);
            groupBox4.TabIndex = 7;
            groupBox4.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.BackgroundImage = Properties.Resources.button_palmas;
            pictureBox4.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox4.Location = new Point(213, 11);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(139, 133);
            pictureBox4.TabIndex = 3;
            pictureBox4.TabStop = false;
            // 
            // lblph4
            // 
            lblph4.AutoSize = true;
            lblph4.BackColor = Color.Transparent;
            lblph4.Font = new Font("Viner Hand ITC", 13.8F, FontStyle.Bold);
            lblph4.ForeColor = Color.White;
            lblph4.Location = new Point(0, 107);
            lblph4.Name = "lblph4";
            lblph4.Size = new Size(183, 37);
            lblph4.TabIndex = 2;
            lblph4.Text = "PH del suelo: 0";
            // 
            // lbltem4
            // 
            lbltem4.AutoSize = true;
            lbltem4.BackColor = Color.Transparent;
            lbltem4.Font = new Font("Viner Hand ITC", 13.8F, FontStyle.Bold);
            lbltem4.ForeColor = Color.White;
            lbltem4.Location = new Point(-11, 11);
            lbltem4.Name = "lbltem4";
            lbltem4.Size = new Size(222, 37);
            lbltem4.TabIndex = 0;
            lbltem4.Text = "Temperatura: 0°C";
            // 
            // lblhum4
            // 
            lblhum4.AutoSize = true;
            lblhum4.BackColor = Color.Transparent;
            lblhum4.Font = new Font("Viner Hand ITC", 13.8F, FontStyle.Bold);
            lblhum4.ForeColor = Color.White;
            lblhum4.Location = new Point(0, 60);
            lblhum4.Name = "lblhum4";
            lblhum4.Size = new Size(168, 37);
            lblhum4.TabIndex = 1;
            lblhum4.Text = "Humedad: 0%";
            // 
            // groupBox5
            // 
            groupBox5.BackColor = Color.Transparent;
            groupBox5.Controls.Add(pictureBox5);
            groupBox5.Controls.Add(lblph5);
            groupBox5.Controls.Add(lbltem5);
            groupBox5.Controls.Add(lblhum5);
            groupBox5.Location = new Point(479, 238);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(352, 145);
            groupBox5.TabIndex = 8;
            groupBox5.TabStop = false;
            // 
            // pictureBox5
            // 
            pictureBox5.BackgroundImage = Properties.Resources.Button_rosas;
            pictureBox5.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox5.Location = new Point(213, 11);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(139, 133);
            pictureBox5.TabIndex = 3;
            pictureBox5.TabStop = false;
            // 
            // lblph5
            // 
            lblph5.AutoSize = true;
            lblph5.BackColor = Color.Transparent;
            lblph5.Font = new Font("Viner Hand ITC", 13.8F, FontStyle.Bold);
            lblph5.ForeColor = Color.White;
            lblph5.Location = new Point(0, 107);
            lblph5.Name = "lblph5";
            lblph5.Size = new Size(183, 37);
            lblph5.TabIndex = 2;
            lblph5.Text = "PH del suelo: 0";
            // 
            // lbltem5
            // 
            lbltem5.AutoSize = true;
            lbltem5.BackColor = Color.Transparent;
            lbltem5.Font = new Font("Viner Hand ITC", 13.8F, FontStyle.Bold);
            lbltem5.ForeColor = Color.White;
            lbltem5.Location = new Point(-11, 11);
            lbltem5.Name = "lbltem5";
            lbltem5.Size = new Size(222, 37);
            lbltem5.TabIndex = 0;
            lbltem5.Text = "Temperatura: 0°C";
            // 
            // lblhum5
            // 
            lblhum5.AutoSize = true;
            lblhum5.BackColor = Color.Transparent;
            lblhum5.Font = new Font("Viner Hand ITC", 13.8F, FontStyle.Bold);
            lblhum5.ForeColor = Color.White;
            lblhum5.Location = new Point(0, 60);
            lblhum5.Name = "lblhum5";
            lblhum5.Size = new Size(168, 37);
            lblhum5.TabIndex = 1;
            lblhum5.Text = "Humedad: 0%";
            // 
            // groupBox6
            // 
            groupBox6.BackColor = Color.Transparent;
            groupBox6.Controls.Add(pictureBox6);
            groupBox6.Controls.Add(lblph6);
            groupBox6.Controls.Add(lbltem6);
            groupBox6.Controls.Add(lblhum6);
            groupBox6.Location = new Point(479, 415);
            groupBox6.Name = "groupBox6";
            groupBox6.Size = new Size(352, 145);
            groupBox6.TabIndex = 9;
            groupBox6.TabStop = false;
            // 
            // pictureBox6
            // 
            pictureBox6.BackgroundImage = Properties.Resources.button_verduras;
            pictureBox6.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox6.Location = new Point(213, 11);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(139, 133);
            pictureBox6.TabIndex = 3;
            pictureBox6.TabStop = false;
            // 
            // lblph6
            // 
            lblph6.AutoSize = true;
            lblph6.BackColor = Color.Transparent;
            lblph6.Font = new Font("Viner Hand ITC", 13.8F, FontStyle.Bold);
            lblph6.ForeColor = Color.White;
            lblph6.Location = new Point(0, 107);
            lblph6.Name = "lblph6";
            lblph6.Size = new Size(183, 37);
            lblph6.TabIndex = 2;
            lblph6.Text = "PH del suelo: 0";
            // 
            // lbltem6
            // 
            lbltem6.AutoSize = true;
            lbltem6.BackColor = Color.Transparent;
            lbltem6.Font = new Font("Viner Hand ITC", 13.8F, FontStyle.Bold);
            lbltem6.ForeColor = Color.White;
            lbltem6.Location = new Point(-11, 11);
            lbltem6.Name = "lbltem6";
            lbltem6.Size = new Size(222, 37);
            lbltem6.TabIndex = 0;
            lbltem6.Text = "Temperatura: 0°C";
            // 
            // lblhum6
            // 
            lblhum6.AutoSize = true;
            lblhum6.BackColor = Color.Transparent;
            lblhum6.Font = new Font("Viner Hand ITC", 13.8F, FontStyle.Bold);
            lblhum6.ForeColor = Color.White;
            lblhum6.Location = new Point(0, 60);
            lblhum6.Name = "lblhum6";
            lblhum6.Size = new Size(168, 37);
            lblhum6.TabIndex = 1;
            lblhum6.Text = "Humedad: 0%";
            // 
            // timer2
            // 
            timer2.Enabled = true;
            timer2.Interval = 1000;
            timer2.Tick += timer2_Tick;
            // 
            // timer3
            // 
            timer3.Enabled = true;
            timer3.Interval = 1000;
            timer3.Tick += timer3_Tick;
            // 
            // timer4
            // 
            timer4.Enabled = true;
            timer4.Interval = 1000;
            timer4.Tick += timer4_Tick;
            // 
            // timer5
            // 
            timer5.Enabled = true;
            timer5.Interval = 1000;
            timer5.Tick += timer5_Tick;
            // 
            // timer6
            // 
            timer6.Enabled = true;
            timer6.Interval = 1000;
            timer6.Tick += timer6_Tick;
            // 
            // Sensores
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.ph_y_humedad_sensores;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(925, 628);
            Controls.Add(groupBox6);
            Controls.Add(groupBox5);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Sensores";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sensores Autogarden";
            Load += Sensores_Load;
            Click += timer1_Tick;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            groupBox6.ResumeLayout(false);
            groupBox6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTemperatura;
        private Label lblHumedad;
        private Label lblPh;
        private System.Windows.Forms.Timer timer1;
        private PictureBox pictureBox1;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private PictureBox pictureBox2;
        private Label lblph2;
        private Label lbltem2;
        private Label lblhum2;
        private GroupBox groupBox3;
        private PictureBox pictureBox3;
        private Label lblph3;
        private Label lbltem3;
        private Label lblhum3;
        private GroupBox groupBox4;
        private PictureBox pictureBox4;
        private Label lblph4;
        private Label lbltem4;
        private Label lblhum4;
        private GroupBox groupBox5;
        private PictureBox pictureBox5;
        private Label lblph5;
        private Label lbltem5;
        private Label lblhum5;
        private GroupBox groupBox6;
        private PictureBox pictureBox6;
        private Label lblph6;
        private Label lbltem6;
        private Label lblhum6;
        private System.Windows.Forms.Timer timer2;
        private System.Windows.Forms.Timer timer3;
        private System.Windows.Forms.Timer timer4;
        private System.Windows.Forms.Timer timer5;
        private System.Windows.Forms.Timer timer6;
    }
}
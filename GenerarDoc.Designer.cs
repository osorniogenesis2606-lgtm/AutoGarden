namespace AutoGarden
{
    partial class GenerarDoc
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GenerarDoc));
            btnGenerarDoc = new Button();
            btnAbrir = new Button();
            SuspendLayout();
            // 
            // btnGenerarDoc
            // 
            btnGenerarDoc.BackColor = Color.Green;
            btnGenerarDoc.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnGenerarDoc.ForeColor = Color.Pink;
            btnGenerarDoc.Location = new Point(93, 274);
            btnGenerarDoc.Name = "btnGenerarDoc";
            btnGenerarDoc.Size = new Size(140, 69);
            btnGenerarDoc.TabIndex = 0;
            btnGenerarDoc.Text = "Generar Documento";
            btnGenerarDoc.UseVisualStyleBackColor = false;
            btnGenerarDoc.Click += btnGenerarDoc_Click;
            // 
            // btnAbrir
            // 
            btnAbrir.BackColor = Color.Green;
            btnAbrir.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnAbrir.ForeColor = Color.Pink;
            btnAbrir.Location = new Point(257, 274);
            btnAbrir.Name = "btnAbrir";
            btnAbrir.Size = new Size(139, 69);
            btnAbrir.TabIndex = 1;
            btnAbrir.Text = "Abrir Documento";
            btnAbrir.UseVisualStyleBackColor = false;
            btnAbrir.Click += btnAbrir_Click;
            // 
            // GenerarDoc
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.generar_documento;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(511, 504);
            Controls.Add(btnAbrir);
            Controls.Add(btnGenerarDoc);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "GenerarDoc";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Generar Documento";
            Load += GenerarDoc_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button btnGenerarDoc;
        private Button btnAbrir;
    }
}
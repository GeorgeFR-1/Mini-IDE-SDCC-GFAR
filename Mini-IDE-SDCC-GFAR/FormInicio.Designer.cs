namespace Mini_IDE_SDCC_GFAR
{
    partial class FormInicio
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormInicio));
            lblTitulo = new Label();
            lblEmpresa = new Label();
            lblVersion = new Label();
            pictureBox1 = new PictureBox();
            timer1 = new System.Windows.Forms.Timer(components);
            lblSubTitulo = new Label();
            pnlFondo = new Panel();
            pnlProgreso = new Panel();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            pnlFondo.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = Color.FromArgb(28, 28, 32);
            lblTitulo.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.FromArgb(243, 244, 246);
            lblTitulo.Location = new Point(204, 33);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(96, 38);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "label1";
            // 
            // lblEmpresa
            // 
            lblEmpresa.AutoSize = true;
            lblEmpresa.BackColor = Color.FromArgb(28, 28, 32);
            lblEmpresa.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmpresa.ForeColor = Color.FromArgb(160, 160, 170);
            lblEmpresa.Location = new Point(29, 210);
            lblEmpresa.Name = "lblEmpresa";
            lblEmpresa.Size = new Size(66, 28);
            lblEmpresa.TabIndex = 1;
            lblEmpresa.Text = "label2";
            // 
            // lblVersion
            // 
            lblVersion.AutoSize = true;
            lblVersion.BackColor = Color.FromArgb(28, 28, 32);
            lblVersion.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblVersion.ForeColor = Color.FromArgb(160, 160, 170);
            lblVersion.Location = new Point(414, 213);
            lblVersion.Name = "lblVersion";
            lblVersion.Size = new Size(62, 25);
            lblVersion.TabIndex = 2;
            lblVersion.Text = "label3";
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(29, 33);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(169, 161);
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 50;
            timer1.Tick += timer1_Tick;
            // 
            // lblSubTitulo
            // 
            lblSubTitulo.AutoSize = true;
            lblSubTitulo.BackColor = Color.FromArgb(28, 28, 32);
            lblSubTitulo.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSubTitulo.ForeColor = Color.FromArgb(160, 160, 170);
            lblSubTitulo.Location = new Point(204, 71);
            lblSubTitulo.Name = "lblSubTitulo";
            lblSubTitulo.Size = new Size(62, 25);
            lblSubTitulo.TabIndex = 5;
            lblSubTitulo.Text = "label3";
            // 
            // pnlFondo
            // 
            pnlFondo.BackColor = Color.FromArgb(50, 50, 56);
            pnlFondo.Controls.Add(pnlProgreso);
            pnlFondo.Dock = DockStyle.Bottom;
            pnlFondo.Location = new Point(0, 280);
            pnlFondo.Name = "pnlFondo";
            pnlFondo.Size = new Size(551, 6);
            pnlFondo.TabIndex = 6;
            // 
            // pnlProgreso
            // 
            pnlProgreso.BackColor = Color.FromArgb(225, 29, 72);
            pnlProgreso.Dock = DockStyle.Left;
            pnlProgreso.Location = new Point(0, 0);
            pnlProgreso.Name = "pnlProgreso";
            pnlProgreso.Size = new Size(551, 6);
            pnlProgreso.TabIndex = 0;
            // 
            // FormInicio
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(28, 28, 32);
            ClientSize = new Size(551, 286);
            Controls.Add(pnlFondo);
            Controls.Add(lblSubTitulo);
            Controls.Add(pictureBox1);
            Controls.Add(lblVersion);
            Controls.Add(lblEmpresa);
            Controls.Add(lblTitulo);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormInicio";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormInicio";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            pnlFondo.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblEmpresa;
        private Label label2;
        private Label lblVersion;
        private PictureBox pictureBox1;
        private System.Windows.Forms.Timer timer1;
        private Label lblSubTitulo;
        private Panel pnlFondo;
        private Panel pnlProgreso;
    }
}
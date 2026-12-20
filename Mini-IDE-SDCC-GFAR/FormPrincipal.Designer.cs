namespace Mini_IDE_SDCC_GFAR
{
    partial class FormPrincipal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPrincipal));
            statusStrip1 = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            toolStripProgressBar1 = new ToolStripProgressBar();
            panelHeard = new Panel();
            tabContControl = new TabControl();
            tabPage1 = new TabPage();
            button7 = new Button();
            button6 = new Button();
            button1 = new Button();
            tabPage2 = new TabPage();
            btnAnalizarAFD = new Button();
            button5 = new Button();
            cmbFrequency = new ComboBox();
            cmbMCU = new ComboBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            button2 = new Button();
            tabPage3 = new TabPage();
            button4 = new Button();
            button3 = new Button();
            tabPageConfig = new TabPage();
            btnConfiguracion = new Button();
            menuStrip1 = new MenuStrip();
            archivoToolStripMenuItem = new ToolStripMenuItem();
            panel1 = new Panel();
            txtConsola = new TextBox();
            splitterConsola = new Splitter();
            statusStrip1.SuspendLayout();
            panelHeard.SuspendLayout();
            tabContControl.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            tabPage3.SuspendLayout();
            tabPageConfig.SuspendLayout();
            menuStrip1.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1, toolStripProgressBar1 });
            statusStrip1.Location = new Point(0, 473);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(800, 26);
            statusStrip1.TabIndex = 1;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(138, 20);
            toolStripStatusLabel1.Text = "SDCC: No Instalado";
            // 
            // toolStripProgressBar1
            // 
            toolStripProgressBar1.Name = "toolStripProgressBar1";
            toolStripProgressBar1.Size = new Size(100, 18);
            // 
            // panelHeard
            // 
            panelHeard.Controls.Add(tabContControl);
            panelHeard.Dock = DockStyle.Top;
            panelHeard.Location = new Point(0, 28);
            panelHeard.Name = "panelHeard";
            panelHeard.Size = new Size(800, 90);
            panelHeard.TabIndex = 2;
            // 
            // tabContControl
            // 
            tabContControl.Controls.Add(tabPage1);
            tabContControl.Controls.Add(tabPage2);
            tabContControl.Controls.Add(tabPage3);
            tabContControl.Controls.Add(tabPageConfig);
            tabContControl.Dock = DockStyle.Fill;
            tabContControl.Location = new Point(0, 0);
            tabContControl.Name = "tabContControl";
            tabContControl.SelectedIndex = 0;
            tabContControl.Size = new Size(800, 90);
            tabContControl.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.FromArgb(243, 244, 246);
            tabPage1.Controls.Add(button7);
            tabPage1.Controls.Add(button6);
            tabPage1.Controls.Add(button1);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(792, 57);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Editor";
            // 
            // button7
            // 
            button7.BackgroundImage = (Image)resources.GetObject("button7.BackgroundImage");
            button7.BackgroundImageLayout = ImageLayout.Stretch;
            button7.FlatAppearance.BorderSize = 0;
            button7.FlatStyle = FlatStyle.Flat;
            button7.Location = new Point(76, 6);
            button7.Name = "button7";
            button7.Size = new Size(40, 40);
            button7.TabIndex = 2;
            button7.TextAlign = ContentAlignment.BottomCenter;
            button7.UseVisualStyleBackColor = true;
            button7.Click += button7_Click;
            // 
            // button6
            // 
            button6.BackgroundImage = (Image)resources.GetObject("button6.BackgroundImage");
            button6.BackgroundImageLayout = ImageLayout.Stretch;
            button6.FlatAppearance.BorderSize = 0;
            button6.FlatStyle = FlatStyle.Flat;
            button6.Location = new Point(144, 6);
            button6.Name = "button6";
            button6.Size = new Size(40, 40);
            button6.TabIndex = 1;
            button6.TextAlign = ContentAlignment.BottomCenter;
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // button1
            // 
            button1.BackgroundImage = (Image)resources.GetObject("button1.BackgroundImage");
            button1.BackgroundImageLayout = ImageLayout.Stretch;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Location = new Point(8, 6);
            button1.Name = "button1";
            button1.Size = new Size(40, 40);
            button1.TabIndex = 0;
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click_1;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(btnAnalizarAFD);
            tabPage2.Controls.Add(button5);
            tabPage2.Controls.Add(cmbFrequency);
            tabPage2.Controls.Add(cmbMCU);
            tabPage2.Controls.Add(label3);
            tabPage2.Controls.Add(label2);
            tabPage2.Controls.Add(label1);
            tabPage2.Controls.Add(button2);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(792, 57);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Compilador";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // btnAnalizarAFD
            // 
            btnAnalizarAFD.Location = new Point(468, 16);
            btnAnalizarAFD.Name = "btnAnalizarAFD";
            btnAnalizarAFD.Size = new Size(94, 29);
            btnAnalizarAFD.TabIndex = 7;
            btnAnalizarAFD.Text = "Analizar AFD";
            btnAnalizarAFD.UseVisualStyleBackColor = true;
            btnAnalizarAFD.Click += btnAnalizarAFD_Click;
            // 
            // button5
            // 
            button5.Location = new Point(368, 16);
            button5.Name = "button5";
            button5.Size = new Size(94, 29);
            button5.TabIndex = 6;
            button5.Text = "Verificar";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click_1;
            // 
            // cmbFrequency
            // 
            cmbFrequency.Font = new Font("Segoe UI", 8F);
            cmbFrequency.FormattingEnabled = true;
            cmbFrequency.Location = new Point(165, 25);
            cmbFrequency.Name = "cmbFrequency";
            cmbFrequency.Size = new Size(151, 25);
            cmbFrequency.TabIndex = 5;
            // 
            // cmbMCU
            // 
            cmbMCU.Font = new Font("Segoe UI", 8F);
            cmbMCU.FormattingEnabled = true;
            cmbMCU.Location = new Point(8, 25);
            cmbMCU.Name = "cmbMCU";
            cmbMCU.Size = new Size(151, 25);
            cmbMCU.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 7F);
            label3.Location = new Point(218, 10);
            label3.Name = "label3";
            label3.Size = new Size(64, 15);
            label3.TabIndex = 3;
            label3.Text = "Frecuencia";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 7F);
            label2.Location = new Point(32, 10);
            label2.Name = "label2";
            label2.Size = new Size(100, 15);
            label2.TabIndex = 2;
            label2.Text = "Microcontrolador";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(84, 11);
            label1.Name = "label1";
            label1.Size = new Size(0, 20);
            label1.TabIndex = 1;
            // 
            // button2
            // 
            button2.BackgroundImage = (Image)resources.GetObject("button2.BackgroundImage");
            button2.BackgroundImageLayout = ImageLayout.Stretch;
            button2.Location = new Point(322, 10);
            button2.Name = "button2";
            button2.Size = new Size(40, 40);
            button2.TabIndex = 0;
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click_1;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(button4);
            tabPage3.Controls.Add(button3);
            tabPage3.Location = new Point(4, 29);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(792, 57);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Programar PIC";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            button4.BackgroundImage = (Image)resources.GetObject("button4.BackgroundImage");
            button4.BackgroundImageLayout = ImageLayout.Stretch;
            button4.Location = new Point(52, 9);
            button4.Name = "button4";
            button4.Size = new Size(40, 40);
            button4.TabIndex = 1;
            button4.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.BackgroundImage = (Image)resources.GetObject("button3.BackgroundImage");
            button3.BackgroundImageLayout = ImageLayout.Stretch;
            button3.Location = new Point(6, 9);
            button3.Name = "button3";
            button3.Size = new Size(40, 40);
            button3.TabIndex = 0;
            button3.UseVisualStyleBackColor = true;
            // 
            // tabPageConfig
            // 
            tabPageConfig.Controls.Add(btnConfiguracion);
            tabPageConfig.Location = new Point(4, 29);
            tabPageConfig.Name = "tabPageConfig";
            tabPageConfig.Padding = new Padding(3);
            tabPageConfig.Size = new Size(792, 57);
            tabPageConfig.TabIndex = 3;
            tabPageConfig.Text = "Configuracion";
            tabPageConfig.UseVisualStyleBackColor = true;
            // 
            // btnConfiguracion
            // 
            btnConfiguracion.Location = new Point(8, 6);
            btnConfiguracion.Name = "btnConfiguracion";
            btnConfiguracion.Size = new Size(171, 37);
            btnConfiguracion.TabIndex = 0;
            btnConfiguracion.Text = "Abrir Configuración";
            btnConfiguracion.UseVisualStyleBackColor = true;
            btnConfiguracion.Click += btnConfiguracion_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { archivoToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "Archivo";
            // 
            // archivoToolStripMenuItem
            // 
            archivoToolStripMenuItem.BackColor = Color.FromArgb(243, 244, 246);
            archivoToolStripMenuItem.Name = "archivoToolStripMenuItem";
            archivoToolStripMenuItem.Size = new Size(73, 24);
            archivoToolStripMenuItem.Text = "Archivo";
            // 
            // panel1
            // 
            panel1.Controls.Add(txtConsola);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 348);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 125);
            panel1.TabIndex = 4;
            // 
            // txtConsola
            // 
            txtConsola.BackColor = SystemColors.MenuText;
            txtConsola.Dock = DockStyle.Fill;
            txtConsola.Location = new Point(0, 0);
            txtConsola.Multiline = true;
            txtConsola.Name = "txtConsola";
            txtConsola.Size = new Size(800, 125);
            txtConsola.TabIndex = 0;
            // 
            // splitterConsola
            // 
            splitterConsola.BackColor = Color.FromArgb(225, 29, 72);
            splitterConsola.Cursor = Cursors.HSplit;
            splitterConsola.Dock = DockStyle.Bottom;
            splitterConsola.Location = new Point(0, 343);
            splitterConsola.MinExtra = 150;
            splitterConsola.MinSize = 60;
            splitterConsola.Name = "splitterConsola";
            splitterConsola.Size = new Size(800, 5);
            splitterConsola.TabIndex = 6;
            splitterConsola.TabStop = false;
            // 
            // FormPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 499);
            Controls.Add(splitterConsola);
            Controls.Add(panel1);
            Controls.Add(panelHeard);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "FormPrincipal";
            Text = "Form1";
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            panelHeard.ResumeLayout(false);
            tabContControl.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            tabPage3.ResumeLayout(false);
            tabPageConfig.ResumeLayout(false);
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private StatusStrip statusStrip1;
        private Panel panelHeard;
        private TabControl tabContControl;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private Button button1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem archivoToolStripMenuItem;
        private Button button2;
        private Button button3;
        private Button button4;
        private Label label1;
        private Label label3;
        private Label label2;
        private ComboBox cmbFrequency;
        private ComboBox cmbMCU;
        private Button button5;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private ToolStripProgressBar toolStripProgressBar1;
        private Button button7;
        private Button button6;
        private Panel panel1;
        private TextBox txtConsola;
        private TabPage tabPageConfig;
        private Button btnConfiguracion;
        private Button btnAnalizarAFD;
        private Splitter splitterConsola;
    }
}

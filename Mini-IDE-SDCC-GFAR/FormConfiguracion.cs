using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mini_IDE_SDCC_GFAR
{
    public partial class FormConfiguracion : Form
    {
        private readonly ClassConfig _config;

        // Paleta Oscuro + Rojo Carmesí
        private readonly Color bgBase = Color.FromArgb(24, 24, 27);
        private readonly Color bgControl = Color.FromArgb(37, 37, 42);
        private readonly Color acentoRojo = Color.FromArgb(225, 29, 72);
        private readonly Color textoClaro = Color.FromArgb(243, 244, 246);
        private readonly Color textoGris = Color.FromArgb(160, 160, 170);

        private ComboBox cmbCompilador;
        private ComboBox cmbMcuDefecto;
        private NumericUpDown numTamanoFuente;
        private CheckBox chkMostrarConsola;
        private CheckBox chkAutoOcultarConsola;
        private CheckBox chkAutoGrabar;
        private TextBox txtRutaSDCC;
        private TextBox txtRutaXC8;
        private Button btnGuardar;
        private Button btnCancelar;

        public FormConfiguracion(ClassConfig config)
        {
            InitializeComponent();
            _config = config;
            ConstruirInterfaz();
            CargarDatos();
        }

        private void ConstruirInterfaz()
        {
            this.Text = "Configuración - Mini IDE SDCC";
            this.Size = new Size(520, 440);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = bgBase;
            this.ForeColor = textoClaro;

            int y = 20;

            // --- Compilador activo ---
            AgregarLabel("Compilador activo:", 20, y);
            cmbCompilador = new ComboBox
            {
                Location = new Point(220, y - 3),
                Width = 250,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = bgControl,
                ForeColor = textoClaro,
                FlatStyle = FlatStyle.Flat
            };
            cmbCompilador.Items.AddRange(new object[] { "SDCC", "XC8" });
            this.Controls.Add(cmbCompilador);
            y += 40;

            // --- Ruta SDCC ---
            AgregarLabel("Ruta SDCC:", 20, y);
            txtRutaSDCC = AgregarTextBox(220, y - 3, 250);
            y += 38;

            // --- Ruta XC8 ---
            AgregarLabel("Ruta XC8:", 20, y);
            txtRutaXC8 = AgregarTextBox(220, y - 3, 250);
            y += 40;

            // --- Microcontrolador por defecto ---
            AgregarLabel("MCU por defecto:", 20, y);
            cmbMcuDefecto = new ComboBox
            {
                Location = new Point(220, y - 3),
                Width = 250,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = bgControl,
                ForeColor = textoClaro,
                FlatStyle = FlatStyle.Flat
            };
            cmbMcuDefecto.Items.AddRange(new object[] { "PIC18F2550", "PIC18F4550", "PIC16F877A", "PIC18F4520" });
            this.Controls.Add(cmbMcuDefecto);
            y += 40;

            // --- Tamaño de fuente del editor ---
            AgregarLabel("Tamaño fuente editor:", 20, y);
            numTamanoFuente = new NumericUpDown
            {
                Location = new Point(220, y - 3),
                Width = 80,
                Minimum = 8,
                Maximum = 24,
                DecimalPlaces = 1,
                Increment = 0.5M,
                BackColor = bgControl,
                ForeColor = textoClaro
            };
            this.Controls.Add(numTamanoFuente);
            y += 42;

            // --- CheckBoxes ---
            chkMostrarConsola = AgregarCheckBox("Mostrar consola al iniciar", 20, y);
            y += 30;
            chkAutoOcultarConsola = AgregarCheckBox("Auto-ocultar consola tras compilar", 20, y);
            y += 30;
            chkAutoGrabar = AgregarCheckBox("Auto-grabar PIC al compilar", 20, y);
            y += 50;

            // --- Botones Guardar / Cancelar ---
            btnGuardar = new Button
            {
                Text = "Guardar",
                Location = new Point(250, y),
                Size = new Size(105, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = acentoRojo,
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Click += BtnGuardar_Click;
            this.Controls.Add(btnGuardar);

            btnCancelar = new Button
            {
                Text = "Cancelar",
                Location = new Point(365, y),
                Size = new Size(105, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = bgControl,
                ForeColor = textoClaro,
                Cursor = Cursors.Hand
            };
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Click += (s, e) => this.Close();
            this.Controls.Add(btnCancelar);
        }

        private Label AgregarLabel(string texto, int x, int y)
        {
            Label lbl = new Label
            {
                Text = texto,
                Location = new Point(x, y),
                AutoSize = true,
                ForeColor = textoGris
            };
            this.Controls.Add(lbl);
            return lbl;
        }

        private TextBox AgregarTextBox(int x, int y, int width)
        {
            TextBox txt = new TextBox
            {
                Location = new Point(x, y),
                Width = width,
                BackColor = bgControl,
                ForeColor = textoClaro,
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(txt);
            return txt;
        }

        private CheckBox AgregarCheckBox(string texto, int x, int y)
        {
            CheckBox chk = new CheckBox
            {
                Text = texto,
                Location = new Point(x, y),
                AutoSize = true,
                ForeColor = textoClaro
            };
            this.Controls.Add(chk);
            return chk;
        }

        private void CargarDatos()
        {
            cmbCompilador.SelectedItem = _config.CompiladorActivo;
            if (cmbCompilador.SelectedIndex < 0) cmbCompilador.SelectedIndex = 0;

            txtRutaSDCC.Text = _config.SDCC_Ruta;
            txtRutaXC8.Text = _config.XC8_Ruta;

            cmbMcuDefecto.SelectedItem = _config.MicrocontroladorDefecto;
            if (cmbMcuDefecto.SelectedIndex < 0) cmbMcuDefecto.SelectedIndex = 0;

            decimal fuente = (decimal)_config.TamanoFuenteEditor;
            if (fuente < numTamanoFuente.Minimum) fuente = numTamanoFuente.Minimum;
            if (fuente > numTamanoFuente.Maximum) fuente = numTamanoFuente.Maximum;
            numTamanoFuente.Value = fuente;

            chkMostrarConsola.Checked = _config.MostrarConsolaAlIniciar;
            chkAutoOcultarConsola.Checked = _config.AutoOcultarConsolaTrasCompilar;
            chkAutoGrabar.Checked = _config.AutoGrabarAlCompilar;
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            _config.CompiladorActivo = cmbCompilador.SelectedItem?.ToString() ?? "SDCC";
            _config.SDCC_Ruta = txtRutaSDCC.Text.Trim();
            _config.XC8_Ruta = txtRutaXC8.Text.Trim();
            _config.MicrocontroladorDefecto = cmbMcuDefecto.SelectedItem?.ToString() ?? "PIC18F2550";
            _config.TamanoFuenteEditor = (float)numTamanoFuente.Value;
            _config.MostrarConsolaAlIniciar = chkMostrarConsola.Checked;
            _config.AutoOcultarConsolaTrasCompilar = chkAutoOcultarConsola.Checked;
            _config.AutoGrabarAlCompilar = chkAutoGrabar.Checked;

            _config.Guardar();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}

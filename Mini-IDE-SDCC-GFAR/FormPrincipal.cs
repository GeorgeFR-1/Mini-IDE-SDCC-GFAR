namespace Mini_IDE_SDCC_GFAR
{
    public partial class FormPrincipal : Form
    {
        private readonly CompilerService _compiler = new CompilerService();
        private ClassConfig _config = new ClassConfig();
        public FormPrincipal()
        {
            InitializeComponent();
            _config.Cargar();
            AplicarTemaOscuro();
            ConfigurarControlesIniciales();
            AplicarConfiguracion();



            _ = CheckSystemDependencies(preguntarInstalarXc8: false);
            // autor
            this.Text = "Mini IDE SDCC - UNAJ - 2026 - Autor: George Fernando Aliaga Ramos";
        }


        // =====================================================================
        // CONFIGURACION INICIAL Y ESTADO DE DEPENDENCIAS
        // =====================================================================

        /// <summary>
        /// Inicializa los selectores de MCU/frecuencia, la consola y la barra de progreso.
        /// </summary>
        private void ConfigurarControlesIniciales()
        {
            // Paleta base: Oscuro + Rojo Carmesí
            Color bgControl = Color.FromArgb(37, 37, 42);     // #25252A
            Color bgConsola = Color.FromArgb(18, 18, 20);     // #121214
            Color textoPrincipal = Color.FromArgb(243, 244, 246); // #F3F4F6
            Color textoConsola = Color.FromArgb(78, 201, 176);    // #4EC9B0 (verde agua suave, o usa #3FB950 si prefieres verde)

            // ComboBox Frecuencia
            cmbFrequency.Items.Clear();
            cmbFrequency.Items.AddRange(new object[] { "4 MHz", "8 MHz", "16 MHz", "20 MHz" });
            if (cmbFrequency.Items.Count > 0)
                cmbFrequency.SelectedIndex = 2;
            cmbFrequency.BackColor = bgControl;
            cmbFrequency.ForeColor = textoPrincipal;
            cmbFrequency.FlatStyle = FlatStyle.Flat;

            // ComboBox MCU
            cmbMCU.Items.Clear();
            cmbMCU.Items.AddRange(new object[] { "18f2550", "18f4550", "16f877a", "18f4520" });
            if (cmbMCU.Items.Count > 0)
                cmbMCU.SelectedIndex = 0;
            cmbMCU.BackColor = bgControl;
            cmbMCU.ForeColor = textoPrincipal;
            cmbMCU.FlatStyle = FlatStyle.Flat;

            // Consola de salida
            txtConsola.Multiline = true;
            txtConsola.ReadOnly = true;
            txtConsola.ScrollBars = ScrollBars.Vertical;
            txtConsola.BorderStyle = BorderStyle.None;
            txtConsola.Location = new Point(10, 55);
            txtConsola.Size = new Size(910, 135);
            txtConsola.BackColor = bgConsola;
            txtConsola.ForeColor = textoConsola;
            txtConsola.Font = new Font("Consolas", 9.5f);

            if (toolStripProgressBar1 != null)
                toolStripProgressBar1.Visible = false;
        }

        /// <summary>
        /// Muestra la barra de progreso en modo marquesina durante operaciones en segundo plano.
        /// </summary>
        private void IniciarProgreso()
        {
            if (toolStripProgressBar1 != null)
            {
                toolStripProgressBar1.Style = ProgressBarStyle.Marquee;
                toolStripProgressBar1.MarqueeAnimationSpeed = 30;
                toolStripProgressBar1.Visible = true;
            }
        }

        /// <summary>
        /// Restablece y oculta la barra de progreso al finalizar una operación.
        /// </summary>
        private void DetenerProgreso()
        {
            if (toolStripProgressBar1 != null)
            {
                toolStripProgressBar1.Style = ProgressBarStyle.Blocks;
                toolStripProgressBar1.Value = 0;
                toolStripProgressBar1.Visible = false;
            }
        }

        /// <summary>
        /// Verifica en segundo plano SDCC, GCC, XC8 y prepara el paquete DFP
        /// necesario para compilar hacia .hex con Microchip XC8.
        /// </summary>
        private async Task CheckSystemDependencies(bool preguntarInstalarXc8 = false)
        {
            IniciarProgreso();

            try
            {
                string mcuActual = cmbMCU?.SelectedItem?.ToString() ?? "18f2550";

                // 1. Check SDCC
                bool sdccInstalled = await Task.Run(() => DependencyManager.CheckSdcc());
                if (sdccInstalled)
                {
                    toolStripStatusLabel1.Text = "Estado SDCC: Instalado";
                    toolStripStatusLabel1.ForeColor = Color.White;
                    button5.Enabled = false;
                    button5.Text = "SDCC OK";
                    MostrarResultadoCompilacion("[OK - SDCC] Compilador SDCC disponible.");
                }
                else
                {
                    toolStripStatusLabel1.Text = "Estado SDCC: No detectado";
                    toolStripStatusLabel1.ForeColor = Color.White;
                    button5.Enabled = true;
                    button5.Text = "Instalar SDCC";
                    MostrarResultadoCompilacion("[AVISO - SDCC] SDCC no detectado.");
                }

                // 2. Check GCC
                //string gccEstado = await Task.Run(() => DependencyManager.DiagnoseGcc());
                //MostrarResultadoCompilacion(gccEstado);

                // 3. Check XC8
                string xc8Path = await Task.Run(() => DependencyManager.FindXc8Executable());
                if (!string.IsNullOrWhiteSpace(xc8Path))
                {
                    MostrarResultadoCompilacion($"[OK - DISCO] Microchip XC8 detectado en:\r\n{xc8Path}");
                }
                else
                {
                    string diagnosticoXc8 = await Task.Run(() => DependencyManager.DiagnoseXc8Installation());
                    MostrarResultadoCompilacion(diagnosticoXc8);

                    if (preguntarInstalarXc8)
                    {
                        DialogResult opcion = MessageBox.Show(
                            this,
                            "No se encontro Microchip XC8 en este equipo.\n\nDeseas iniciar o abrir su instalacion ahora?",
                            "Instalar Microchip XC8",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question
                        );

                        if (opcion == DialogResult.Yes)
                        {
                            string resultadoInstalacion = await Task.Run(() => DependencyManager.StartXc8Installation());
                            MostrarResultadoCompilacion(resultadoInstalacion);
                        }
                    }
                }

                /*
                // 4. Descargar automaticamente el paquete DFP en Descargas y guiar al estudiante
                string dfpEstado = await DependencyManager.AutoPrepareDfpWizardAsync(
                    this,
                    mcuActual,
                    mensaje => MostrarResultadoCompilacion(mensaje)
                );
                MostrarResultadoCompilacion(dfpEstado);

                
                // 5. Auto-instalar / verificar controlador PICkit 3 / DPIC 3 (pk3cmd.exe)
                string estadoPicKit = await _picKitService.AutoInstalarPicKitWizardAsync(
                    this,
                    log => MostrarResultadoCompilacion(log)
                );
                MostrarResultadoCompilacion(estadoPicKit);
                */

            }
            finally
            {
                DetenerProgreso();
            }
        }

        /// <summary>
        /// Escribe un mensaje formateado con marca de tiempo en txtConsola y desplaza la vista al final.
        /// </summary>
        private void MostrarResultadoCompilacion(string resultado)
        {
            string marcaTiempo = DateTime.Now.ToString("HH:mm:ss");
            string bloqueSalida = $"[{marcaTiempo}] {resultado}{Environment.NewLine}--------------------------------------------------{Environment.NewLine}";

            if (txtConsola != null)
            {
                txtConsola.AppendText(bloqueSalida);
                txtConsola.SelectionStart = txtConsola.Text.Length;
                txtConsola.ScrollToCaret();
                return;
            }

            MessageBox.Show(
                this,
                resultado,
                "Resultado de compilacion",
                MessageBoxButtons.OK,
                resultado.StartsWith("[OK") ? MessageBoxIcon.Information : MessageBoxIcon.Warning
            );
        }
        /// <summary>
        /// Devuelve una plantilla inicial mínima en C para el microcontrolador PIC18F2550.
        /// </summary>
        private string ObtenerPlantillaInicialC()
        {
            return "#include <pic18f2550.h>\n\nvoid main(void)\n{\n    // Escriba su codigo aqui\n    while(1)\n    {\n    }\n}\n";
        }

        // =====================================================================
        // METODOS AUXILIARES DE ARCHIVOS Y CONSOLA
        // =====================================================================

        /// <summary>
        /// Verifica que exista un FormCodigo activo, guarda sus cambios en disco
        /// y obtiene la ruta del archivo junto con el MCU seleccionado.
        /// </summary>
        private bool PrepararArchivoActivo(out string rutaArchivo, out string mcu)
        {
            rutaArchivo = string.Empty;
            mcu = cmbMCU?.SelectedItem?.ToString() ?? "18f2550";

            FormCodigo editorActivo = this.ActiveMdiChild as FormCodigo;
            if (editorActivo == null)
            {
                MessageBox.Show(
                    this,
                    "Abre o crea primero una ventana de codigo (FormCodigo) en el editor.",
                    "Sin archivo activo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return false;
            }

            if (string.IsNullOrWhiteSpace(editorActivo.RutaArchivo))
            {
                if (!editorActivo.GuardarEnCarpetaSeleccionada())
                    return false;
            }
            else
            {
                File.WriteAllText(editorActivo.RutaArchivo, editorActivo.ContenidoCodigo);
                editorActivo.ActualizarTitulo();
            }

            rutaArchivo = editorActivo.RutaArchivo;
            return true;
        }

        // =====================================================================
        // GESTION DE ARCHIVOS EN EL EDITOR MDI (NUEVO, ABRIR, GUARDAR)
        // =====================================================================

        /// <summary>
        /// Crea una nueva ventana hija FormCodigo con plantilla base para PIC18F2550.
        /// </summary>


        private void button1_Click_1(object sender, EventArgs e)
        {
            FormCodigo frmNuevo = new FormCodigo
            {
                MdiParent = this,
                ContenidoCodigo = ObtenerPlantillaInicialC(),
                WindowState = FormWindowState.Maximized
            };
            frmNuevo.Show();
            frmNuevo.Activate();
        }
        private void button7_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Seleccionar archivo de codigo";
                ofd.Filter = "Archivos C y similares (*.c;*.h;*.txt;*.asm)|*.c;*.h;*.txt;*.asm|Todos los archivos (*.*)|*.*";
                ofd.Multiselect = false;

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string rutaSeleccionada = ofd.FileName;
                        string contenido = File.ReadAllText(rutaSeleccionada);

                        FormCodigo editorAbierto = new FormCodigo(rutaSeleccionada, contenido)
                        {
                            MdiParent = this
                        };
                        editorAbierto.Show();
                        editorAbierto.Activate();
                    }
                    catch (Exception ex)
                    {
                        MostrarResultadoCompilacion($"[ERROR - ARCHIVO] No se pudo abrir el archivo: {ex.Message}");
                        MessageBox.Show(
                            $"No se pudo abrir el archivo seleccionado:\n{ex.Message}",
                            "Error al abrir",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                }
            }
        }

        private async void button6_Click(object sender, EventArgs e)
        {
            FormCodigo editorActivo = this.ActiveMdiChild as FormCodigo;

            if (editorActivo == null)
            {
                MessageBox.Show(
                    "No hay ninguna ventana de codigo (FormCodigo) activa para guardar.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            if (editorActivo.GuardarEnCarpetaSeleccionada())
            {
                MostrarResultadoCompilacion($"[OK - GUARDAR] Archivo guardado en: {editorActivo.RutaArchivo}");
                MessageBox.Show(
                    $"Archivo guardado en:\n{editorActivo.RutaArchivo}",
                    "Guardado exitoso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }

        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            string resultado = DependencyManager.InstallSdccWithWinget();
            MostrarResultadoCompilacion(resultado);


            MessageBox.Show(
                resultado,
                "Instalacion de SDCC",
                MessageBoxButtons.OK,
                resultado.StartsWith("[ERROR") ? MessageBoxIcon.Error : MessageBoxIcon.Information
            );

        }

        private async void button2_Click_1(object sender, EventArgs e)
        {
            if (!PrepararArchivoActivo(out string rutaArchivo, out string mcu))
                return;

            IniciarProgreso();
            try
            {
                string resultado = await Task.Run(() => _compiler.GenerateAsmWithSdcc(rutaArchivo, mcu));
                MostrarResultadoCompilacion(resultado);
            }
            finally
            {
                DetenerProgreso();
            }


        }

        private readonly Color bgBase = Color.FromArgb(24, 24, 27);        // #18181B
        private readonly Color bgPanel = Color.FromArgb(37, 37, 42);       // #25252A
        private readonly Color bgConsola = Color.FromArgb(18, 18, 20);     // #121214
        private readonly Color acentoRojo = Color.FromArgb(225, 29, 72);   // #E11D48
        private readonly Color textoClaro = Color.FromArgb(243, 244, 246); // #F3F4F6
        private readonly Color textoGris = Color.FromArgb(160, 160, 170);  // #A0A0AA

        private void AplicarTemaOscuro()
        {
            this.BackColor = bgBase;
            this.ForeColor = textoClaro;

            // 1. Menú superior (MenuStrip)
            //menuStrip1.BackColor = bgPanel;
            menuStrip1.BackColor = Color.FromArgb(200, 200, 205);
            menuStrip1.ForeColor = textoClaro;
            menuStrip1.Renderer = new ToolStripProfessionalRenderer(new ColoresMenuOscuro());

            archivoToolStripMenuItem.BackColor = bgPanel;
            archivoToolStripMenuItem.ForeColor = textoClaro;

            // 2. Panel superior y pestañas (TabControl)
            panelHeard.BackColor = bgPanel;
            tabContControl.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabContControl.SizeMode = TabSizeMode.Fixed;
            tabContControl.ItemSize = new Size(125, 30);
            tabContControl.DrawItem -= TabContControl_DrawItem;
            tabContControl.DrawItem += TabContControl_DrawItem;

            foreach (TabPage page in tabContControl.TabPages)
            {
                page.BackColor = bgPanel;
                page.ForeColor = textoClaro;
            }

            // 3. Labels y botón Verificar en tabPage2
            label1.ForeColor = textoClaro;
            label2.ForeColor = textoGris;
            label3.ForeColor = textoGris;

            button5.FlatStyle = FlatStyle.Flat;
            button5.FlatAppearance.BorderSize = 0;
            button5.BackColor = acentoRojo;
            button5.ForeColor = Color.White;
            button5.Cursor = Cursors.Hand;

            // Botones de iconos (1..4, 6, 7): quitar fondo visual de Windows
            Button[] botonesIcono = { button1, button2, button3, button4, button6, button7 };
            foreach (Button btn in botonesIcono)
            {
                btn.UseVisualStyleBackColor = false;
                btn.BackColor = bgPanel;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 55, 62);
                btn.Cursor = Cursors.Hand;
            }

            // 4. Consola (panel1 + txtConsola)
            panel1.BackColor = bgConsola;
            panel1.Padding = new Padding(10, 6, 6, 4);
            txtConsola.BackColor = bgConsola;
            txtConsola.ForeColor = Color.FromArgb(78, 201, 176); // #4EC9B0
            txtConsola.BorderStyle = BorderStyle.None;
            txtConsola.ReadOnly = true;

            // Línea superior sutil en la consola (Rojo carmesí)
            panel1.Paint += (s, e) =>
            {
                using (Pen p = new Pen(acentoRojo, 2))
                    e.Graphics.DrawLine(p, 0, 0, panel1.Width, 0);
            };

            // 5. Barra de estado (StatusStrip)
            statusStrip1.BackColor = acentoRojo; // Estilo VS Code con acento rojo
            toolStripStatusLabel1.ForeColor = Color.White;

            // 6. Fondo del contenedor MDI (detrás de FormCodigo)
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is MdiClient mdi)
                    mdi.BackColor = bgBase;
            }

            btnConfiguracion.FlatStyle = FlatStyle.Flat;
            btnConfiguracion.FlatAppearance.BorderSize = 0;
            btnConfiguracion.BackColor = acentoRojo;
            btnConfiguracion.ForeColor = Color.White;
            btnConfiguracion.Cursor = Cursors.Hand;

            btnAnalizarAFD.FlatStyle = FlatStyle.Flat;
            btnAnalizarAFD.FlatAppearance.BorderSize = 0;
            btnAnalizarAFD.BackColor = Color.FromArgb(55, 55, 62); // Gris oscuro para diferenciarlo del rojo de compilar
            btnAnalizarAFD.ForeColor = Color.White;
            btnAnalizarAFD.FlatAppearance.MouseOverBackColor = acentoRojo;
            btnAnalizarAFD.Cursor = Cursors.Hand;
        }

        private void TabContControl_DrawItem(object sender, DrawItemEventArgs e)
        {
            TabPage page = tabContControl.TabPages[e.Index];
            bool seleccionada = (e.Index == tabContControl.SelectedIndex);

            Color bg = seleccionada ? bgBase : bgPanel;
            Color fg = seleccionada ? textoClaro : textoGris;

            using (SolidBrush b = new SolidBrush(bg))
                e.Graphics.FillRectangle(b, e.Bounds);

            if (seleccionada)
            {
                using (SolidBrush b = new SolidBrush(acentoRojo))
                    e.Graphics.FillRectangle(b, e.Bounds.Left, e.Bounds.Bottom - 3, e.Bounds.Width, 3);
            }

            TextRenderer.DrawText(e.Graphics, page.Text, tabContControl.Font, e.Bounds, fg,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private void AplicarConfiguracion()
        {
            // 1. Mostrar u ocultar consola al iniciar
            panel1.Visible = _config.MostrarConsolaAlIniciar;

            // 2. Seleccionar el microcontrolador por defecto en cmbMCU
            string mcuConfig = _config.MicrocontroladorDefecto.Replace("PIC", "").ToLower();
            int indexMcu = cmbMCU.FindStringExact(mcuConfig);
            if (indexMcu >= 0)
                cmbMCU.SelectedIndex = indexMcu;

            // 3. Mostrar en la barra de estado el compilador activo
            if (_config.CompiladorActivo.Equals("XC8", StringComparison.OrdinalIgnoreCase))
            {
                toolStripStatusLabel1.Text = _config.XC8_Instalado
                    ? "Estado XC8: Instalado"
                    : "Estado XC8: No instalado";
            }
            else
            {
                toolStripStatusLabel1.Text = _config.SDCC_Instalado
                    ? "Estado SDCC: Instalado"
                    : "Estado SDCC: No instalado";
            }
            toolStripStatusLabel1.ForeColor = Color.White;
        }

        private void btnConfiguracion_Click(object sender, EventArgs e)
        {

            using (FormConfiguracion frmConfig = new FormConfiguracion(_config))
            {
                if (frmConfig.ShowDialog() == DialogResult.OK)
                {
                    AplicarConfiguracion(); // Actualiza consola, MCU y barra de estado al instante
                }
            }
        }

        private void btnAnalizarAFD_Click(object sender, EventArgs e)
        {
            if (this.ActiveMdiChild is FormCodigo formActivo)
            {
                var resultados = formActivo.EjecutarAnalisisNumerico();
                int validos = 0;
                int errores = 0;

                string hora = DateTime.Now.ToString("HH:mm:ss");
                txtConsola.AppendText($"\r\n[{hora}] === ANÁLISIS AFD (LITERALES NUMÉRICOS) ===\r\n");

                if (resultados.Count == 0)
                {
                    txtConsola.AppendText("No se encontraron literales numéricos en el código.\r\n");
                    return;
                }

                foreach (var r in resultados)
                {
                    if (r.EsValido)
                    {
                        validos++;
                        txtConsola.AppendText($"[OK] '{r.Lexema}' -> {r.EstadoFinal} ({r.Tipo})\r\n");
                    }
                    else
                    {
                        errores++;
                        txtConsola.AppendText($"[ERROR] '{r.Lexema}' -> {r.EstadoFinal} ({r.Tipo})\r\n");
                    }
                }

                txtConsola.AppendText($"--- Resumen: {validos} válidos, {errores} errores ---\r\n");
                txtConsola.AppendText("------------------------------------------------------------\r\n");

                // Asegura que la consola esté visible y haga scroll hasta el final
                panel1.Visible = true;
                txtConsola.SelectionStart = txtConsola.TextLength;
                txtConsola.ScrollToCaret();
            }
            else
            {
                txtConsola.AppendText("\r\n[AVISO] Abre o crea un archivo de código primero.\r\n");
            }
        }
    }

    internal class ColoresMenuOscuro : ProfessionalColorTable
    {
        private readonly Color bgMenu = Color.FromArgb(37, 37, 42);
        private readonly Color acento = Color.FromArgb(225, 29, 72);
        private readonly Color borde = Color.FromArgb(60, 60, 68);

        public override Color MenuItemSelected => acento;
        public override Color MenuItemSelectedGradientBegin => acento;
        public override Color MenuItemSelectedGradientEnd => acento;
        public override Color MenuItemPressedGradientBegin => bgMenu;
        public override Color MenuItemPressedGradientEnd => bgMenu;
        public override Color MenuItemBorder => acento;
        public override Color MenuBorder => borde;
        public override Color ToolStripDropDownBackground => bgMenu;
        public override Color ImageMarginGradientBegin => bgMenu;
        public override Color ImageMarginGradientMiddle => bgMenu;
        public override Color ImageMarginGradientEnd => bgMenu;
    }

}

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
    public partial class FormCodigo : Form
    {
        public string RutaArchivo { get; set; } = string.Empty;

        private Automata _automata;

        private AnalizadorCodigo _analizador;

        private NumericLiteralDfa _numericDfa;

        public string ContenidoCodigo
        {
            get => richTextBox1.Text;
            set => richTextBox1.Text = value;
        }
        public FormCodigo()
        {
            InitializeComponent();
            AplicarTemaOscuroEditor();

            _automata = new Automata(richTextBox1);
            _analizador = new AnalizadorCodigo(richTextBox1);
            _numericDfa = new NumericLiteralDfa(richTextBox1);
            _analizador.ResaltarCodigo();
            _automata.AnalizarCodigoSinModificar();
            ActualizarTitulo();

        }



        public FormCodigo(string rutaArchivo, string contenido) : this()
        {
            RutaArchivo = rutaArchivo;
            richTextBox1.Text = contenido;
            _analizador.ResaltarCodigo();
            _numericDfa.AnalizarYColorear();
            _automata.AnalizarCodigoSinModificar();
            ActualizarTitulo();
        }

        public void ActualizarTitulo()
        {
            if (string.IsNullOrWhiteSpace(RutaArchivo))
                this.Text = "Sin título.c - FormCodigo";
            else
                this.Text = $"{Path.GetFileName(RutaArchivo)} - FormCodigo";
        }

        public List<NumericLiteralDfa.ResultadoAnalisis> EjecutarAnalisisNumerico()
        {
            _analizador.ResaltarCodigo(); // Primero el resaltado base
            return _numericDfa.AnalizarYColorear(); // Luego el AFD colorea literales válidos/erróneos
        }
        public bool GuardarEnCarpetaSeleccionada()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(RutaArchivo))
                {
                    using (SaveFileDialog sfd = new SaveFileDialog())
                    {
                        sfd.Title = "Guardar archivo de código en carpeta de preferencia";
                        sfd.Filter = "Archivos C (*.c)|*.c|Archivos de cabecera (*.h)|*.h|Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*";
                        sfd.DefaultExt = "c";
                        sfd.FileName = "nuevo_codigo.c";

                        if (sfd.ShowDialog() != DialogResult.OK)
                            return false;

                        RutaArchivo = sfd.FileName;
                    }
                }

                string carpeta = Path.GetDirectoryName(RutaArchivo);
                if (!string.IsNullOrWhiteSpace(carpeta) && !Directory.Exists(carpeta))
                {
                    Directory.CreateDirectory(carpeta);
                }

                File.WriteAllText(RutaArchivo, richTextBox1.Text);
                ActualizarTitulo();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error al guardar el archivo:\n{ex.Message}",
                    "Error al guardar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return false;
            }
        }

        private void AplicarTemaOscuroEditor()
        {
            Color bgEditor = Color.FromArgb(30, 30, 34);       // #1E1E22
            Color textoBase = Color.FromArgb(243, 244, 246);   // #F3F4F6

            this.BackColor = bgEditor;
            this.ForeColor = textoBase;

            richTextBox1.BackColor = bgEditor;
            richTextBox1.ForeColor = textoBase;
            richTextBox1.BorderStyle = BorderStyle.None;
            richTextBox1.Font = new Font("Consolas", 10.5f); // Un poco más legible y moderno
        }
    }
}

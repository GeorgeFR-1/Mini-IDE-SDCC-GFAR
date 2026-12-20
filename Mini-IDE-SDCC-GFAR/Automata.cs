using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Mini_IDE_SDCC_GFAR
{
    /// <summary>
    /// Gestiona el margen de numeración de líneas sincronizado sin alterar el texto del RichTextBox
    /// e implementa un Autómata Finito Determinista (AFD) para analizar y colorear léxicamente el código.
    /// </summary>
    public sealed class Automata : IDisposable
    {
        // API nativa de Windows para obtener la primera línea visible en el RichTextBox
        private const int EM_GETFIRSTVISIBLELINE = 0x00CE;

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        private readonly RichTextBox _editor;
        private readonly PictureBox _margenNumeros;
        private readonly Panel _contenedor;

        // Paleta visual estilo editor moderno (como en la imagen de referencia)
        private readonly Color _fondoMargen = Color.FromArgb(30, 30, 30);
        private readonly Color _textoMargen = Color.FromArgb(133, 133, 133);
        private readonly Color _textoLineaActual = Color.FromArgb(220, 220, 220);
        private readonly Color _bordeMargen = Color.FromArgb(55, 55, 55);

        // Tabla de palabras reservadas reconocidas por el autómata
        private static readonly HashSet<string> PalabrasReservadasC = new HashSet<string>(StringComparer.Ordinal)
        {
            "void", "int", "char", "unsigned", "signed", "long", "short", "float", "double",
            "if", "else", "while", "for", "do", "switch", "case", "default", "break", "continue",
            "return", "struct", "typedef", "const", "volatile", "static", "extern", "sizeof"
        };

        public Automata(RichTextBox richTextBox)
        {
            _editor = richTextBox ?? throw new ArgumentNullException(nameof(richTextBox));

            // 1. Crear contenedor que envuelve al RichTextBox sin alterar su contenido
            Control padreOriginal = _editor.Parent;
            int indiceControl = padreOriginal.Controls.GetChildIndex(_editor);

            _contenedor = new Panel
            {
                Dock = _editor.Dock,
                Location = _editor.Location,
                Size = _editor.Size,
                Anchor = _editor.Anchor
            };

            // 2. Crear lienzo lateral izquierdo para dibujar los números de línea
            _margenNumeros = new PictureBox
            {
                Dock = DockStyle.Left,
                Width = 48,
                BackColor = _fondoMargen
            };

            // 3. Reubicar el RichTextBox dentro del contenedor a la derecha del margen
            padreOriginal.Controls.Remove(_editor);
            _editor.Dock = DockStyle.Fill;
            _editor.BorderStyle = BorderStyle.None;

            _contenedor.Controls.Add(_editor);
            _contenedor.Controls.Add(_margenNumeros);
            padreOriginal.Controls.Add(_contenedor);
            padreOriginal.Controls.SetChildIndex(_contenedor, indiceControl);

            // 4. Suscribir eventos de sincronización visual (cero modificación de richTextBox1.Text)
            _editor.TextChanged += OnEditorActualizado;
            _editor.VScroll += OnEditorActualizado;
            _editor.Resize += OnEditorActualizado;
            _editor.SelectionChanged += OnEditorActualizado;
            _editor.FontChanged += OnEditorActualizado;
            _margenNumeros.Paint += OnDibujarNumerosDeLinea;
        }

        private void OnEditorActualizado(object sender, EventArgs e)
        {
            AjustarAnchoMargen();
            _margenNumeros.Invalidate();
        }

        /// <summary>
        /// Ajusta dinámicamente el ancho del margen si el código supera las 99 o 999 líneas.
        /// </summary>
        private void AjustarAnchoMargen()
        {
            int totalLineas = Math.Max(1, _editor.Lines.Length);
            int digitos = totalLineas.ToString().Length;
            int anchoRequerido = Math.Max(45, 22 + (digitos * 10));

            if (_margenNumeros.Width != anchoRequerido)
                _margenNumeros.Width = anchoRequerido;
        }

        /// <summary>
        /// Dibuja los números de línea alineados con cada renglón visible del RichTextBox.
        /// </summary>
        private void OnDibujarNumerosDeLinea(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(_fondoMargen);

            // Línea vertical separadora
            using (Pen penBorde = new Pen(_bordeMargen))
            {
                g.DrawLine(penBorde, _margenNumeros.Width - 1, 0, _margenNumeros.Width - 1, _margenNumeros.Height);
            }

            int primeraLineaVisible = (int)SendMessage(_editor.Handle, EM_GETFIRSTVISIBLELINE, IntPtr.Zero, IntPtr.Zero);
            int totalLineas = Math.Max(1, _editor.Lines.Length);
            int lineaCursor = _editor.GetLineFromCharIndex(_editor.SelectionStart);

            int alturaLinea = TextRenderer.MeasureText("0", _editor.Font).Height;
            if (alturaLinea <= 0) alturaLinea = 16;

            using (Brush pincelNormal = new SolidBrush(_textoMargen))
            using (Brush pincelActivo = new SolidBrush(_textoLineaActual))
            {
                for (int linea = primeraLineaVisible; linea < totalLineas; linea++)
                {
                    int primerCharIndice = _editor.GetFirstCharIndexFromLine(linea);
                    if (primerCharIndice < 0) break;

                    Point posY = _editor.GetPositionFromCharIndex(primerCharIndice);
                    if (posY.Y > _margenNumeros.Height) break;

                    string numeroTexto = (linea + 1).ToString();
                    SizeF tamTexto = g.MeasureString(numeroTexto, _editor.Font);

                    float x = _margenNumeros.Width - tamTexto.Width - 8;
                    float y = posY.Y + 1;

                    g.DrawString(
                        numeroTexto,
                        _editor.Font,
                        linea == lineaCursor ? pincelActivo : pincelNormal,
                        x,
                        y
                    );
                }
            }
        }

        /// <summary>
        /// Lee las líneas actuales del RichTextBox sin modificarlas y devuelve una lista de tokens
        /// reconocidos mediante un Autómata Finito Determinista (AFD).
        /// </summary>
        public List<(int Linea, string TipoToken, string Lexema)> AnalizarCodigoSinModificar()
        {
            var tokens = new List<(int Linea, string TipoToken, string Lexema)>();
            string[] lineas = _editor.Lines; // Lectura pura, no altera el RichTextBox
            bool enComentarioBloque = false;

            for (int numLinea = 0; numLinea < lineas.Length; numLinea++)
            {
                string texto = lineas[numLinea];
                int i = 0;

                while (i < texto.Length)
                {
                    // Estado comentario multilínea /* ... */
                    if (enComentarioBloque)
                    {
                        int fin = texto.IndexOf("*/", i, StringComparison.Ordinal);
                        if (fin >= 0)
                        {
                            enComentarioBloque = false;
                            i = fin + 2;
                        }
                        else
                        {
                            break;
                        }
                        continue;
                    }

                    // Ignorar espacios en blanco
                    if (char.IsWhiteSpace(texto[i]))
                    {
                        i++;
                        continue;
                    }

                    // Inicio de comentario de bloque /*
                    if (i + 1 < texto.Length && texto[i] == '/' && texto[i + 1] == '*')
                    {
                        enComentarioBloque = true;
                        i += 2;
                        continue;
                    }

                    // Comentario de una línea //
                    if (i + 1 < texto.Length && texto[i] == '/' && texto[i + 1] == '/')
                    {
                        break;
                    }

                    // Directiva de preprocesador (#include, #define, #pragma)
                    if (texto[i] == '#')
                    {
                        tokens.Add((numLinea + 1, "DIRECTIVA", texto.Substring(i).Trim()));
                        break;
                    }

                    // Estado AFD 1: Identificadores y Palabras Reservadas [a-zA-Z_][a-zA-Z0-9_]*
                    if (char.IsLetter(texto[i]) || texto[i] == '_')
                    {
                        int inicio = i;
                        while (i < texto.Length && (char.IsLetterOrDigit(texto[i]) || texto[i] == '_'))
                            i++;

                        string lexema = texto.Substring(inicio, i - inicio);
                        string tipo = PalabrasReservadasC.Contains(lexema) ? "PALABRA_RESERVADA" : "IDENTIFICADOR";
                        tokens.Add((numLinea + 1, tipo, lexema));
                        continue;
                    }

                    // Estado AFD 2: Constantes numéricas (Decimal / Hexadecimal 0x...)
                    if (char.IsDigit(texto[i]))
                    {
                        int inicio = i;
                        while (i < texto.Length && (char.IsLetterOrDigit(texto[i]) || texto[i] == '.'))
                            i++;

                        string lexema = texto.Substring(inicio, i - inicio);
                        tokens.Add((numLinea + 1, "NUMERO", lexema));
                        continue;
                    }

                    // Símbolos y operadores
                    tokens.Add((numLinea + 1, "SIMBOLO", texto[i].ToString()));
                    i++;
                }
            }

            return tokens;
        }

        public void Dispose()
        {
            _editor.TextChanged -= OnEditorActualizado;
            _editor.VScroll -= OnEditorActualizado;
            _editor.Resize -= OnEditorActualizado;
            _editor.SelectionChanged -= OnEditorActualizado;
            _editor.FontChanged -= OnEditorActualizado;
            _margenNumeros.Paint -= OnDibujarNumerosDeLinea;
            _margenNumeros.Dispose();
        }
    }
}

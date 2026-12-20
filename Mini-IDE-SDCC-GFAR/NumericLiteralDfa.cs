using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Mini_IDE_SDCC_GFAR
{
    public class NumericLiteralDfa
    {
        // 1. Conjunto de estados Q = {q0, qcero, qdec, qhex, qbin, qerror}
        public enum EstadoAFD
        {
            q0,      // Estado inicial
            qcero,   // Se leyó un '0' inicial (puede ser decimal 0, hex 0x o bin 0b)
            qdec,    // Número decimal válido (ej. 255)
            qhex,    // Número hexadecimal (ej. 0xFF)
            qbin,    // Número binario (ej. 0b11110000)
            qerror   // Estado sumidero (error léxico)
        }

        public struct ResultadoAnalisis
        {
            public string Lexema;
            public int Indice;
            public int Longitud;
            public EstadoAFD EstadoFinal;
            public bool EsValido;
            public string Tipo;
        }

        private readonly RichTextBox _editor;

        // Colores adaptados al tema Oscuro + Rojo Carmesí
        private readonly Color colorValido = Color.FromArgb(134, 239, 172); // Verde claro (#86EFAC)
        private readonly Color colorError = Color.FromArgb(248, 113, 113);  // Rojo claro (#F87171)

        public NumericLiteralDfa(RichTextBox editor)
        {
            _editor = editor;
        }

        /// <summary>
        /// Función de transición δ(q, σ) del AFD para literales numéricos de SDCC.
        /// </summary>
        private EstadoAFD Transicion(EstadoAFD estadoActual, char simbolo, ref int digitosBase)
        {
            switch (estadoActual)
            {
                case EstadoAFD.q0:
                    if (simbolo == '0')
                        return EstadoAFD.qcero;
                    if (simbolo >= '1' && simbolo <= '9')
                        return EstadoAFD.qdec;
                    return EstadoAFD.qerror;

                case EstadoAFD.qcero:
                    if (simbolo == 'x' || simbolo == 'X')
                    {
                        digitosBase = 0; // Reiniciamos contador para exigir al menos 1 dígito hex
                        return EstadoAFD.qhex;
                    }
                    if (simbolo == 'b' || simbolo == 'B')
                    {
                        digitosBase = 0; // Reiniciamos contador para exigir al menos 1 dígito bin
                        return EstadoAFD.qbin;
                    }
                    if (simbolo >= '0' && simbolo <= '9')
                        return EstadoAFD.qdec;
                    return EstadoAFD.qerror;

                case EstadoAFD.qdec:
                    if (simbolo >= '0' && simbolo <= '9')
                        return EstadoAFD.qdec;
                    return EstadoAFD.qerror;

                case EstadoAFD.qhex:
                    if (EsHexadecimal(simbolo))
                    {
                        digitosBase++;
                        return EstadoAFD.qhex;
                    }
                    return EstadoAFD.qerror;

                case EstadoAFD.qbin:
                    if (simbolo == '0' || simbolo == '1')
                    {
                        digitosBase++;
                        return EstadoAFD.qbin;
                    }
                    return EstadoAFD.qerror;

                case EstadoAFD.qerror:
                default:
                    return EstadoAFD.qerror; // Estado sumidero: nunca sale de qerror
            }
        }

        private bool EsHexadecimal(char c)
        {
            return (c >= '0' && c <= '9') ||
                   (c >= 'a' && c <= 'f') ||
                   (c >= 'A' && c <= 'F');
        }

        /// <summary>
        /// Evalúa un token individual usando el AFD y devuelve su estado final y validez.
        /// </summary>
        public ResultadoAnalisis EvaluarLexema(string lexema, int indice)
        {
            EstadoAFD estado = EstadoAFD.q0;
            int digitosBase = 0;

            foreach (char c in lexema)
            {
                estado = Transicion(estado, c, ref digitosBase);
                if (estado == EstadoAFD.qerror)
                    break;
            }

            // Estados de aceptación: qcero, qdec, qhex (con >=1 dígito), qbin (con >=1 dígito)
            bool esValido = estado == EstadoAFD.qcero ||
                            estado == EstadoAFD.qdec ||
                            (estado == EstadoAFD.qhex && digitosBase > 0) ||
                            (estado == EstadoAFD.qbin && digitosBase > 0);

            string tipo = esValido ? estado switch
            {
                EstadoAFD.qcero => "Decimal (0)",
                EstadoAFD.qdec => "Decimal",
                EstadoAFD.qhex => "Hexadecimal",
                EstadoAFD.qbin => "Binario",
                _ => "Desconocido"
            } : "Error léxico (qerror)";

            return new ResultadoAnalisis
            {
                Lexema = lexema,
                Indice = indice,
                Longitud = lexema.Length,
                EstadoFinal = esValido ? estado : EstadoAFD.qerror,
                EsValido = esValido,
                Tipo = tipo
            };
        }

        /// <summary>
        /// Analiza el texto del RichTextBox, colorea válidos en verde claro y errores en rojo,
        /// y devuelve la lista de resultados para mostrar en consola.
        /// </summary>
        public List<ResultadoAnalisis> AnalizarYColorear()
        {
            var resultados = new List<ResultadoAnalisis>();
            if (_editor == null || string.IsNullOrEmpty(_editor.Text))
                return resultados;

            string texto = _editor.Text;
            int posOriginal = _editor.SelectionStart;
            int lenOriginal = _editor.SelectionLength;

            // Guardamos los rangos que son comentarios o cadenas para ignorarlos
            var rangosIgnorados = new List<(int Inicio, int Fin)>();
            foreach (Match m in Regex.Matches(texto, @"//.*?$|/\*[\s\S]*?\*/|"".*?""", RegexOptions.Multiline))
            {
                rangosIgnorados.Add((m.Index, m.Index + m.Length));
            }

            _editor.SuspendLayout();

            foreach (Match m in Regex.Matches(texto, @"\b\d[0-9a-zA-Z]*\b"))
            {
                // Si el match cae dentro de un comentario o cadena, lo saltamos
                bool estaIgnorado = false;
                foreach (var r in rangosIgnorados)
                {
                    if (m.Index >= r.Inicio && m.Index < r.Fin)
                    {
                        estaIgnorado = true;
                        break;
                    }
                }
                if (estaIgnorado) continue;

                var res = EvaluarLexema(m.Value, m.Index);
                resultados.Add(res);

                _editor.Select(res.Indice, res.Longitud);
                _editor.SelectionColor = res.EsValido ? colorValido : colorError;
            }

            _editor.SelectionStart = posOriginal;
            _editor.SelectionLength = lenOriginal;
            _editor.ResumeLayout();

            return resultados;
        }
    }
}
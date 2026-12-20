using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Mini_IDE_SDCC_GFAR
{
    public class AnalizadorCodigo
    {
        private readonly RichTextBox editor;
        private bool coloreando = false;

        // Paleta para tema Oscuro + Rojo Carmesí
        private readonly Color colorBase = Color.FromArgb(243, 244, 246);      // #F3F4F6 - Blanco suave
        private readonly Color colorComentario = Color.FromArgb(106, 153, 85); // #6A9955 - Verde oliva
        private readonly Color colorDirectiva = Color.FromArgb(244, 63, 94);   // #F43F5E - Rojo carmesí brillante
        private readonly Color colorCadena = Color.FromArgb(220, 220, 170);    // #DCDCAA - Amarillo suave
        private readonly Color colorNumero = Color.FromArgb(206, 145, 120);    // #CE9178 - Durazno
        private readonly Color colorReservada = Color.FromArgb(86, 156, 214);  // #569CD6 - Azul cielo

        private readonly HashSet<string> palabrasReservadas = new HashSet<string>()
        {
            "void","int","char","unsigned","signed",
            "long","short","float","double","bool",
            "false","true",
            "if","else","while","for","do",
            "switch","case","default",
            "break","continue","return",
            "struct","typedef","const",
            "volatile","static","extern",
            "sizeof","enum","union",
            "goto","register","auto"
        };

        public AnalizadorCodigo(RichTextBox richTextBox)
        {
            editor = richTextBox;
            editor.TextChanged += Editor_TextChanged;
        }

        private void Editor_TextChanged(object sender, EventArgs e)
        {
            if (coloreando)
                return;

            ResaltarCodigo();
        }

        public void ResaltarCodigo()
        {
            coloreando = true;

            int posicion = editor.SelectionStart;
            int longitud = editor.SelectionLength;

            editor.SuspendLayout();

            //--------------------------------------------------
            // COLOR BASE
            //--------------------------------------------------
            editor.SelectAll();
            editor.SelectionColor = colorBase;

            //--------------------------------------------------
            // PALABRAS RESERVADAS
            //--------------------------------------------------
            foreach (string palabra in palabrasReservadas)
            {
                foreach (Match m in Regex.Matches(
                    editor.Text,
                    $@"\b{Regex.Escape(palabra)}\b"))
                {
                    editor.Select(m.Index, m.Length);
                    editor.SelectionColor = colorReservada;
                }
            }

            //--------------------------------------------------
            // NUMEROS
            //--------------------------------------------------
            foreach (Match m in Regex.Matches(
                editor.Text,
                @"\b\d+(\.\d+)?\b"))
            {
                editor.Select(m.Index, m.Length);
                editor.SelectionColor = colorNumero;
            }

            //--------------------------------------------------
            // CADENAS
            //--------------------------------------------------
            foreach (Match m in Regex.Matches(
                editor.Text,
                "\".*?\""))
            {
                editor.Select(m.Index, m.Length);
                editor.SelectionColor = colorCadena;
            }

            //--------------------------------------------------
            // DIRECTIVAS #include #define #ifdef
            //--------------------------------------------------
            foreach (Match m in Regex.Matches(
                editor.Text,
                @"^\s*#.*$",
                RegexOptions.Multiline))
            {
                editor.Select(m.Index, m.Length);
                editor.SelectionColor = colorDirectiva;
            }

            //--------------------------------------------------
            // COMENTARIOS (al final para que no los pisen otros colores)
            //--------------------------------------------------
            foreach (Match m in Regex.Matches(
                editor.Text,
                @"//.*?$",
                RegexOptions.Multiline))
            {
                editor.Select(m.Index, m.Length);
                editor.SelectionColor = colorComentario;
            }

            foreach (Match m in Regex.Matches(
                editor.Text,
                @"/\*[\s\S]*?\*/"))
            {
                editor.Select(m.Index, m.Length);
                editor.SelectionColor = colorComentario;
            }

            editor.SelectionStart = posicion;
            editor.SelectionLength = longitud;
            editor.SelectionColor = colorBase;

            editor.ResumeLayout();

            coloreando = false;
        }
    }
}

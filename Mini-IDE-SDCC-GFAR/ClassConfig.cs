using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mini_IDE_SDCC_GFAR
{
    public class ClassConfig
    {
        private readonly string _rutaArchivo;

        // [Sistema]
        public bool PrimeraEjecucion { get; set; } = true;
        public bool TerminosAceptados { get; set; } = false;
        public string FechaUltimaVerificacion { get; set; } = string.Empty;

        // [Compiladores]
        public bool SDCC_Instalado { get; set; } = false;
        public string SDCC_Ruta { get; set; } = string.Empty;
        public string SDCC_Version { get; set; } = string.Empty;
        public bool XC8_Instalado { get; set; } = false;
        public string XC8_Ruta { get; set; } = string.Empty;
        public string XC8_Version { get; set; } = string.Empty;
        public string CompiladorActivo { get; set; } = "SDCC"; // "SDCC" o "XC8"

        // [Interfaz]
        public bool MostrarConsolaAlIniciar { get; set; } = true;
        public bool AutoOcultarConsolaTrasCompilar { get; set; } = false;
        public float TamanoFuenteEditor { get; set; } = 10.5f;

        // [Hardware]
        public string MicrocontroladorDefecto { get; set; } = "PIC18F2550";
        public bool AutoGrabarAlCompilar { get; set; } = false;
        public string RutaUltimoProyecto { get; set; } = string.Empty;

        public ClassConfig(string nombreArchivo = "config.ini")
        {
            _rutaArchivo = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, nombreArchivo);
        }

        public void Cargar()
        {
            if (!File.Exists(_rutaArchivo))
            {
                Guardar(); // Si no existe, crea el archivo con valores por defecto
                return;
            }

            string seccionActual = string.Empty;
            foreach (string lineaRaw in File.ReadAllLines(_rutaArchivo))
            {
                string linea = lineaRaw.Trim();

                // Ignorar líneas vacías o comentarios con ;
                if (string.IsNullOrEmpty(linea) || linea.StartsWith(";"))
                    continue;

                // Detectar sección [Nombre]
                if (linea.StartsWith("[") && linea.EndsWith("]"))
                {
                    seccionActual = linea.Substring(1, linea.Length - 2).Trim();
                    continue;
                }

                // Separar clave=valor
                int idx = linea.IndexOf('=');
                if (idx <= 0) continue;

                string clave = linea.Substring(0, idx).Trim();
                string valor = linea.Substring(idx + 1).Trim();

                AsignarValor(seccionActual, clave, valor);
            }
        }

        private void AsignarValor(string seccion, string clave, string valor)
        {
            switch (seccion)
            {
                case "Sistema":
                    if (clave == "PrimeraEjecucion" && bool.TryParse(valor, out bool pe)) PrimeraEjecucion = pe;
                    else if (clave == "TerminosAceptados" && bool.TryParse(valor, out bool ta)) TerminosAceptados = ta;
                    else if (clave == "FechaUltimaVerificacion") FechaUltimaVerificacion = valor;
                    break;

                case "Compiladores":
                    if (clave == "SDCC_Instalado" && bool.TryParse(valor, out bool si)) SDCC_Instalado = si;
                    else if (clave == "SDCC_Ruta") SDCC_Ruta = valor;
                    else if (clave == "SDCC_Version") SDCC_Version = valor;
                    else if (clave == "XC8_Instalado" && bool.TryParse(valor, out bool xi)) XC8_Instalado = xi;
                    else if (clave == "XC8_Ruta") XC8_Ruta = valor;
                    else if (clave == "XC8_Version") XC8_Version = valor;
                    else if (clave == "CompiladorActivo") CompiladorActivo = valor;
                    break;

                case "Interfaz":
                    if (clave == "MostrarConsolaAlIniciar" && bool.TryParse(valor, out bool mc)) MostrarConsolaAlIniciar = mc;
                    else if (clave == "AutoOcultarConsolaTrasCompilar" && bool.TryParse(valor, out bool ao)) AutoOcultarConsolaTrasCompilar = ao;
                    else if (clave == "TamanoFuenteEditor" && float.TryParse(valor, out float tf)) TamanoFuenteEditor = tf;
                    break;

                case "Hardware":
                    if (clave == "MicrocontroladorDefecto") MicrocontroladorDefecto = valor;
                    else if (clave == "AutoGrabarAlCompilar" && bool.TryParse(valor, out bool ag)) AutoGrabarAlCompilar = ag;
                    else if (clave == "RutaUltimoProyecto") RutaUltimoProyecto = valor;
                    break;
            }
        }

        public void Guardar()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("; ======================================================================");
            sb.AppendLine("; Archivo de Configuración de Mini IDE SDCC (SDCC / Microchip XC8)");
            sb.AppendLine("; Ubicación: Carpeta raíz de la aplicación");
            sb.AppendLine("; ======================================================================");
            sb.AppendLine();
            sb.AppendLine("[Sistema]");
            sb.AppendLine($"PrimeraEjecucion={PrimeraEjecucion}");
            sb.AppendLine($"TerminosAceptados={TerminosAceptados}");
            sb.AppendLine($"FechaUltimaVerificacion={FechaUltimaVerificacion}");
            sb.AppendLine();
            sb.AppendLine("[Compiladores]");
            sb.AppendLine($"SDCC_Instalado={SDCC_Instalado}");
            sb.AppendLine($"SDCC_Ruta={SDCC_Ruta}");
            sb.AppendLine($"SDCC_Version={SDCC_Version}");
            sb.AppendLine($"XC8_Instalado={XC8_Instalado}");
            sb.AppendLine($"XC8_Ruta={XC8_Ruta}");
            sb.AppendLine($"XC8_Version={XC8_Version}");
            sb.AppendLine($"CompiladorActivo={CompiladorActivo}");
            sb.AppendLine();
            sb.AppendLine("[Interfaz]");
            sb.AppendLine($"MostrarConsolaAlIniciar={MostrarConsolaAlIniciar}");
            sb.AppendLine($"AutoOcultarConsolaTrasCompilar={AutoOcultarConsolaTrasCompilar}");
            sb.AppendLine($"TamanoFuenteEditor={TamanoFuenteEditor}");
            sb.AppendLine();
            sb.AppendLine("[Hardware]");
            sb.AppendLine($"MicrocontroladorDefecto={MicrocontroladorDefecto}");
            sb.AppendLine($"AutoGrabarAlCompilar={AutoGrabarAlCompilar}");
            sb.AppendLine($"RutaUltimoProyecto={RutaUltimoProyecto}");

            File.WriteAllText(_rutaArchivo, sb.ToString(), Encoding.UTF8);
        }
    }
}
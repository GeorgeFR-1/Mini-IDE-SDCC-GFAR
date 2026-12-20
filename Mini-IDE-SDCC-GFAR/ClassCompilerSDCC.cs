using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mini_IDE_SDCC_GFAR
{
    /// <summary>
    /// Servicio encargado de invocar cada compilador configurado (SDCC para .asm,
    /// Microchip XC8 para .hex y GCC para pruebas en PC) y devolver la salida textual.
    /// </summary>
    public class CompilerService
    {
        // =====================================================================
        // COMPILACION CON SDCC -> GENERA ARCHIVO .ASM
        // =====================================================================

        /// <summary>
        /// Compila el archivo fuente C hacia ensamblador (.asm) usando SDCC.
        /// </summary>
        public string GenerateAsmWithSdcc(string sourceFilePath, string mcu)
        {
            if (string.IsNullOrWhiteSpace(sourceFilePath) || !File.Exists(sourceFilePath))
                return "[ERROR - SDCC] El archivo fuente C no existe en la ruta especificada.";

            if (!string.Equals(Path.GetExtension(sourceFilePath), ".c", StringComparison.OrdinalIgnoreCase))
                return "[ERROR - SDCC] Seleccione una pestana con codigo fuente (.c) para generar el ensamblador (.asm).";

            string directory = Path.GetDirectoryName(sourceFilePath) ?? AppDomain.CurrentDomain.BaseDirectory;
            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(sourceFilePath);
            string asmFile = Path.Combine(directory, fileNameWithoutExt + ".asm");

            // SDCC requiere el identificador del microcontrolador en minusculas (ej. 18f2550)
            string sdccMcu = (mcu ?? "18f2550").Trim().ToLowerInvariant();

            // --use-non-free habilita cabeceras PIC; -S genera el .asm sin invocar ensamblador externo
            string arguments = $"--use-non-free -mpic16 -p{sdccMcu} -S -o\"{asmFile}\" \"{sourceFilePath}\"";

            return RunProcess("sdcc", arguments, directory, $"[SDCC - ASM] Generacion de archivo: {asmFile}");
        }

        // =====================================================================
        // COMPILACION CON MICROCHIP XC8 -> GENERA ARCHIVO .HEX
        // =====================================================================

        /// <summary>
        /// Compila el archivo fuente C hacia formato Intel HEX (.hex) usando Microchip XC8
        /// y la subcarpeta \xc8 del paquete DFP detectado por DependencyManager.
        /// </summary>
        public string GenerateHexWithXc8(string sourceFilePath, string mcu)
        {
            if (string.IsNullOrWhiteSpace(sourceFilePath) || !File.Exists(sourceFilePath))
                return "[ERROR - XC8] El archivo fuente C no existe en la ruta especificada.";

            if (!string.Equals(Path.GetExtension(sourceFilePath), ".c", StringComparison.OrdinalIgnoreCase))
                return "[ERROR - XC8] Seleccione la pestana del codigo fuente (.c), no un archivo ensamblador (.asm).";

            string directory = Path.GetDirectoryName(sourceFilePath) ?? AppDomain.CurrentDomain.BaseDirectory;
            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(sourceFilePath);
            string hexFile = Path.Combine(directory, fileNameWithoutExt + ".hex");

            // 1. Verificar disponibilidad del ejecutable xc8-cc.exe / xc8.exe
            if (!DependencyManager.CheckXc8(out string xc8Exe))
                return "[ERROR - XC8] No se encontro Microchip XC8 (xc8-cc.exe / xc8.exe) en el equipo.";

            // 2. Localizar la carpeta raiz \xc8 del paquete DFP que soporta el MCU seleccionado
            string chipModel = (mcu ?? "18F2550").Trim().ToUpperInvariant();
            string dfpXc8Path = DependencyManager.FindValidDfpInPacksFolder(chipModel);

            if (string.IsNullOrWhiteSpace(dfpXc8Path))
            {
                return $"[ERROR - DFP] No se encontro la subcarpeta \\xc8 con soporte para {chipModel} dentro de los paquetes instalados.";
            }

            // 3. Construir argumentos con -mcpu y -mdfp apuntando exactamente a ...\xc8
            string arguments = $"-mcpu={chipModel} -mdfp=\"{dfpXc8Path}\" -O2 -o\"{hexFile}\" \"{sourceFilePath}\"";
            string header = $"[XC8 - HEX] Generacion de archivo: {hexFile}\r\n[CMD - XC8] \"{xc8Exe}\" {arguments}";

            return RunProcess(xc8Exe, arguments, directory, header);
        }

        // =====================================================================
        // COMPILACION CON GCC -> PROCESAMIENTO EN ENTORNO PC
        // =====================================================================

        /// <summary>
        /// Ejecuta GCC sobre el archivo .asm indicado y genera un ejecutable de prueba para PC.
        /// </summary>
        public string CompileAsmWithGcc(string asmFilePath)
        {
            if (string.IsNullOrWhiteSpace(asmFilePath) || !File.Exists(asmFilePath))
                return "[ERROR - GCC] El archivo .asm seleccionado no existe.";

            string directory = Path.GetDirectoryName(asmFilePath) ?? AppDomain.CurrentDomain.BaseDirectory;
            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(asmFilePath);
            string outputFile = Path.Combine(directory, fileNameWithoutExt + "_gcc.exe");

            string arguments = $"\"{asmFilePath}\" -o \"{outputFile}\"";

            return RunProcess("gcc", arguments, directory, $"[GCC] Salida objetivo PC: {outputFile}");
        }

        // =====================================================================
        // EJECUCION GENERICA DE PROCESOS EXTERNOS
        // =====================================================================

        /// <summary>
        /// Ejecuta un comando externo capturando salida estandar y de error sin mostrar ventana de consola.
        /// </summary>
        private string RunProcess(string fileName, string arguments, string workingDirectory, string header)
        {
            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = arguments,
                WorkingDirectory = workingDirectory,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            try
            {
                using (Process proc = Process.Start(psi))
                {
                    if (proc == null)
                        return $"[ERROR - PROCESO] {header}\r\nNo se pudo iniciar: {fileName}";

                    string output = proc.StandardOutput.ReadToEnd();
                    string error = proc.StandardError.ReadToEnd();
                    proc.WaitForExit();

                    if (proc.ExitCode == 0)
                        return $"[OK] {header}\r\nCompletado correctamente.\r\n{output}".Trim();

                    return $"[ERROR] {header}\r\nCodigo de salida: {proc.ExitCode}\r\n{error}\r\n{output}".Trim();
                }
            }
            catch (Exception ex)
            {
                return $"[ERROR] {header}\r\nError al ejecutar {fileName}: {ex.Message}";
            }
        }
    }

}

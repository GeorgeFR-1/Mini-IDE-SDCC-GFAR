using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Mini_IDE_SDCC_GFAR
{
    /// <summary>
    /// Clase utilitaria encargada de verificar, diagnosticar y preparar las
    /// dependencias externas del entorno (SDCC, GCC, Microchip XC8 y paquete DFP),
    /// automatizando la configuracion para los estudiantes.
    /// </summary>
    public static class DependencyManager
    {
        // =====================================================================
        // CONSTANTES Y RUTAS DE CONFIGURACION
        // =====================================================================

        // Portal oficial de compiladores XC de Microchip
        private const string MicrochipCompilersUrl =
            "https://www.microchip.com/en-us/tools-resources/develop/mplab-xc-compilers";

        // Indice XML oficial del repositorio de paquetes DFP de Microchip
        private const string MicrochipPacksIndexUrl =
            "https://packs.download.microchip.com/index.idx";

        // Ruta oficial preferida para paquetes en Windows
        private const string MicrochipPacksRoot = @"C:\Program Files\Microchip\Packs";

        // Ruta alternativa en espacio de usuario cuando no hay permisos en Program Files
        private static string FallbackPacksRoot => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "IDE_SDCC_Mini",
            "Packs"
        );

        // Carpeta Descargas del usuario actual
        private static string UserDownloadsFolder => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            "Downloads"
        );

        // Ruta DFP configurada por el asistente o seleccionada manualmente en sesion
        public static string CustomDfpFolderPath { get; set; } = string.Empty;

        // =====================================================================
        // VERIFICACION GENERAL DE EJECUTABLES EN LINEA DE COMANDOS
        // =====================================================================

        /// <summary>
        /// Comprueba si un ejecutable responde al parametro "--version" en el entorno actual.
        /// </summary>
        public static bool CheckToolExists(string toolName)
        {
            if (string.IsNullOrWhiteSpace(toolName))
                return false;

            try
            {
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = toolName,
                    Arguments = "--version",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using (Process proc = Process.Start(psi))
                {
                    if (proc == null)
                        return false;

                    proc.WaitForExit(2000);
                    return proc.ExitCode == 0 || proc.ExitCode == 1;
                }
            }
            catch
            {
                return false;
            }
        }

        // =====================================================================
        // CHECK 1: SDCC (Generacion de ensamblador .asm)
        // =====================================================================

        /// <summary>
        /// Verifica si el compilador SDCC esta disponible en el sistema.
        /// </summary>
        public static bool CheckSdcc()
        {
            return CheckToolExists("sdcc");
        }

        /// <summary>
        /// Inicia la instalacion de SDCC mediante el gestor winget de Windows.
        /// </summary>
        public static string InstallSdccWithWinget()
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = "winget",
                    Arguments = "install -e --id SDCC.SDCC",
                    UseShellExecute = true
                };

                Process.Start(psi);
                return "[SDCC - INSTALADOR] Instalador lanzado mediante winget. Reinicie la aplicacion al finalizar.";
            }
            catch (Exception ex)
            {
                return $"[ERROR - SDCC] No se pudo iniciar la instalacion automatica: {ex.Message}";
            }
        }

        // =====================================================================
        // CHECK 2: GCC (Compilacion en entorno PC)
        // =====================================================================

        /// <summary>
        /// Verifica si el compilador GCC esta disponible en el PATH del sistema.
        /// </summary>
        public static bool CheckGcc()
        {
            return CheckToolExists("gcc");
        }

        /// <summary>
        /// Devuelve el diagnostico textual del estado de GCC.
        /// </summary>
        public static string DiagnoseGcc()
        {
            return CheckGcc()
                ? "[OK - GCC] Compilador gcc detectado en el PATH del sistema."
                : "[AVISO - GCC] No se detecto gcc en el PATH.";
        }

        // =====================================================================
        // CHECK 3: MICROCHIP XC8 (Generacion de codigo maquina .hex)
        // =====================================================================

        /// <summary>
        /// Localiza xc8-cc.exe o xc8.exe en PATH y en rutas habituales de Microchip.
        /// </summary>
        public static string FindXc8Executable()
        {
            string[] exeNames = { "xc8-cc.exe", "xc8.exe" };

            // 1. Revisar entradas de la variable de entorno PATH
            string pathEnv = Environment.GetEnvironmentVariable("PATH") ?? string.Empty;
            foreach (string folder in pathEnv.Split(';', StringSplitOptions.RemoveEmptyEntries))
            {
                foreach (string exe in exeNames)
                {
                    string candidate = Path.Combine(folder.Trim(), exe);
                    if (File.Exists(candidate))
                        return candidate;
                }
            }

            // 2. Revisar directorios estandar de instalacion en disco
            string[] roots =
            {
                @"C:\Program Files\Microchip",
                @"C:\Program Files (x86)\Microchip",
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Microchip"),
                @"D:\Microchip",
                @"E:\Microchip"
            };

            foreach (string root in roots.Where(Directory.Exists).Distinct(StringComparer.OrdinalIgnoreCase))
            {
                try
                {
                    string found = Directory.GetFiles(root, "xc8*.exe", SearchOption.AllDirectories)
                        .FirstOrDefault(f =>
                        {
                            string fileName = Path.GetFileName(f).ToLowerInvariant();
                            return fileName == "xc8-cc.exe" || fileName == "xc8.exe";
                        });

                    if (!string.IsNullOrWhiteSpace(found))
                        return found;
                }
                catch
                {
                    // Omitir carpetas restringidas por permisos
                }
            }

            return null;
        }

        /// <summary>
        /// Verifica si Microchip XC8 esta disponible y devuelve su ruta completa.
        /// </summary>
        public static bool CheckXc8(out string xc8ExecutablePath)
        {
            xc8ExecutablePath = FindXc8Executable();
            return !string.IsNullOrWhiteSpace(xc8ExecutablePath);
        }

        /// <summary>
        /// Genera un reporte diagnostico sobre la disponibilidad de Microchip XC8.
        /// </summary>
        public static string DiagnoseXc8Installation()
        {
            var sb = new StringBuilder();
            sb.AppendLine("=== DIAGNOSTICO DE MICROCHIP XC8 ===");

            string xc8Path = FindXc8Executable();
            if (!string.IsNullOrWhiteSpace(xc8Path))
            {
                sb.AppendLine($"[OK - DISCO] Ejecutable hallado: {xc8Path}");
                return sb.ToString();
            }

            sb.AppendLine("[AVISO - XC8] No se encontro xc8-cc.exe ni xc8.exe en PATH ni en carpetas estandar.");
            return sb.ToString();
        }

        /// <summary>
        /// Ejecuta un instalador local de XC8 si existe o abre el sitio oficial de Microchip.
        /// </summary>
        public static string StartXc8Installation()
        {
            string[] searchFolders =
            {
                UserDownloadsFolder,
                AppDomain.CurrentDomain.BaseDirectory
            };

            string localInstaller = searchFolders
                .Where(Directory.Exists)
                .SelectMany(folder =>
                {
                    try
                    {
                        return Directory.GetFiles(folder, "*xc8*.exe", SearchOption.TopDirectoryOnly);
                    }
                    catch
                    {
                        return Array.Empty<string>();
                    }
                })
                .OrderByDescending(File.GetLastWriteTime)
                .FirstOrDefault();

            if (!string.IsNullOrWhiteSpace(localInstaller) && File.Exists(localInstaller))
            {
                try
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = localInstaller,
                        UseShellExecute = true
                    });

                    return $"[XC8 - INSTALADOR] Se inicio el instalador local:\r\n{localInstaller}";
                }
                catch (Exception ex)
                {
                    return $"[ERROR - XC8] No se pudo ejecutar el instalador local: {ex.Message}";
                }
            }

            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = MicrochipCompilersUrl,
                    UseShellExecute = true
                });

                return "[XC8 - DESCARGA] Se abrio la pagina oficial de Microchip XC8.";
            }
            catch (Exception ex)
            {
                return $"[ERROR - XC8] No se pudo abrir el navegador: {ex.Message}";
            }
        }

        // =====================================================================
        // CHECK 4: PAQUETE DFP (Device Family Pack requerido por -mdfp en XC8)
        // =====================================================================

        /// <summary>
        /// Flujo guiado para el estudiante:
        /// 1. Verifica si el paquete DFP ya esta instalado con soporte para el MCU.
        /// 2. Descarga automaticamente el .atpack oficial en la carpeta Descargas.
        /// 3. Muestra rutas de origen y destino pidiendo permiso (Aceptar / Siguiente).
        /// 4. Extrae el paquete y configura la subcarpeta \xc8 para compilar a .hex.
        /// </summary>
        public static async Task<string> AutoPrepareDfpWizardAsync(
            IWin32Window owner,
            string chipModel = "18F2550",
            Action<string> onLog = null)
        {
            string normalizedChip = (chipModel ?? "18F2550").Trim().ToLowerInvariant();

            // 0. Comprobar si ya existe un paquete DFP valido instalado en el equipo
            string existingPack = FindValidDfpInPacksFolder(normalizedChip);
            if (!string.IsNullOrWhiteSpace(existingPack))
            {
                return $"[OK - DFP] Paquete DFP verificado y listo en:\r\n{existingPack}";
            }

            Directory.CreateDirectory(UserDownloadsFolder);

            // Determinar nombre oficial del paquete segun familia (PIC18F2550 -> PIC18Fxxxx_DFP)
            string targetPackName = GetRequiredPackName(normalizedChip);

            onLog?.Invoke($"[DESCARGA - DFP] Consultando version oficial de {targetPackName} en Microchip...");

            // 1. Obtener URL exacta y version desde el indice oficial de Microchip
            var packInfo = await ResolveLatestPackInfoAsync(targetPackName);
            string downloadedAtpackPath = FindExistingAtpackInDownloads(targetPackName);

            if (string.IsNullOrWhiteSpace(downloadedAtpackPath))
            {
                downloadedAtpackPath = Path.Combine(UserDownloadsFolder, packInfo.FileName);
                onLog?.Invoke($"[DESCARGA - DFP] Descargando automaticamente en Descargas:\r\n{downloadedAtpackPath}");

                bool downloadedOk = await DownloadFileWithBrowserHeadersAsync(packInfo.DownloadUrl, downloadedAtpackPath);

                if (!downloadedOk)
                {
                    // Respaldo: abrir la descarga directa en el navegador hacia Descargas
                    try
                    {
                        Process.Start(new ProcessStartInfo
                        {
                            FileName = packInfo.DownloadUrl,
                            UseShellExecute = true
                        });
                    }
                    catch (Exception ex)
                    {
                        return $"[ERROR - DFP] No se pudo iniciar la descarga en Descargas: {ex.Message}";
                    }

                    MessageBox.Show(
                        owner,
                        "Se inicio la descarga del paquete en su navegador hacia la carpeta:\n" +
                        $"{UserDownloadsFolder}\n\n" +
                        "Espere unos segundos a que termine la descarga del archivo .atpack y presione Aceptar (Siguiente).",
                        "Paso 1 de 2 - Esperando descarga en Descargas",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    downloadedAtpackPath = FindExistingAtpackInDownloads(targetPackName);
                    if (string.IsNullOrWhiteSpace(downloadedAtpackPath) || !File.Exists(downloadedAtpackPath))
                    {
                        return $"[AVISO - DFP] Aun no se detecta el archivo {packInfo.FileName} en:\r\n{UserDownloadsFolder}\r\n" +
                               "Verifique que la descarga haya finalizado y vuelva a ejecutar la verificacion.";
                    }
                }
            }

            onLog?.Invoke($"[OK - DESCARGA] Archivo listo en Descargas:\r\n{downloadedAtpackPath}");

            // 2. Determinar carpeta destino (Program Files si hay permisos, o carpeta de usuario)
            string destinoBase = GetDestinationPacksFolderWithFallback();
            string versionFolder = ExtractVersionFromFileName(Path.GetFileName(downloadedAtpackPath));
            string carpetaExtraccion = Path.Combine(destinoBase, $"Microchip.{targetPackName}", versionFolder);

            // 3. Solicitar permiso al estudiante mostrando ruta origen y ruta destino
            DialogResult permiso = MessageBox.Show(
                owner,
                $"El paquete de soporte para {chipModel.ToUpperInvariant()} se descargo correctamente.\n\n" +
                $"Ruta de descarga (Origen):\n{downloadedAtpackPath}\n\n" +
                $"Ruta de instalacion (Destino):\n{carpetaExtraccion}\n\n" +
                "Presione Aceptar (Siguiente) para otorgar permiso de extraccion y configurar el compilador.",
                "Paso 1 de 2 - Permiso de instalacion DFP",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question
            );

            if (permiso != DialogResult.OK)
            {
                return $"[AVISO - DFP] Instalacion pausada por el usuario. Archivo conservado en:\r\n{downloadedAtpackPath}";
            }

            // 4. Descomprimir el paquete .atpack y resolver la subcarpeta exacta \xc8
            try
            {
                onLog?.Invoke($"[INSTALANDO - DFP] Extrayendo paquete en:\r\n{carpetaExtraccion}");

                await Task.Run(() =>
                {
                    if (Directory.Exists(carpetaExtraccion))
                        Directory.Delete(carpetaExtraccion, recursive: true);

                    Directory.CreateDirectory(carpetaExtraccion);
                    ZipFile.ExtractToDirectory(downloadedAtpackPath, carpetaExtraccion);
                });

                string resolvedXc8Folder = ResolveXc8RootFromPath(carpetaExtraccion, normalizedChip) ?? carpetaExtraccion;
                CustomDfpFolderPath = resolvedXc8Folder;

                MessageBox.Show(
                    owner,
                    "Paquete de soporte DFP instalado y configurado correctamente.\n\n" +
                    $"Ruta configurada para XC8 (-mdfp):\n{resolvedXc8Folder}\n\n" +
                    "Presione Aceptar (Finalizar) para continuar y compilar su proyecto.",
                    "Paso 2 de 2 - Configuracion completada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return $"[OK - DFP] Paquete instalado y listo en:\r\n{resolvedXc8Folder}";
            }
            catch (Exception ex)
            {
                return $"[ERROR - DFP] No se pudo descomprimir el paquete en {carpetaExtraccion}: {ex.Message}";
            }
        }

        /// <summary>
        /// Alias compatible con CompilerService para obtener la carpeta raiz \xc8 del DFP.
        /// </summary>
        public static string FindDeviceSupportPack(string chipModel)
        {
            return FindValidDfpInPacksFolder(chipModel);
        }

        /// <summary>
        /// Localiza la carpeta raiz \xc8 del paquete DFP que contiene el archivo
        /// de definicion del microcontrolador (por ejemplo, pic\dat\ini\18f2550.ini).
        /// </summary>
        public static string FindValidDfpInPacksFolder(string chipModel)
        {
            string normalizedChip = (chipModel ?? "18F2550").Trim().ToLowerInvariant();

            // 1. Verificar si existe una ruta DFP asignada manualmente o por el asistente
            if (!string.IsNullOrWhiteSpace(CustomDfpFolderPath))
            {
                string resolvedCustom = ResolveXc8RootFromPath(CustomDfpFolderPath, normalizedChip);
                if (!string.IsNullOrWhiteSpace(resolvedCustom))
                    return resolvedCustom;
            }

            // 2. Buscar el archivo <mcu>.ini en las carpetas de paquetes y subir hasta su raiz \xc8
            var rootsToCheck = new List<string>
            {
                FallbackPacksRoot,
                MicrochipPacksRoot,
                @"C:\Microchip\Packs",
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".mchp_packs")
            };

            foreach (string root in rootsToCheck.Where(Directory.Exists).Distinct(StringComparer.OrdinalIgnoreCase))
            {
                try
                {
                    var iniFiles = Directory.GetFiles(root, $"{normalizedChip}.ini", SearchOption.AllDirectories)
                        .OrderByDescending(f => f, StringComparer.OrdinalIgnoreCase);

                    foreach (string iniFile in iniFiles)
                    {
                        string xc8Root = ExtractXc8AncestorDirectory(iniFile, normalizedChip);
                        if (!string.IsNullOrWhiteSpace(xc8Root))
                            return xc8Root;
                    }
                }
                catch
                {
                    // Ignorar carpetas sin permisos de lectura
                }
            }

            return null;
        }

        /// <summary>
        /// Permite al usuario seleccionar manualmente la carpeta del paquete DFP si lo desea.
        /// </summary>
        public static string SelectDeviceSupportPackFolder(IWin32Window owner, string chipModel = "18F2550")
        {
            string normalizedChip = (chipModel ?? "18F2550").Trim().ToLowerInvariant();

            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                fbd.Description = "Seleccione la carpeta del paquete DFP (ejemplo: 1.8.178 o su subcarpeta xc8)";
                fbd.ShowNewFolderButton = false;

                if (fbd.ShowDialog(owner) == DialogResult.OK && Directory.Exists(fbd.SelectedPath))
                {
                    string resolved = ResolveXc8RootFromPath(fbd.SelectedPath, normalizedChip) ?? fbd.SelectedPath;
                    CustomDfpFolderPath = resolved;
                    return $"[OK - DFP] Carpeta DFP configurada manualmente:\r\n{CustomDfpFolderPath}";
                }

                return "[AVISO - DFP] No se selecciono ninguna carpeta DFP.";
            }
        }

        // =====================================================================
        // METODOS AUXILIARES PRIVADOS PARA RESOLUCION DE PAQUETES Y DESCARGAS
        // =====================================================================

        /// <summary>
        /// Normaliza cualquier ruta dentro del paquete DFP (carpeta de version, \xc8 o subcarpeta interna)
        /// devolviendo exactamente el directorio \xc8 requerido por el parametro -mdfp de XC8.
        /// </summary>
        private static string ResolveXc8RootFromPath(string folder, string normalizedChip)
        {
            if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder))
                return null;

            // Caso A: La ruta ya es la carpeta \xc8 (contiene pic\dat\ini\<chip>.ini)
            string directIni = Path.Combine(folder, "pic", "dat", "ini", $"{normalizedChip}.ini");
            if (File.Exists(directIni))
                return folder;

            // Caso B: La ruta es la carpeta de version (ej. ...\1.8.178) y contiene \xc8
            string nestedXc8 = Path.Combine(folder, "xc8");
            string nestedIni = Path.Combine(nestedXc8, "pic", "dat", "ini", $"{normalizedChip}.ini");
            if (File.Exists(nestedIni))
                return nestedXc8;

            // Caso C: La ruta apunta a una subcarpeta mas profunda (ej. ...\xc8\pic\dat\ini)
            return ExtractXc8AncestorDirectory(folder, normalizedChip);
        }

        /// <summary>
        /// Recorre los directorios superiores desde una ruta interna hasta localizar
        /// la carpeta llamada "xc8" que contiene pic\dat\ini\<chip>.ini.
        /// </summary>
        private static string ExtractXc8AncestorDirectory(string path, string normalizedChip)
        {
            DirectoryInfo current = File.Exists(path)
                ? Directory.GetParent(path)
                : new DirectoryInfo(path);

            while (current != null)
            {
                if (string.Equals(current.Name, "xc8", StringComparison.OrdinalIgnoreCase))
                {
                    string expectedIni = Path.Combine(current.FullName, "pic", "dat", "ini", $"{normalizedChip}.ini");
                    if (File.Exists(expectedIni))
                        return current.FullName;
                }
                current = current.Parent;
            }

            return null;
        }

        /// <summary>
        /// Devuelve el nombre oficial del paquete DFP segun la familia del microcontrolador.
        /// </summary>
        private static string GetRequiredPackName(string normalizedChip)
        {
            if (normalizedChip.StartsWith("16f", StringComparison.OrdinalIgnoreCase))
                return "PIC16Fxxx_DFP";

            // PIC18F2550, PIC18F4550 y PIC18F4520 pertenecen a PIC18Fxxxx_DFP
            return "PIC18Fxxxx_DFP";
        }

        /// <summary>
        /// Consulta el indice oficial de Microchip para obtener la URL y version mas reciente,
        /// usando la version verificada 1.8.178 como respaldo.
        /// </summary>
        private static async Task<(string DownloadUrl, string FileName)> ResolveLatestPackInfoAsync(string packName)
        {
            const string fallbackVersion = "1.8.178";
            string fallbackFile = $"Microchip.{packName}.{fallbackVersion}.atpack";
            string fallbackUrl = $"https://packs.download.microchip.com/{fallbackFile}";

            try
            {
                using (HttpClient client = CreateConfiguredHttpClient())
                {
                    string xmlText = await client.GetStringAsync(MicrochipPacksIndexUrl);
                    XDocument doc = XDocument.Parse(xmlText);

                    var latestEntry = doc.Descendants("pdsc")
                        .Where(x => string.Equals((string)x.Attribute("vendor"), "Microchip", StringComparison.OrdinalIgnoreCase)
                                 && string.Equals((string)x.Attribute("name"), packName, StringComparison.OrdinalIgnoreCase))
                        .Select(x => new
                        {
                            Url = ((string)x.Attribute("url") ?? "https://packs.download.microchip.com/").TrimEnd('/'),
                            Version = (string)x.Attribute("version") ?? fallbackVersion
                        })
                        .OrderByDescending(x => ParseVersionSafe(x.Version))
                        .FirstOrDefault();

                    if (latestEntry != null)
                    {
                        string fileName = $"Microchip.{packName}.{latestEntry.Version}.atpack";
                        string fullUrl = $"{latestEntry.Url}/{fileName}";
                        return (fullUrl, fileName);
                    }
                }
            }
            catch
            {
                // Si index.idx no responde, emplear la URL oficial verificada 1.8.178
            }

            return (fallbackUrl, fallbackFile);
        }

        /// <summary>
        /// Descarga el paquete utilizando encabezados estandar de navegador y valida cabecera ZIP.
        /// </summary>
        private static async Task<bool> DownloadFileWithBrowserHeadersAsync(string url, string destinationFile)
        {
            try
            {
                using (HttpClient client = CreateConfiguredHttpClient())
                {
                    byte[] bytes = await client.GetByteArrayAsync(url);

                    // Verificar firma ZIP ('P','K') para descartar respuestas HTML de error
                    if (bytes == null || bytes.Length < 1024 || bytes[0] != 0x50 || bytes[1] != 0x4B)
                        return false;

                    await File.WriteAllBytesAsync(destinationFile, bytes);
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Crea un HttpClient configurado con User-Agent y descompresion HTTP.
        /// </summary>
        private static HttpClient CreateConfiguredHttpClient()
        {
            var handler = new HttpClientHandler
            {
                AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate | DecompressionMethods.Brotli,
                AllowAutoRedirect = true
            };

            var client = new HttpClient(handler)
            {
                Timeout = TimeSpan.FromMinutes(3)
            };

            client.DefaultRequestHeaders.UserAgent.ParseAdd(
                "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/128.0.0.0 Safari/537.36"
            );
            client.DefaultRequestHeaders.Accept.ParseAdd("*/*");

            return client;
        }

        /// <summary>
        /// Busca si el archivo .atpack ya existe en la carpeta del ejecutable o en Descargas.
        /// </summary>
        private static string FindExistingAtpackInDownloads(string packName)
        {
            string[] folders =
            {
                AppDomain.CurrentDomain.BaseDirectory,
                UserDownloadsFolder
            };

            foreach (string folder in folders)
            {
                if (!Directory.Exists(folder))
                    continue;

                string found = Directory.GetFiles(folder, $"*{packName}*.atpack", SearchOption.TopDirectoryOnly)
                    .Where(f => new FileInfo(f).Length > 1024)
                    .OrderByDescending(File.GetLastWriteTime)
                    .FirstOrDefault();

                if (!string.IsNullOrWhiteSpace(found))
                    return found;
            }

            return null;
        }

        /// <summary>
        /// Determina la carpeta destino con permisos de escritura (Program Files o LocalAppData).
        /// </summary>
        private static string GetDestinationPacksFolderWithFallback()
        {
            try
            {
                Directory.CreateDirectory(MicrochipPacksRoot);
                string probe = Path.Combine(MicrochipPacksRoot, ".probe.tmp");
                File.WriteAllText(probe, "ok");
                File.Delete(probe);
                return MicrochipPacksRoot;
            }
            catch
            {
                Directory.CreateDirectory(FallbackPacksRoot);
                return FallbackPacksRoot;
            }
        }

        /// <summary>
        /// Extrae el numero de version a partir del nombre del archivo .atpack.
        /// </summary>
        private static string ExtractVersionFromFileName(string fileName)
        {
            string withoutExt = Path.GetFileNameWithoutExtension(fileName);
            int idx = withoutExt.IndexOf("_DFP.", StringComparison.OrdinalIgnoreCase);
            if (idx >= 0 && idx + 5 < withoutExt.Length)
                return withoutExt.Substring(idx + 5);

            return "1.0.0";
        }

        /// <summary>
        /// Convierte una cadena de version en objeto Version de forma segura para ordenamiento.
        /// </summary>
        private static Version ParseVersionSafe(string versionText)
        {
            return Version.TryParse(versionText, out Version v) ? v : new Version(0, 0, 0);
        }
    }

}

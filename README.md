# Mini-IDE-SDCC-GFAR

Entorno de desarrollo integrado (Mini-IDE) de escritorio en C# (.NET 8.0 Windows Forms) para la gestión y compilación de proyectos con **SDCC** (*Small Device C Compiler*), con análisis léxico basado en Autómatas Finitos Deterministas (AFD).

## Requisitos
- Windows 10 u 11
- [.NET 8.0 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/8.0) (para ejecutar) o **Visual Studio 2022+** (para compilar)
- [SDCC](https://sdcc.sourceforge.net/) instalado en el sistema

## Cómo ejecutarlo
1. Clona el repositorio:
   `git clone https://github.com/GeorgeFR-1/Mini-IDE-SDCC-GFAR.git`
2. Abre `Mini-IDE-SDCC-GFAR.slnx` en Visual Studio.
3. Compila y ejecuta con `F5` (o `Ctrl + F5`).
4. En **Configuración**, indica la ruta de tu compilador SDCC si no se detecta automáticamente.

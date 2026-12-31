<div align="center">
  <img src="assets/icons/proteger-pdf.png" alt="Proteger Pdf" width="112" height="112" />
  <h1>Proteger Pdf</h1>
  <p><strong>Aplicación de escritorio multiplataforma para proteger documentos PDF con contraseña y permisos granulares.</strong></p>
  <p>Construida con <strong>Avalonia UI 12</strong>, <strong>.NET 10</strong> y librerías <strong>100% gratuitas bajo licencia MIT</strong> — sin dependencias comerciales como Telerik o Aspose.</p>

  <p>
    <a href="https://github.com/CAEBB-DEV/proteger-pdf/actions/workflows/ci.yml">
      <img src="https://github.com/CAEBB-DEV/proteger-pdf/actions/workflows/ci.yml/badge.svg" alt="CI" />
    </a>
    <a href="https://github.com/CAEBB-DEV/proteger-pdf/actions/workflows/release.yml">
      <img src="https://github.com/CAEBB-DEV/proteger-pdf/actions/workflows/release.yml/badge.svg" alt="Release & Installers" />
    </a>
    <a href="https://github.com/CAEBB-DEV/proteger-pdf/releases/latest">
      <img src="https://img.shields.io/github/v/release/CAEBB-DEV/proteger-pdf?label=release" alt="Latest Release" />
    </a>
    <img src="https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white" alt=".NET 10" />
    <img src="https://img.shields.io/badge/Avalonia-12.2.2-8B44AC" alt="Avalonia 12.2.2" />
    <a href="LICENSE">
      <img src="https://img.shields.io/badge/License-MIT-green.svg" alt="License: MIT" />
    </a>
  </p>

  <p>
    <img src="https://img.shields.io/badge/Windows-x64-0078D4?logo=windows&logoColor=white" alt="Windows x64" />
    <img src="https://img.shields.io/badge/macOS-arm64%20%7C%20x64-000000?logo=apple&logoColor=white" alt="macOS arm64 | x64" />
    <img src="https://img.shields.io/badge/Linux-.deb%20%7C%20AppImage-FCC624?logo=linux&logoColor=black" alt="Linux .deb | AppImage" />
  </p>
</div>

---

## Tabla de contenidos

- [Características](#-características)
- [Descarga e instalación](#-descarga-e-instalación)
- [Guía de uso](#-guía-de-uso)
- [Arquitectura y estructura del proyecto](#-arquitectura-y-estructura-del-proyecto)
- [Stack tecnológico y licencias (100% MIT)](#-stack-tecnológico-y-licencias-100-mit)
- [Desarrollo local y depuración](#-desarrollo-local-y-depuración)
- [Publicación y generación de instaladores (CI/CD)](#-publicación-y-generación-de-instaladores-cicd)
- [Contribución](#-contribución)
- [Licencia](#-licencia)

---

## ✨ Características

- **Carga intuitiva de archivos**: haz clic en el área superior o usa **arrastrar y soltar** (*drag & drop*).
- **Validación real del documento**: comprueba la extensión `.pdf` y verifica que el archivo pueda abrirse antes de habilitar las opciones.
- **Bloqueo de apertura**: cifra el PDF con una contraseña de usuario personalizada.
- **Bloqueo de modificación**: genera automáticamente una contraseña de propietario criptográficamente segura (`RandomNumberGenerator`, 16 caracteres alfanuméricos) para restringir la edición, el ensamblado, las anotaciones y el llenado de formularios.
- **Permisos granulares** al bloquear la modificación:
  - **Permitir impresión** eligiendo entre **Baja Calidad** o **Alta Calidad**.
  - **Permitir copia del contenido** del documento (extracción de texto e imágenes).
- **Guardado seguro y atómico**: si decides sobrescribir el archivo origen, escribe primero en un archivo temporal en el mismo directorio y reemplaza atómicamente para evitar corrupción.
- **Tema Claro / Oscuro persistente**: alterna el tema desde la barra de título personalizada (icono luna/sol); la preferencia se guarda entre sesiones en `ApplicationData/ProtegerPdf/theme.txt`.
- **Barra de título personalizada multiplataforma**: ícono de la aplicación a la izquierda, título centrado y botones de tema, minimizar y cerrar a la derecha.
- **Apertura rápida al finalizar**: ofrece abrir el PDF protegido con el visor predeterminado del sistema operativo (`UseShellExecute` en Windows, `open` en macOS, `xdg-open` en Linux).
- **100% offline y privado**: ningún archivo sale de tu equipo.

---

## 📥 Descarga e instalación

Descarga el instalador correspondiente a tu sistema operativo desde la sección de [Releases](https://github.com/CAEBB-DEV/proteger-pdf/releases/latest). Todas las versiones incluyen el archivo `SHA256SUMS.txt` para verificar la integridad de la descarga.

### Windows (x64)

- **Instalador (recomendado)**: `ProtegerPdf-<version>-win-x64-setup.exe`
  - Asistente en Español / Inglés (Inno Setup 6).
  - Crea accesos directos en el Menú Inicio y, opcionalmente, en el Escritorio.
  - No requiere tener instalado el runtime de .NET 10.
- **Versión portable**: `ProtegerPdf-<version>-win-x64-portable.zip`
  - Descomprime en cualquier carpeta y ejecuta `ProtegerPdf.Desktop.exe`.

### macOS (Apple Silicon e Intel)

- **Apple Silicon (M1 / M2 / M3 / M4)**: `ProtegerPdf-<version>-macos-arm64.dmg`
- **Intel (x64)**: `ProtegerPdf-<version>-macos-x64.dmg`

1. Abre el archivo `.dmg` y arrastra **Proteger Pdf.app** a la carpeta **Aplicaciones**.
2. La aplicación utiliza firma *ad-hoc* (sin certificado pago de Apple Developer). Si macOS Gatekeeper muestra una advertencia la primera vez, ejecuta en Terminal:

```bash
xattr -cr "/Applications/Proteger Pdf.app"
```

### Linux (x64)

- **Debian / Ubuntu / Linux Mint / Pop!_OS (`.deb`)**:

```bash
sudo apt install ./ProtegerPdf-<version>-linux-x64.deb
```

  Instala la aplicación en `/opt/proteger-pdf`, el comando `proteger-pdf` en `/usr/bin/`, el lanzador `.desktop` y el ícono en `hicolor`.

- **Portable universal (`.AppImage`)**:

```bash
chmod +x ProtegerPdf-<version>-linux-x64.AppImage
./ProtegerPdf-<version>-linux-x64.AppImage
```

---

## 🚀 Guía de uso

1. Abre **Proteger Pdf**.
2. Haz clic en la zona **«Arrastrar o Seleccionar Documento»** o arrastra un archivo `.pdf` dentro de ella.
3. Activa una o ambas opciones según lo que necesites:
   - **Bloquear apertura del Documento**: ingresa la contraseña que se solicitará para abrir el PDF.
   - **Bloquear modificación del Documento**: opcionalmente habilita:
     - **Permitir Impresión** y selecciona **Baja Calidad** o **Alta Calidad**.
     - **Permitir copia del contenido del Documento**.
4. Haz clic en **Proteger Documento** y elige la ubicación y el nombre del archivo de salida.
5. Cuando aparezca la confirmación, selecciona **Sí** para abrir el PDF protegido inmediatamente o **No** para finalizar.
6. Puedes pulsar **Cancelar** para limpiar el formulario o el icono de **luna / sol** en la esquina superior derecha para cambiar entre modo claro y oscuro.

---

## 🏗 Arquitectura y estructura del proyecto

```mermaid
flowchart LR
  UI["ProtegerPdf.Desktop (Avalonia 12 + MVVM)"] --> Core["ProtegerPdf.Core (Dominio + Validación)"]
  Core --> PdfSharp["PDFsharp 6.2.4 (MIT)"]
  Tests["ProtegerPdf.Core.Tests (xUnit)"] --> Core
  UI --> Theme["ThemeService (Light / Dark)"]
  UI --> Platform["StorageProvider / Dialogs / OS Launcher"]
```

```text
proteger-pdf/
├── .github/
│   └── workflows/
│       ├── ci.yml                         # Compilación y pruebas en Ubuntu, Windows y macOS
│       └── release.yml                    # Generación de instaladores y publicación en Releases
├── .vscode/
│   ├── extensions.json                    # Extensiones recomendadas (.NET, C#, Avalonia)
│   ├── launch.json                        # Perfiles de depuración Debug / Release / Attach
│   └── tasks.json                         # Tareas build, build-release, test y clean
├── assets/
│   ├── icons/
│   │   ├── proteger-pdf.icns              # Ícono para macOS
│   │   ├── proteger-pdf.ico               # Ícono multi-tamaño para Windows
│   │   └── proteger-pdf.png               # Ícono PNG 256×256 para Linux y UI
│   └── packaging/
│       ├── linux/proteger-pdf.desktop     # Entrada freedesktop para Linux
│       ├── macos/Info.plist               # Metadatos del bundle .app de macOS
│       └── windows/ProtegerPdf.iss        # Script de instalador Inno Setup 6
├── scripts/
│   ├── package-linux.sh                   # Empaquetado .deb y .AppImage
│   └── package-macos.sh                   # Empaquetado .app (firma ad-hoc) y .dmg
├── src/
│   ├── ProtegerPdf.Core/                  # Lógica de dominio, validación y motor PDF
│   │   ├── Models/
│   │   │   ├── PdfProtectionOptions.cs
│   │   │   ├── PdfProtectionResult.cs
│   │   │   └── PrintQuality.cs
│   │   ├── Services/
│   │   │   ├── IPdfProtectionService.cs
│   │   │   └── PdfSharpProtectionService.cs
│   │   └── Validation/
│   │       └── PdfProtectionValidator.cs
│   └── ProtegerPdf.Desktop/               # Interfaz Avalonia 12 + MVVM
│       ├── Assets/
│       │   ├── app-icon.ico
│       │   └── app-icon.png
│       ├── Services/
│       │   ├── DialogService.cs
│       │   ├── FileDialogService.cs
│       │   ├── FileLauncherService.cs
│       │   ├── IDialogService.cs
│       │   ├── IFileDialogService.cs
│       │   ├── IFileLauncherService.cs
│       │   ├── IThemeService.cs
│       │   └── ThemeService.cs
│       ├── Styles/
│       │   ├── AppStyles.axaml
│       │   └── AppTheme.axaml             # ThemeDictionaries Light / Dark
│       ├── ViewModels/
│       │   ├── MainWindowViewModel.cs
│       │   ├── PrintQualityOption.cs
│       │   └── ViewModelBase.cs
│       ├── Views/
│       │   ├── MainWindow.axaml
│       │   ├── MainWindow.axaml.cs
│       │   ├── MessageDialogWindow.axaml
│       │   └── MessageDialogWindow.axaml.cs
│       ├── App.axaml
│       ├── App.axaml.cs
│       ├── Program.cs
│       └── app.manifest
├── tests/
│   └── ProtegerPdf.Core.Tests/
│       ├── PdfProtectionValidatorTests.cs
│       └── PdfSharpProtectionServiceTests.cs
├── Directory.Build.props
├── Directory.Packages.props               # Central Package Management + pinning transitivo
├── ProtegerPdf.slnx                       # Solución XML de .NET 10
├── global.json
├── LICENSE
└── README.md
```

---

## 📦 Stack tecnológico y licencias (100% MIT)

| Paquete | Versión | Licencia | Propósito |
| :--- | :--- | :--- | :--- |
| `Avalonia` | `12.2.2` | MIT | Framework de UI multiplataforma |
| `Avalonia.Desktop` | `12.2.2` | MIT | Backend nativo para Windows, macOS y Linux |
| `Avalonia.Themes.Fluent` | `12.2.2` | MIT | Tema visual Fluent con variantes `Light` / `Dark` |
| `Avalonia.Fonts.Inter` | `12.2.2` | MIT | Tipografía Inter multiplataforma |
| `CommunityToolkit.Mvvm` | `8.4.2` | MIT | Patrón MVVM (`ObservableProperty`, `RelayCommand`) |
| `Microsoft.Extensions.DependencyInjection` | `10.0.16` | MIT | Contenedor de inyección de dependencias |
| `PDFsharp` | `6.2.4` | MIT | Lectura, cifrado AES y gestión de permisos PDF |
| `System.Security.Cryptography.Pkcs` | `10.0.16` | MIT | *Pinning* transitivo para resolver `NU1902` / `NU1903` |
| `Microsoft.NET.Test.Sdk` | `18.13.0` | MIT | Runner de pruebas de .NET |
| `xunit` / `xunit.runner.visualstudio` | `2.9.3` / `3.1.5` | Apache-2.0 | Pruebas unitarias y de integración |

> [!WARNING]
> **`PDFsharp` está fijado deliberadamente en `6.2.4` (licencia MIT).**
> No actualices a `6.5.0+`, ya que las versiones posteriores cambiaron a una licencia dual **AGPL-3.0 / Comercial**.

---

## 🛠 Desarrollo local y depuración

### Requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (`10.0.100` o superior).
- (Opcional) [Visual Studio Code](https://code.visualstudio.com/) con las extensiones recomendadas en `.vscode/extensions.json`.

### Comandos principales

```bash
# Restaurar dependencias
dotnet restore ProtegerPdf.slnx

# Compilar en Debug o Release
dotnet build ProtegerPdf.slnx -c Debug
dotnet build ProtegerPdf.slnx -c Release

# Ejecutar pruebas (25 pruebas unitarias y de integración)
dotnet test ProtegerPdf.slnx -c Release

# Ejecutar la aplicación
dotnet run --project src/ProtegerPdf.Desktop/ProtegerPdf.Desktop.csproj
```

### Depurar en VS Code

1. Abre la carpeta del repositorio en VS Code e instala las extensiones recomendadas.
2. Ve a **Ejecutar y depurar** (`Ctrl+Shift+D`).
3. Selecciona **`ProtegerPdf.Desktop (Debug)`** (o `Release`) y presiona **F5**.

### Empaquetar manualmente desde línea de comandos

```bash
# Publicación self-contained (ejemplo Linux x64)
dotnet publish src/ProtegerPdf.Desktop/ProtegerPdf.Desktop.csproj \
  -c Release -r linux-x64 --self-contained true -o publish/linux-x64

# Generar .deb y .AppImage en dist/
./scripts/package-linux.sh 1.0.0 publish/linux-x64 dist
```

En macOS puedes ejecutar `./scripts/package-macos.sh 1.0.0 osx-arm64 publish/osx-arm64 dist`, y en Windows compilar `assets/packaging/windows/ProtegerPdf.iss` con Inno Setup 6 (`ISCC.exe`).

---

## ⚙ Publicación y generación de instaladores (CI/CD)

El repositorio incluye dos flujos de **GitHub Actions**:

- **[`ci.yml`](.github/workflows/ci.yml)**: compila y ejecuta las pruebas en **Ubuntu**, **Windows** y **macOS** en cada `push` o `pull_request` hacia `main`.
- **[`release.yml`](.github/workflows/release.yml)**: ejecuta las pruebas, compila los binarios *self-contained* y genera automáticamente:
  - `ProtegerPdf-<version>-win-x64-setup.exe` (instalador Inno Setup)
  - `ProtegerPdf-<version>-win-x64-portable.zip` (Windows portable)
  - `ProtegerPdf-<version>-macos-arm64.dmg` (macOS Apple Silicon)
  - `ProtegerPdf-<version>-macos-x64.dmg` (macOS Intel)
  - `ProtegerPdf-<version>-linux-x64.deb` (Debian / Ubuntu)
  - `ProtegerPdf-<version>-linux-x64.AppImage` (Linux portable)
  - `SHA256SUMS.txt` (sumas de verificación SHA-256)

### Cómo generar una nueva versión

**Opción A — Automática mediante etiqueta (*tag*)**:

```bash
git tag v1.0.0
git push origin v1.0.0
```

Esto ejecuta el workflow y publica automáticamente la **GitHub Release** con todos los instaladores adjuntos.

**Opción B — Manual desde GitHub**:

1. Ve a la pestaña **Actions** → **Release & Installers**.
2. Haz clic en **Run workflow**.
3. Indica la versión (por ejemplo `1.0.0`) y marca `create_release` si deseas publicar una Release; si lo dejas desmarcado, los instaladores quedarán disponibles como artefactos descargables de esa ejecución.

---

## 🤝 Contribución

1. Haz un fork del repositorio y crea una rama desde `main` (`git checkout -b feat/mi-mejora`).
2. Asegúrate de mantener **0 advertencias y 0 errores** (`dotnet build ProtegerPdf.slnx -c Release`) y todas las pruebas en verde (`dotnet test ProtegerPdf.slnx -c Release`).
3. No incorpores dependencias con licencias incompatibles con **MIT** (evitar AGPL/GPL o librerías comerciales).
4. Abre un *Pull Request* describiendo claramente el cambio.

---

## 📄 Licencia

Distribuido bajo la licencia [MIT](LICENSE). Copyright © 2026 ProtegerPdf Contributors.

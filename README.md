# ProtegerPdf

Aplicación de escritorio multiplataforma (**Windows, macOS y Linux**) para proteger documentos PDF con contraseña de apertura y restricciones de modificación, impresión y copia.

Reemplaza la versión original basada en WinForms + Telerik + Aspose.PDF por una solución limpia con **Avalonia UI**, **.NET 10** y librerías **100% gratuitas bajo licencia MIT**.

## Funcionalidades

- Carga de documentos PDF mediante clic en el área de selección o **arrastrar y soltar** (*drag & drop*).
- Validación de extensión `.pdf` y lectura real del documento antes de habilitar las opciones.
- **Bloqueo de apertura del documento** con contraseña de usuario.
- **Bloqueo de modificación del documento** con contraseña de propietario generada automáticamente de forma criptográfica (`RandomNumberGenerator`, 16 caracteres alfanuméricos).
- Permisos granulares cuando se bloquea la modificación:
  - **Permitir impresión** con selección de calidad (**Baja Calidad** o **Alta Calidad**).
  - **Permitir copia del contenido del documento** (extracción y accesibilidad).
- Guardado seguro en cualquier ruta (incluyendo reemplazo atómico si se sobrescribe el archivo origen).
- Apertura opcional del archivo protegido en el visor predeterminado del sistema operativo (`UseShellExecute` en Windows, `open` en macOS, `xdg-open` en Linux).
- Mismos íconos de la aplicación original en formato `.ico`, `.png` y `.icns`.

## Dependencias (todas MIT)

| Paquete | Versión | Licencia | Uso |
| :--- | :--- | :--- | :--- |
| `Avalonia` | `12.2.2` | MIT | Framework de UI multiplataforma |
| `Avalonia.Desktop` | `12.2.2` | MIT | Backend de escritorio Windows/macOS/Linux |
| `Avalonia.Themes.Fluent` | `12.2.2` | MIT | Tema visual Fluent |
| `Avalonia.Fonts.Inter` | `12.2.2` | MIT | Tipografía Inter multiplataforma |
| `CommunityToolkit.Mvvm` | `8.4.2` | MIT | MVVM (`ObservableProperty`, `RelayCommand`) |
| `Microsoft.Extensions.DependencyInjection` | `10.0.16` | MIT | Inyección de dependencias |
| `PDFsharp` | `6.2.4` | MIT | Lectura y cifrado/permisos PDF |
| `xunit` / `xunit.runner.visualstudio` / `Microsoft.NET.Test.Sdk` | `2.9.3` / `3.1.5` / `18.13.0` | Apache-2.0 / MIT | Pruebas unitarias e integración |

> [!WARNING]
> **`PDFsharp` está fijado deliberadamente en `6.2.4` (licencia MIT).**
> No actualizar a `6.5.0+`, ya que las versiones posteriores cambiaron a licencia dual AGPL-3.0 / Comercial.

## Estructura del proyecto

```text
proteger-pdf/
├── ProtegerPdf.slnx
├── global.json
├── Directory.Build.props
├── Directory.Packages.props
├── LICENSE
├── .editorconfig
├── .gitignore
├── README.md
├── assets/
│   ├── icons/
│   │   ├── proteger-pdf.ico
│   │   ├── proteger-pdf.png
│   │   └── proteger-pdf.icns
│   └── packaging/
│       ├── linux/proteger-pdf.desktop
│       └── macos/Info.plist
├── src/
│   ├── ProtegerPdf.Core/
│   │   ├── Models/
│   │   │   ├── PdfProtectionOptions.cs
│   │   │   ├── PdfProtectionResult.cs
│   │   │   └── PrintQuality.cs
│   │   ├── Services/
│   │   │   ├── IPdfProtectionService.cs
│   │   │   └── PdfSharpProtectionService.cs
│   │   └── Validation/
│   │       └── PdfProtectionValidator.cs
│   └── ProtegerPdf.Desktop/
│       ├── Assets/
│       │   ├── app-icon.ico
│       │   └── app-icon.png
│       ├── Services/
│       │   ├── DialogService.cs
│       │   ├── FileDialogService.cs
│       │   ├── FileLauncherService.cs
│       │   ├── IDialogService.cs
│       │   ├── IFileDialogService.cs
│       │   └── IFileLauncherService.cs
│       ├── Styles/
│       │   └── AppStyles.axaml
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
└── tests/
    └── ProtegerPdf.Core.Tests/
        ├── PdfProtectionValidatorTests.cs
        └── PdfSharpProtectionServiceTests.cs
```

## Compilar, probar y ejecutar

```bash
# Restaurar dependencias
dotnet restore ProtegerPdf.slnx

# Compilar en Release
dotnet build ProtegerPdf.slnx -c Release

# Ejecutar pruebas
dotnet test ProtegerPdf.slnx -c Release

# Ejecutar la aplicación
dotnet run --project src/ProtegerPdf.Desktop/ProtegerPdf.Desktop.csproj
```

## Publicación multiplataforma

```bash
# Windows x64
dotnet publish src/ProtegerPdf.Desktop/ProtegerPdf.Desktop.csproj -c Release -r win-x64 --self-contained false

# macOS Apple Silicon / Intel
dotnet publish src/ProtegerPdf.Desktop/ProtegerPdf.Desktop.csproj -c Release -r osx-arm64 --self-contained false
dotnet publish src/ProtegerPdf.Desktop/ProtegerPdf.Desktop.csproj -c Release -r osx-x64 --self-contained false

# Linux x64
dotnet publish src/ProtegerPdf.Desktop/ProtegerPdf.Desktop.csproj -c Release -r linux-x64 --self-contained false
```

Los archivos de empaquetado de referencia para macOS (`Info.plist`) y Linux (`.desktop`) se encuentran en `assets/packaging/`.

## Licencia

Distribuido bajo la licencia [MIT](LICENSE).

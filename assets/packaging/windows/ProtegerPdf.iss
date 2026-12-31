; Script de instalación Inno Setup 6 para ProtegerPdf (Windows x64)
; Uso:
;   ISCC.exe /DAppVersion=1.0.0 /DPublishDir=..\..\publish\win-x64 /DOutputDir=..\..\dist assets\packaging\windows\ProtegerPdf.iss

#ifndef AppVersion
  #define AppVersion "1.0.0"
#endif

#ifndef PublishDir
  #define PublishDir "..\..\..\publish\win-x64"
#endif

#ifndef OutputDir
  #define OutputDir "..\..\..\dist"
#endif

#define AppName "Proteger Pdf"
#define AppPublisher "ProtegerPdf Contributors"
#define AppURL "https://github.com/CAEBB-DEV/proteger-pdf"
#define AppExeName "ProtegerPdf.Desktop.exe"

[Setup]
AppId={{7D9B6E4A-2C5F-4E91-9B18-4A5E6C2D8F31}}
AppName={#AppName}
AppVersion={#AppVersion}
AppVerName={#AppName} {#AppVersion}
AppPublisher={#AppPublisher}
AppPublisherURL={#AppURL}
AppSupportURL={#AppURL}/issues
AppUpdatesURL={#AppURL}/releases
DefaultDirName={autopf}\{#AppName}
DefaultGroupName={#AppName}
AllowNoIcons=yes
LicenseFile=..\..\..\LICENSE
OutputDir={#OutputDir}
OutputBaseFilename=ProtegerPdf-{#AppVersion}-win-x64-setup
SetupIconFile=..\..\icons\proteger-pdf.ico
UninstallDisplayIcon={app}\{#AppExeName}
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog
DisableProgramGroupPage=yes

[Languages]
Name: "spanish"; MessagesFile: "compiler:Languages\Spanish.isl"
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "{#PublishDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\{#AppName}"; Filename: "{app}\{#AppExeName}"
Name: "{group}\{cm:UninstallProgram,{#AppName}}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#AppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(AppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent

; Installer di CWK Aurora per Windows (Inno Setup 6): sceglie la lingua (italiano o inglese) e la scrive per il programma.
; iscc /DMyVersion=1.3 /DSrcDir=..\..\publish packaging\windows\CWK-Aurora.iss

#ifndef MyVersion
  #define MyVersion "0.0.0"
#endif
#ifndef SrcDir
  #define SrcDir "..\..\publish"
#endif

[Setup]
; programma separato da CWKey (AppId diverso): si installano tutti e due senza toccarsi
AppId={{5D1C7A42-8E3B-4F6A-9B07-A1E6C35F2D90}
AppName=CWK Aurora
AppVersion={#MyVersion}
AppVerName=CWK Aurora {#MyVersion}
AppPublisher=IZ0JNY
AppPublisherURL=https://github.com/IZ0JNY/CWKey
AppSupportURL=https://github.com/IZ0JNY/CWKey/issues
; sempre la stessa cartella (Ivan): ogni versione nuova sostituisce la vecchia; le impostazioni stanno in AppData e restano
DefaultDirName={commonpf64}\CWK Aurora
DisableDirPage=yes
UsePreviousAppDir=no
DefaultGroupName=CWK Aurora
DisableProgramGroupPage=yes
LicenseFile=..\..\LICENSE
OutputDir=..\..\dist-installer
OutputBaseFilename=CWK-Aurora-Setup
SetupIconFile=..\icon.ico
UninstallDisplayIcon={app}\CWK-Aurora.exe
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
PrivilegesRequired=admin
CloseApplications=yes
ShowLanguageDialog=yes
UsePreviousLanguage=no

[Languages]
Name: "it"; MessagesFile: "compiler:Languages\Italian.isl"
Name: "en"; MessagesFile: "compiler:Default.isl"

[CustomMessages]
it.LaunchApp=Avvia CWK Aurora
en.LaunchApp=Start CWK Aurora
it.DesktopIcon=Icona sul desktop
en.DesktopIcon=Desktop icon

[Tasks]
Name: "desktopicon"; Description: "{cm:DesktopIcon}"

[Files]
Source: "{#SrcDir}\CWK-Aurora.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#SrcDir}\LICENSE.txt"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#SrcDir}\THIRD-PARTY-NOTICES.txt"; DestDir: "{app}"; Flags: ignoreversion

[INI]
; lingua scelta nell'installer: CWK la usa finché non se ne sceglie un'altra in ⚙
Filename: "{app}\language.ini"; Section: "CWKey"; Key: "language"; String: "{language}"; Flags: uninsdeletesection

[Icons]
Name: "{autoprograms}\CWK Aurora"; Filename: "{app}\CWK-Aurora.exe"
Name: "{autodesktop}\CWK Aurora"; Filename: "{app}\CWK-Aurora.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\CWK-Aurora.exe"; Description: "{cm:LaunchApp}"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
Type: files; Name: "{app}\language.ini"

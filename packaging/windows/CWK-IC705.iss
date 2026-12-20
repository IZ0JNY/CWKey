; Installer di CWK for IC-705 per Windows (Inno Setup 6): sceglie la lingua (italiano o inglese) e la scrive per il programma.
; iscc /DMyVersion=1.3 /DSrcDir=..\..\publish packaging\windows\CWK-IC705.iss

#ifndef MyVersion
  #define MyVersion "0.0.0"
#endif
#ifndef SrcDir
  #define SrcDir "..\..\publish"
#endif

[Setup]
; programma separato da CWKey (AppId diverso): si installano tutti e due senza toccarsi
AppId={{DD442D41-6307-4C6E-AE2F-EE7749BA0115}
AppName=CWK for IC-705
AppVersion={#MyVersion}
AppVerName=CWK for IC-705 {#MyVersion}
AppPublisher=IZ0JNY
AppPublisherURL=https://github.com/IZ0JNY/CWKey
AppSupportURL=https://github.com/IZ0JNY/CWKey/issues
; sempre la stessa cartella (Ivan): ogni versione nuova sostituisce la vecchia; le impostazioni stanno in AppData e restano
DefaultDirName={commonpf64}\CWK IC705
DisableDirPage=yes
UsePreviousAppDir=no
DefaultGroupName=CWK for IC-705
DisableProgramGroupPage=yes
LicenseFile=..\..\LICENSE
OutputDir=..\..\dist-installer
OutputBaseFilename=CWK-IC705-Setup
SetupIconFile=..\icon.ico
UninstallDisplayIcon={app}\CWK-IC705.exe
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
; romeno: Inno Setup non ha un Romanian.isl ufficiale, quindi l'inglese con sopra la traduzione dei messaggi principali
Name: "ro"; MessagesFile: "compiler:Default.isl,Romanian-CWKey.isl"

[CustomMessages]
it.LaunchApp=Avvia CWK for IC-705
en.LaunchApp=Start CWK for IC-705
ro.LaunchApp=Pornește CWK for IC-705
it.DesktopIcon=Icona sul desktop
en.DesktopIcon=Desktop icon
ro.DesktopIcon=Iconiță pe desktop

[Tasks]
Name: "desktopicon"; Description: "{cm:DesktopIcon}"

[Files]
; i nominativi (SCP) e cty.dat sono dentro l'eseguibile
Source: "{#SrcDir}\CWK-IC705.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#SrcDir}\LICENSE.txt"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#SrcDir}\THIRD-PARTY-NOTICES.txt"; DestDir: "{app}"; Flags: ignoreversion

[INI]
; lingua scelta nell'installer: CWK la usa finché non se ne sceglie un'altra in ⚙
Filename: "{app}\language.ini"; Section: "CWKey"; Key: "language"; String: "{language}"; Flags: uninsdeletesection

[Icons]
Name: "{autoprograms}\CWK for IC-705"; Filename: "{app}\CWK-IC705.exe"
Name: "{autodesktop}\CWK for IC-705"; Filename: "{app}\CWK-IC705.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\CWK-IC705.exe"; Description: "{cm:LaunchApp}"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
Type: files; Name: "{app}\language.ini"

; Installer di CWK for IC-705 / IC-905 / IC-9700 per Windows (Inno Setup 6): sceglie la lingua (italiano o inglese) e la scrive per il programma.
; iscc /DMyVersion=1.3 /DSrcDir=..\..\publish packaging\windows\CWK-IC705-905-9700.iss

#ifndef MyVersion
  #define MyVersion "0.0.0"
#endif
#ifndef SrcDir
  #define SrcDir "..\..\publish"
#endif

[Setup]
; programma separato da CWKey (AppId diverso): si installano tutti e due senza toccarsi
AppId={{906BE388-32E0-4D4F-99C2-9DF719977CE3}
AppName=CWK for IC-705 / IC-905 / IC-9700
AppVersion={#MyVersion}
AppVerName=CWK for IC-705 / IC-905 / IC-9700 {#MyVersion}
AppPublisher=IZ0JNY
AppPublisherURL=https://github.com/IZ0JNY/CWKey
AppSupportURL=https://github.com/IZ0JNY/CWKey/issues
; sempre la stessa cartella (Ivan): ogni versione nuova sostituisce la vecchia; le impostazioni stanno in AppData e restano
DefaultDirName={commonpf64}\CWK IC705-905-9700
DisableDirPage=yes
UsePreviousAppDir=no
DefaultGroupName=CWK for IC-705 - IC-905 - IC-9700
DisableProgramGroupPage=yes
LicenseFile=..\..\LICENSE
OutputDir=..\..\dist-installer
OutputBaseFilename=CWK-IC705-905-9700-Setup
SetupIconFile=..\icon.ico
UninstallDisplayIcon={app}\CWK-IC705-905-9700.exe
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
it.LaunchApp=Avvia CWK for IC-705 / IC-905 / IC-9700
en.LaunchApp=Start CWK for IC-705 / IC-905 / IC-9700
ro.LaunchApp=Pornește CWK for IC-705 / IC-905 / IC-9700
it.DesktopIcon=Icona sul desktop
en.DesktopIcon=Desktop icon
ro.DesktopIcon=Iconiță pe desktop

[Tasks]
Name: "desktopicon"; Description: "{cm:DesktopIcon}"

[Files]
; i nominativi (SCP) e cty.dat sono dentro l'eseguibile
Source: "{#SrcDir}\CWK-IC705-905-9700.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#SrcDir}\LICENSE.txt"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#SrcDir}\THIRD-PARTY-NOTICES.txt"; DestDir: "{app}"; Flags: ignoreversion

[INI]
; lingua scelta nell'installer: CWK la usa finché non se ne sceglie un'altra in ⚙
Filename: "{app}\language.ini"; Section: "CWKey"; Key: "language"; String: "{language}"; Flags: uninsdeletesection

[Icons]
Name: "{autoprograms}\CWK for IC-705 - IC-905 - IC-9700"; Filename: "{app}\CWK-IC705-905-9700.exe"
Name: "{autodesktop}\CWK for IC-705 - IC-905 - IC-9700"; Filename: "{app}\CWK-IC705-905-9700.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\CWK-IC705-905-9700.exe"; Description: "{cm:LaunchApp}"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
Type: files; Name: "{app}\language.ini"

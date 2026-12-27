; Installer di CWK for ICOM per Windows (Inno Setup 6): sceglie la lingua (italiano o inglese) e la scrive per il programma.
; iscc /DMyVersion=1.3 /DSrcDir=..\..\publish packaging\windows\CWK-ICOM.iss

#ifndef MyVersion
  #define MyVersion "0.0.0"
#endif
#ifndef SrcDir
  #define SrcDir "..\..\publish"
#endif

[Setup]
; programma separato da CWKey (AppId diverso): si installano tutti e due senza toccarsi
AppId={{85D219B6-1A04-4F20-98E8-0807EF18CEFE}
AppName=CWK for ICOM
AppVersion={#MyVersion}
AppVerName=CWK for ICOM {#MyVersion}
AppPublisher=IZ0JNY
AppPublisherURL=https://github.com/IZ0JNY/CWKey
AppSupportURL=https://github.com/IZ0JNY/CWKey/issues
; sempre la stessa cartella (Ivan): ogni versione nuova sostituisce la vecchia; le impostazioni stanno in AppData e restano
DefaultDirName={commonpf64}\CWK ICOM
DisableDirPage=yes
UsePreviousAppDir=no
DefaultGroupName=CWK for ICOM
DisableProgramGroupPage=yes
LicenseFile=..\..\LICENSE
OutputDir=..\..\dist-installer
OutputBaseFilename=CWK-ICOM-Setup
SetupIconFile=..\icon.ico
UninstallDisplayIcon={app}\CWK-ICOM.exe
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
it.LaunchApp=Avvia CWK for ICOM
en.LaunchApp=Start CWK for ICOM
ro.LaunchApp=Pornește CWK for ICOM
it.DesktopIcon=Icona sul desktop
en.DesktopIcon=Desktop icon
ro.DesktopIcon=Iconiță pe desktop

[Tasks]
Name: "desktopicon"; Description: "{cm:DesktopIcon}"

[Files]
; i nominativi (SCP) e cty.dat sono dentro l'eseguibile
Source: "{#SrcDir}\CWK-ICOM.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#SrcDir}\LICENSE.txt"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#SrcDir}\THIRD-PARTY-NOTICES.txt"; DestDir: "{app}"; Flags: ignoreversion

[INI]
; lingua scelta nell'installer: CWK la usa finché non se ne sceglie un'altra in ⚙
Filename: "{app}\language.ini"; Section: "CWKey"; Key: "language"; String: "{language}"; Flags: uninsdeletesection

[Icons]
Name: "{autoprograms}\CWK for ICOM"; Filename: "{app}\CWK-ICOM.exe"
Name: "{autodesktop}\CWK for ICOM"; Filename: "{app}\CWK-ICOM.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\CWK-ICOM.exe"; Description: "{cm:LaunchApp}"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
Type: files; Name: "{app}\language.ini"

; Installer di CWK for RSP1A per Windows (Inno Setup 6): sceglie la lingua (italiano o inglese) e la scrive per il programma.
; iscc /DMyVersion=1.3 /DSrcDir=..\..\publish packaging\windows\CWK-RSP1A.iss

#ifndef MyVersion
  #define MyVersion "0.0.0"
#endif
#ifndef SrcDir
  #define SrcDir "..\..\publish"
#endif

[Setup]
; programma separato da CWKey (AppId diverso): si installano tutti e due senza toccarsi
AppId={{A6B6C263-561C-4918-A5DF-29AA58F8EF6D}
AppName=CWK for RSP1A
AppVersion={#MyVersion}
AppVerName=CWK for RSP1A {#MyVersion}
AppPublisher=IZ0JNY
AppPublisherURL=https://github.com/IZ0JNY/CWKey
AppSupportURL=https://github.com/IZ0JNY/CWKey/issues
; sempre la stessa cartella (Ivan): ogni versione nuova sostituisce la vecchia; le impostazioni stanno in AppData e restano
DefaultDirName={commonpf64}\CWK RSP1A
DisableDirPage=yes
UsePreviousAppDir=no
DefaultGroupName=CWK for RSP1A
DisableProgramGroupPage=yes
LicenseFile=..\..\LICENSE
OutputDir=..\..\dist-installer
OutputBaseFilename=CWK-RSP1A-Setup
SetupIconFile=..\icon.ico
UninstallDisplayIcon={app}\CWK-RSP1A.exe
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
it.LaunchApp=Avvia CWK for RSP1A
en.LaunchApp=Start CWK for RSP1A
ro.LaunchApp=Pornește CWK for RSP1A
it.DesktopIcon=Icona sul desktop
en.DesktopIcon=Desktop icon
ro.DesktopIcon=Iconiță pe desktop

[Tasks]
Name: "desktopicon"; Description: "{cm:DesktopIcon}"

[Files]
; i nominativi (SCP) e cty.dat sono dentro l'eseguibile
Source: "{#SrcDir}\CWK-RSP1A.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#SrcDir}\LICENSE.txt"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#SrcDir}\THIRD-PARTY-NOTICES.txt"; DestDir: "{app}"; Flags: ignoreversion

[INI]
; lingua scelta nell'installer: CWK la usa finché non se ne sceglie un'altra in ⚙
Filename: "{app}\language.ini"; Section: "CWKey"; Key: "language"; String: "{language}"; Flags: uninsdeletesection

[Icons]
Name: "{autoprograms}\CWK for RSP1A"; Filename: "{app}\CWK-RSP1A.exe"
Name: "{autodesktop}\CWK for RSP1A"; Filename: "{app}\CWK-RSP1A.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\CWK-RSP1A.exe"; Description: "{cm:LaunchApp}"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
Type: files; Name: "{app}\language.ini"

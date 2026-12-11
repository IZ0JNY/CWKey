; Installer di SunKeyMB1 (SunKey per Expert Electronics MB1) per Windows (Inno Setup 6): sceglie la lingua (italiano o inglese) e la scrive per il programma.
; iscc /DMyVersion=0.5.0 /DSrcDir=..\..\publish packaging\windows\SunKeyMB1.iss

#ifndef MyVersion
  #define MyVersion "0.0.0"
#endif
#ifndef SrcDir
  #define SrcDir "..\..\publish"
#endif

[Setup]
AppId={{E9B72FCF-4BC4-4143-A780-D25DE6049862}
AppName=SunKeyMB1
AppVersion={#MyVersion}
AppVerName=SunKeyMB1 {#MyVersion}
AppPublisher=IZ0JNY
AppPublisherURL=https://github.com/IZ0JNY/HF-Sun-SDR
AppSupportURL=https://github.com/IZ0JNY/HF-Sun-SDR/issues
AppUpdatesURL=https://github.com/IZ0JNY/HF-Sun-SDR/releases
DefaultDirName={autopf}\SunKeyMB1
DefaultGroupName=SunKeyMB1
DisableProgramGroupPage=yes
LicenseFile=..\..\LICENSE
OutputDir=..\..\dist-installer
OutputBaseFilename=SunKeyMB1-Setup
SetupIconFile=..\icon.ico
UninstallDisplayIcon={app}\SunKeyMB1.exe
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog
ShowLanguageDialog=yes
UsePreviousLanguage=no

[Languages]
Name: "it"; MessagesFile: "compiler:Languages\Italian.isl"
Name: "en"; MessagesFile: "compiler:Default.isl"

[CustomMessages]
it.LaunchApp=Avvia SunKeyMB1
en.LaunchApp=Start SunKeyMB1
it.DesktopIcon=Icona sul desktop
en.DesktopIcon=Desktop icon
it.Manual=Manuale di SunKeyMB1
en.Manual=SunKeyMB1 manual

[Tasks]
Name: "desktopicon"; Description: "{cm:DesktopIcon}"; Flags: unchecked

[Files]
Source: "{#SrcDir}\SunKeyMB1.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#SrcDir}\LICENSE.txt"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#SrcDir}\THIRD-PARTY-NOTICES.txt"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\..\docs\SunKeyMB1-Manuale.pdf"; DestDir: "{app}"; Languages: it; Flags: ignoreversion skipifsourcedoesntexist
Source: "..\..\docs\SunKeyMB1-Manual.pdf"; DestDir: "{app}"; Languages: en; Flags: ignoreversion skipifsourcedoesntexist

[INI]
; lingua scelta nell'installer: SunKeyMB1 la usa finché non se ne sceglie un'altra in ⚙
Filename: "{app}\language.ini"; Section: "SunKeyMB1"; Key: "language"; String: "{language}"; Flags: uninsdeletesection

[Icons]
Name: "{autoprograms}\SunKeyMB1"; Filename: "{app}\SunKeyMB1.exe"
Name: "{autoprograms}\{cm:Manual}"; Filename: "{app}\SunKeyMB1-Manuale.pdf"; Languages: it
Name: "{autoprograms}\{cm:Manual}"; Filename: "{app}\SunKeyMB1-Manual.pdf"; Languages: en
Name: "{autodesktop}\SunKeyMB1"; Filename: "{app}\SunKeyMB1.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\SunKeyMB1.exe"; Description: "{cm:LaunchApp}"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
Type: files; Name: "{app}\language.ini"

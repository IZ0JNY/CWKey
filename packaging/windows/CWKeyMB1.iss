; Installer di CWKeyMB1 (prima SunKeyMB1; CWKey per Expert Electronics MB1) per Windows (Inno Setup 6): sceglie la lingua (italiano o inglese) e la scrive per il programma.
; iscc /DMyVersion=0.5.0 /DSrcDir=..\..\publish packaging\windows\CWKeyMB1.iss

#ifndef MyVersion
  #define MyVersion "0.0.0"
#endif
#ifndef SrcDir
  #define SrcDir "..\..\publish"
#endif

[Setup]
AppId={{E9B72FCF-4BC4-4143-A780-D25DE6049862}
AppName=CWKeyMB1
AppVersion={#MyVersion}
AppVerName=CWKeyMB1 {#MyVersion}
AppPublisher=IZ0JNY
AppPublisherURL=https://github.com/IZ0JNY/CWKey
AppSupportURL=https://github.com/IZ0JNY/CWKey/issues
AppUpdatesURL=https://github.com/IZ0JNY/CWKey/releases
DefaultDirName={autopf}\CWKeyMB1
DefaultGroupName=CWKeyMB1
DisableProgramGroupPage=yes
LicenseFile=..\..\LICENSE
OutputDir=..\..\dist-installer
OutputBaseFilename=CWKeyMB1-Setup
SetupIconFile=..\icon.ico
UninstallDisplayIcon={app}\CWKeyMB1.exe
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
it.LaunchApp=Avvia CWKeyMB1
en.LaunchApp=Start CWKeyMB1
it.DesktopIcon=Icona sul desktop
en.DesktopIcon=Desktop icon
it.Manual=Manuale di CWKeyMB1
en.Manual=CWKeyMB1 manual

[InstallDelete]
; dalla 0.7 il programma si chiama CWKeyMB1: via eseguibile, manuali e collegamenti col vecchio nome (stesso AppId, si aggiorna al suo posto)
Type: files; Name: "{app}\SunKeyMB1.exe"
Type: files; Name: "{app}\SunKeyMB1-Manuale.pdf"
Type: files; Name: "{app}\SunKeyMB1-Manual.pdf"
Type: files; Name: "{autoprograms}\SunKeyMB1.lnk"
Type: files; Name: "{autoprograms}\Manuale di SunKeyMB1.lnk"
Type: files; Name: "{autoprograms}\SunKeyMB1 manual.lnk"
Type: files; Name: "{autodesktop}\SunKeyMB1.lnk"

[Tasks]
Name: "desktopicon"; Description: "{cm:DesktopIcon}"; Flags: unchecked

[Files]
Source: "{#SrcDir}\CWKeyMB1.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#SrcDir}\LICENSE.txt"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#SrcDir}\THIRD-PARTY-NOTICES.txt"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\..\docs\CWKeyMB1-Manuale.pdf"; DestDir: "{app}"; Languages: it; Flags: ignoreversion skipifsourcedoesntexist
Source: "..\..\docs\CWKeyMB1-Manual.pdf"; DestDir: "{app}"; Languages: en; Flags: ignoreversion skipifsourcedoesntexist

[INI]
; lingua scelta nell'installer: CWKeyMB1 la usa finché non se ne sceglie un'altra in ⚙
Filename: "{app}\language.ini"; Section: "CWKeyMB1"; Key: "language"; String: "{language}"; Flags: uninsdeletesection

[Icons]
Name: "{autoprograms}\CWKeyMB1"; Filename: "{app}\CWKeyMB1.exe"
Name: "{autoprograms}\{cm:Manual}"; Filename: "{app}\CWKeyMB1-Manuale.pdf"; Languages: it
Name: "{autoprograms}\{cm:Manual}"; Filename: "{app}\CWKeyMB1-Manual.pdf"; Languages: en
Name: "{autodesktop}\CWKeyMB1"; Filename: "{app}\CWKeyMB1.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\CWKeyMB1.exe"; Description: "{cm:LaunchApp}"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
Type: files; Name: "{app}\language.ini"

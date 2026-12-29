[Setup]
AppName=TecniQ
AppVersion=0.4.4
DefaultDirName={localappdata}\Programs\TecniQ
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
OutputDir=.
OutputBaseFilename=TecniQ-Setup
Compression=zip
WizardStyle=modern
DisableProgramGroupPage=yes
UninstallDisplayIcon={app}\TecniQ.exe
[Languages]
Name: "it"; MessagesFile: "compiler:Languages\Italian.isl"
[Files]
Source: "Biblioteca\*"; DestDir: "{app}\Biblioteca"; Flags: ignoreversion recursesubdirs
Source: "TecniQ.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "modelli.txt"; DestDir: "{app}"; Flags: ignoreversion
Source: "README.md"; DestDir: "{app}"; Flags: ignoreversion
Source: "cpu\*"; DestDir: "{app}\cpu"; Flags: ignoreversion recursesubdirs
Source: "vulkan\*"; DestDir: "{app}\vulkan"; Flags: ignoreversion recursesubdirs
[Icons]
Name: "{autoprograms}\TecniQ"; Filename: "{app}\TecniQ.exe"
Name: "{autodesktop}\TecniQ"; Filename: "{app}\TecniQ.exe"
[Run]
Filename: "{app}\TecniQ.exe"; Flags: nowait skipifsilent
[UninstallDelete]
Type: files; Name: "{localappdata}\TecniQ\Cei2007.txt"
Type: filesandordirs; Name: "{localappdata}\TecniQ\Storico7129"
Type: filesandordirs; Name: "{localappdata}\TecniQ\Riscontri"
Type: filesandordirs; Name: "{localappdata}\TecniQ\Modelli"
Type: files; Name: "{localappdata}\TecniQ\cronologia.txt"
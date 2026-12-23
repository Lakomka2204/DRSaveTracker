#define Version GetEnv("VERSION")
#define Arch GetEnv("ARCH")

#if Version == ""
  #define Version "0.0.0-dev"
#endif

#if Arch == ""
  #define Arch "x64"
#endif

[Setup]
AppId=462c879b-085c-4082-852a-c453fcf44eb7
AppName=DRSaveTracker
AppVersion={#Version}
AppCopyright=Copyright (c) 2026 Lakomka
DefaultDirName={autopf}\DRSaveTracker
DefaultGroupName=DRSaveTracker
AllowNetworkDrive=no
AllowUNCPath=no
MinVersion=10.0.10240
SetupArchitecture={#Arch}
Compression=lzma2
SolidCompression=yes
WizardStyle=dark modern
OutputDir=install
OutputBaseFilename=DRSaveTracker-{#Version}-{#Arch}-setup
PrivilegesRequired=lowest
SetupIconFile=crossplatformapp\Assets\icon.ico
VersionInfoVersion=1.0

[Files]
Source: "publish\*"; DestDir: "{app}"
Source: "LICENSE.txt"; DestDir: "{app}"

[Icons]
Name: "{group}\DR Save Tracker"; Filename: "{app}\DRSaveTracker.exe"; WorkingDir: "{app}"
Name: "{group}\Uninstall DR Save Tracker"; Filename: "{uninstallexe}"

[Run]
Filename: "{app}\DRSaveTracker.exe"; Description: "Launch app"; Flags: postinstall skipifsilent nowait
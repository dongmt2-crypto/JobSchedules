; Inno Setup script for Job Schedules Interface.
;
; Build through installer\build-installer.ps1 (recommended), or open this file in
; Inno Setup and compile it after assembling the publish folder into the default
; ..\artifacts\publish folder. Inno Setup 6.5+ is required.
;
; MyAppVersion, MyVersionQuad, MySourceDir and MyOutputDir can be overridden
; from the command line with /DName=Value.
;
; Important: keep AppId unchanged. The updater uses the same AppId to find the
; installed copy (HKCU/HKLM Uninstall key) after a silent upgrade.

#define MyAppName "Job Schedules"
#define MyAppExeName "MyJobSchedules.exe"

#ifndef MyAppVersion
  #define MyAppVersion "2.0.0"
#endif
#ifndef MyVersionQuad
  #define MyVersionQuad "2.0.0.0"
#endif
#ifndef MySourceDir
  #define MySourceDir "..\artifacts\publish"
#endif
#ifndef MyOutputDir
  #define MyOutputDir "..\artifacts\dist"
#endif

[Setup]
; Stable application identity: keep this value unchanged so upgrades replace the
; previous version instead of installing side by side.
AppId={{4A0C6F52-9B7E-4D3A-8F61-7C2E5D9A1B34}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppVerName={#MyAppName} {#MyAppVersion}
AppPublisher=DongMT
VersionInfoVersion={#MyVersionQuad}
VersionInfoProductVersion={#MyAppVersion}
VersionInfoProductName={#MyAppName}
VersionInfoDescription={#MyAppName} Setup
VersionInfoCompany=DongMT
VersionInfoCopyright=DongMT
; The app reads/writes database\data.xml and its logs next to the executable, so
; install per user under LocalAppData. This avoids UAC and keeps the folder writable.
PrivilegesRequired=lowest
DefaultDirName={localappdata}\Programs\Job Schedules
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
AllowNoIcons=yes
UsePreviousAppDir=yes
MinVersion=6.1sp1
OutputDir={#MyOutputDir}
OutputBaseFilename=JobSchedules-Setup-{#MyAppVersion}
SetupIconFile=..\fast.ico
UninstallDisplayIcon={app}\{#MyAppExeName}
UninstallDisplayName={#MyAppName}
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
CloseApplications=force
RestartApplications=no

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "vietnamese"; MessagesFile: "Languages\Vietnamese.isl"

[Tasks]
; Checked by default: create a Desktop shortcut as well as the Start Menu one.
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
; Application binaries plus database\message.xml, database\data.xml, Images\ and MyJobSchedulesEngine.exe.
; database\data.xml is user data: it is installed only when missing so upgrades never
; overwrite the existing job list.
Source: "{#MySourceDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs; Excludes: "database\data.xml,Errors_log.txt,update-error.log,*.pdb,*.vshost.*"
Source: "{#MySourceDir}\database\data.xml"; DestDir: "{app}\database"; Flags: onlyifdoesntexist

[Icons]
Name: "{autoprograms}\{#MyAppName}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Comment: "Quản lý lịch chạy tự động (Job Schedules)"
Name: "{autoprograms}\{#MyAppName}\Uninstall {#MyAppName}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Comment: "Quản lý lịch chạy tự động (Job Schedules)"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#MyAppName}}"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
Type: files; Name: "{app}\*.log"

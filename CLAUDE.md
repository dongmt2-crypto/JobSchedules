# CLAUDE.md

This file provides guidance when working with code in this repository.

## Project overview

`MyJobSchedules` is a Windows Forms (VB.NET, .NET Framework 4.0) desktop application that manages a list of scheduled jobs and controls a companion Windows process, `MyJobSchedulesEngine.exe`. Each job describes an executable path, parameters, enabled flag, and either a one-time run or a recurring schedule (daily/weekly/monthly). Job definitions are persisted as XML (`database/data.xml`); UI text is localized via `database/message.xml` (UTF-16 LE with BOM).

The app also has a self-updater reached from **About → Update** (menu `mitUpdate`, previously "Version for Phuong Thuy"). It reads `update.json` from GitHub, asks the user for consent, downloads the installer or portable ZIP, verifies SHA-256 and replaces the running copy.

## Build / run

No test suite or lint configuration. Build with MSBuild from .NET Framework 4.x (Visual Studio 2010 toolchain; works with the built-in `C:\Windows\Microsoft.NET\Framework\v4.0.30319\MSBuild.exe`):

```powershell
C:\Windows\Microsoft.NET\Framework\v4.0.30319\MSBuild.exe MyJobSchedules.sln /p:Configuration=Release
```

Output executable: `bin\MyJobSchedules.exe` (Release and Debug both write to `bin\`). The app expects `database\message.xml`, `Images\*.bmp` and `MyJobSchedulesEngine.exe` next to the executable; the tracked copies live in `Resources\` and are assembled into `artifacts\publish\` by the build script.

Package (portable ZIP + Inno Setup installer + `update.json` + `SHA256SUMS.txt`):

```powershell
powershell -ExecutionPolicy Bypass -File installer\build-installer.ps1 -UpdateNotes "..."
```

Publish a GitHub release (needs `GITHUB_TOKEN` or stored Git credential for github.com):

```powershell
powershell -ExecutionPolicy Bypass -File installer\publish-release.ps1 -Notes "..." 
```

Requirements: Inno Setup 6.5+ (installed via `winget install JRSoftware.InnoSetup`), MSBuild 4.x.

## Architecture

- `DirMain.vb` — module with global state (`oLan`, `cAction`, `oDatarowview`, `oDatarow`) and `Sub main()` showing `frmMain` with `ShowDialog`.
- `frmMain.vb` — main grid view. Loads jobs from `database\data.xml`; toolbar/menu dispatch (`RunProcess`) to Add/Edit/Delete/Save/StartService/StopService. `mitUpdate_Click` calls `UpdateManager.Run(Me)`. Start/Stop manage the `MyJobSchedulesEngine` process and the registry Run key `HKCU\...\Run\EngineURL`.
- `frmScheduleUpdate.vb`, `frmScheduleRecurring.vb`, `ctrlRecurring*.vb` — job editors and recurring pattern controls.
- `ClassLan.vb` — localization from `database\message.xml`, keyed by tag (`L001`, `mitAdd`, `mitUpdate`, ...). `MyMenuLan` tolerates tags missing from message.xml.
- `UpdateService.vb` — `UpdateManifest`/`UpdateManifestDto`, version parsing (`TryParseVersion`, 4-part `Version`), manifest URL resolution (`JOBSCHEDULES_UPDATE_URL` env var → `UpdateUrl` appSetting → default raw GitHub URL), `FetchManifest` (HttpWebRequest + DataContractJsonSerializer + TLS 1.2), `DownloadAndVerify` (progress + SHA-256), portable detection (`unins000.exe` absence), writable-directory probe, and the hidden PowerShell helpers `StartInstallerAndRestart` / `StartPortableUpdateAndRestart`.
- `UpdateManager.vb` — user flow: check → latest message or consent prompt → download with progress → verify → start helper → close app. Portable builds use the portable ZIP; installed builds use the setup EXE. Portable dirs that are not writable or manifests without `portableUrl` fall back to the installer and never relaunch the old portable exe.
- `frmUpdateProgress.vb` — programmatic modal dialog running a delegate on a background thread, marshalling `Report(status, percent)` and supporting cancellation (`CancellationTokenSource`).
- `AssemblyInfo.vb` — `AssemblyVersion`/`AssemblyFileVersion`/`AssemblyInformationalVersion` (currently `2.0.0`). The build script reads the version from `AssemblyInformationalVersion`; bump all three for a release.
- `installer/JobSchedules.iss` — Inno Setup script. AppId `{4A0C6F52-9B7E-4D3A-8F61-7C2E5D9A1B34}` must stay in sync with `UninstallKeyId` in `UpdateService.vb`; per-user install to `%LOCALAPPDATA%\Programs\Job Schedules`; `database\data.xml` is `onlyifdoesntexist`.
- `installer/build-installer.ps1` — MSBuild → assemble `artifacts\publish` → portable ZIP → ISCC → `update.json` + `SHA256SUMS.txt`.
- `installer/publish-release.ps1` — rebuilds, copies `update.json` to repo root, commits/pushes it, creates GitHub release `v<version>`, uploads assets via REST API.

## Update helper details (important when changing paths)

- Installed mode helper: runs `JobSchedules-Setup-<ver>.exe /VERYSILENT /SUPPRESSMSGBOXES /NORESTART /CLOSEAPPLICATIONS /FORCECLOSEAPPLICATIONS`, then resolves the exe from `HKCU`/`HKLM` Uninstall key `{GUID}_is1` (`InstallLocation`), falls back to `%LOCALAPPDATA%\Programs\Job Schedules\MyJobSchedules.exe`, then to the current exe if supplied (empty when falling back from a portable copy).
- Portable mode helper: waits for the app PID to exit, kills `MyJobSchedulesEngine.exe` only if running from the same app directory, extracts the ZIP to a temp stage, removes staged `database\data.xml`, `Errors_log.txt`, `update-error.log`, copies over the app directory with retries, restarts `MyJobSchedulesEngine.exe` if it was running, then starts the same portable exe (now the new build).
- Helper scripts run hidden via `powershell.exe -EncodedCommand`. Failures are logged to `%TEMP%\JobSchedulesUpdate\update-error.log` (installer) or `update-error.log` in the portable folder.

## Data / localization conventions

- Job rows are loosely typed `DataRow`s; column names come from localization (`strnames` in `CreateDataset`). Field binding relies on control `Tag` containing `FC`/`FD`/`FT` and control `Name` with the column name after the first 3 characters (`Mid(ictrl.Name, 4)`).
- `database\message.xml` is **UTF-16 LE with BOM**; edit it with Unicode-aware tools, not plain UTF-8 replacements.
- New `.vb` files containing Vietnamese literals must be saved as **UTF-8 with BOM** so `vbc` reads them correctly on Windows-1252 systems.
- Recurring flags are stored as strings (`Job_Type` "1"=one-time, "2"/"3"/"4" recurring variants; `Job_Is_EndDate`, `DF_IsOnce`, etc.).

## Notes for editing

- Legacy VS2010 project (`Option Strict Off`, `Option Explicit On`); VB is case-insensitive, so local variable names like `environment`, `directory`, `file` shadow the `System` classes — avoid them.
- Paths are resolved relative to `Application.StartupPath`; the app expects `database\` and `Images\` next to the executable.
- No automated tests exist. You can sanity-check update logic by loading the built exe in PowerShell (`[Reflection.Assembly]::LoadFrom`) and invoking `MyJobSchedules.UpdateService` methods via reflection.

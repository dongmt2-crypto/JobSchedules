# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project overview

`JobSchedulesInterface` is a Windows Forms (VB.NET, .NET Framework 4.0) desktop application that manages a list of scheduled jobs and controls a companion Windows process, `JobsEngine.exe`. Each job describes an executable path, parameters, enabled flag, and either a one-time run or a recurring schedule (daily/weekly/monthly). Job definitions are persisted as XML (`database/data.xml`); UI text is localized via `database/message.xml`.

## Build / run

There is no test suite or lint configuration in this repository. Build with MSBuild (Visual Studio 2010 toolchain):

```bash
# Build the whole solution
msbuild JobSchedulesInterface.sln /p:Configuration=Debug
# or release
msbuild JobSchedulesInterface.sln /p:Configuration=Release
```

The output executable is `bin\JobSchedulesInterface.exe`. The app expects a `database\` folder next to the executable containing `message.xml` (and `data.xml` once saved), plus an `Images\` folder with toolbar bitmaps (`new.bmp`, `edit.bmp`, ...). `JobsEngine.exe` must also be present in the startup path for the Start/Stop service commands to work.

Run the app by launching `bin\JobSchedulesInterface.exe` (entry point `DirMain.main` -> `frmMain`).

## Architecture

- `DirMain.vb` — module with global state (`oLan`, `cAction`, `oDatarowview`, `oDatarow`) and `Sub main()` that shows `frmMain`.
- `frmMain.vb` — main grid view. Loads jobs from `database\data.xml` into a `DataSet`/`DataView`; if missing, builds an empty table from localized column names (`clsLan.oLan("013")`). Toolbar/menu dispatch (`RunProcess`) to Add/Edit/Delete/Save/StartService/StopService. Save writes `data.xml`. Start/Stop manage the `JobsEngine` process and a registry Run key (`HKCU\...\Run\EngineURL`) so the engine autostarts with Windows.
- `frmScheduleUpdate.vb` — add/edit a single job. Binds controls to the current row by tag prefixes (`FC` = field control, `FD`, `FT`); sets one-time vs recurring fields. Opens `frmScheduleRecurring` for recurring details.
- `frmScheduleRecurring.vb` — recurring pattern editor (daily/weekly/monthly), hosted in `ctrlRecurringDaily/Weekly/Monthly` user controls.
- `ClassLan.vb` — localization: reads `database\message.xml`, filters nodes by form name (`ma_frm`), populates `oLan` collection keyed by tag; applies captions to controls whose `Tag` starts with `L`.
- `AssemblyInfo.vb` — assembly metadata (company "DongMT", product "My Job Schedules").

## Data / localization conventions

- Job rows are loosely typed `DataRow`s; column names come from localization (`strnames` in `CreateDataset`). Field binding relies on control `Tag` containing `FC`/`FD`/`FT` and control `Name` with the column name after the first 3 characters (`Mid(ictrl.Name, 4)`).
- Localization keys are short codes like `L001`; `ClassLan.ControlCaption` matches controls whose `Tag` starts with `L`.
- Recurring flags are stored as strings (`Job_Type` "1"=one-time, "2"/"3"/"4" recurring variants; `Job_Is_EndDate`, `DF_IsOnce`, etc.).

## Notes for editing

- This is a legacy VS2010 project (`Option Strict Off`, `Option Explicit On`). Keep changes minimal and consistent with existing style; the designer-generated `InitializeComponent` regions should not be hand-edited unless necessary.
- Paths are resolved relative to `Application.StartupPath`; the app is not relocation-safe unless the `database`/`Images` folders move with it.
- No automated tests exist; verify by building and running the WinForms app manually.

# Job Schedules Interface

A Windows Forms (VB.NET, .NET Framework 4.0) desktop application for managing scheduled jobs and controlling the companion `JobsEngine.exe` process.

## Features

- List, add, edit, and delete scheduled jobs in a grid.
- One-time or recurring schedules (daily, weekly, monthly).
- Save/load job definitions to/from `database/data.xml`.
- Start/stop the `JobsEngine` service process and register it to run at Windows startup.
- Localized UI via `database/message.xml`.

## Requirements

- Visual Studio 2010 / .NET Framework 4.0.
- `database\message.xml`, `Images\*.bmp`, and `JobsEngine.exe` located next to the executable.

## Build

Open `JobSchedulesInterface.sln` in Visual Studio and build, or use MSBuild:

```
msbuild JobSchedulesInterface.sln /p:Configuration=Release
```

Output: `bin\JobSchedulesInterface.exe`.

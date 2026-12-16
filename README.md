# IT Recovery Tool

![.NET](https://img.shields.io/badge/.NET-8.0-blue)
![Platform](https://img.shields.io/badge/platform-Windows-lightgrey)
[![License](https://img.shields.io/badge/license-MIT-green)](LICENSE)

A Windows desktop application for repairing common Microsoft Teams and Outlook problems. It stops the related processes, deletes cache and selected configuration files, and starts the application again.

The window text is Turkish. The title bar reads **IT Recovery Tool v1.0**.

## Features

### Microsoft Teams recovery

- **Process stop**: `ms-teams`, `Teams`, `msteamsupdate`, `msedgewebview2`, and `msedge`
- **Cache cleanup**: New Teams cache and the legacy Teams cache
- **WebView2 cleanup**: Teams Meeting Add-in WebView2 data, and the shared Edge WebView cache at `EBWebView`
- **Configuration reset**: `settings.json`, `desktop-config.json`, and `logs.txt`
- **Office identity cleanup**: optional deletion of subkeys under the selected user's `Software\Microsoft\Office\16.0\Common\Identity\Identities` key, when that user's registry hive is loaded
- **DNS flush**: optional `ipconfig /flushdns`
- **Relaunch**: starts Teams with the `msteams:` protocol, then waits up to 30 seconds for an `ms-teams` process that is responding

### Outlook recovery

- **Two modes**, chosen in the window. **New Outlook (Önerilen)** is selected by default.
  - Classic Outlook starts with `outlook.exe /safe` and is checked for up to 15 seconds (`outlook`)
  - New Outlook starts with `explorer.exe shell:AppsFolder\Microsoft.OutlookForWindows_8wekyb3d8bbwe!Microsoft.OutlookforWindows` and is checked for up to 25 seconds (`olk`)
- **Cache cleanup**:
  - Classic: RoamCache, Forms, Offline Address Books, temp files, and Outlook logging
  - New: the New Outlook package cache and its WebView2 data, plus the same temp and logging folders
- **Configuration reset** (classic only): every `*.xml` and `*.dat` file in the roaming Outlook folder, including `outcmd.dat`
- **Process stop**: `olk`, `outlook`, `OfficeC2RClient`, `msedgewebview2`, and `msedge`
- **Office identity cleanup**: the same Office 16.0 identity keys, when the option is checked
- **Mail data**: OST and PST files stay in `AppData\Local\Microsoft\Outlook`. That directory is not one of the deleted folders

Teams recovery and Outlook recovery both stop `msedge` and `msedgewebview2`.

## Quick start

### Prerequisites

- Windows 10 or Windows 11
- .NET 8 SDK to build, and the .NET 8 Desktop Runtime to run the built app
- Administrator rights. `app.manifest` requests `requireAdministrator`. If the process is not elevated, startup shows **Yetki Hatası** and exits

### Install

This repository has no published release binaries. Build from source and run `ITRecoveryTool.UI.exe`.

### Build and run

```bash
git clone https://github.com/ferdi-kanat/ITRecoveryTool.git
cd ITRecoveryTool

dotnet restore ITRecoveryTool.sln
dotnet build ITRecoveryTool.sln -c Release
```

On Windows the executable is:

```text
ITRecoveryTool.UI\bin\Release\net8.0-windows\ITRecoveryTool.UI.exe
```

Start that file and accept the UAC prompt. From an elevated command prompt you can also run:

```bash
dotnet run --project ITRecoveryTool.UI/ITRecoveryTool.UI.csproj
```

`dotnet run` from a normal terminal fails, because the child process does not get a UAC prompt of its own.

Pushes to `master` and pull requests run this restore and Release build on `windows-latest`. See [.github/workflows/build.yml](.github/workflows/build.yml).

## Usage

1. Start the application as administrator.
2. Pick a profile under **İşlem Yapılacak Kullanıcı**. The list is the directories in `C:\Users`, excluding `Public`, `Default`, `Default User`, and `All Users`.
3. Optional checks under **Ekstra Onarımlar (Tüm Uygulamalar)**:
   - **Giriş Sorunlarını Gider (Kimlik Bilgilerini Temizle)** removes Office identity registry keys for the selected user. That user's registry hive has to already be loaded, which is the usual case when the user is signed in.
   - **Ağ Bağlantısını Onar (DNS Önbelleği Sıfırla)** runs `ipconfig /flushdns`.
4. Click **Teams Onar**, or choose an Outlook mode and click **Outlook Onar**.
5. The log box shows each step with a `[HH:mm:ss]` prefix. **İptal** appears while work is in progress and cancels the running operation.
6. **Log Klasörünü Aç** opens `C:\ITRecoveryLogs`.
7. After cleanup, the tool starts Teams or Outlook and records whether the process is responding.

## Architecture

### Project structure

```text
ITRecoveryTool/
├── ITRecoveryTool.sln
├── README.md
├── LICENSE
├── .gitignore
├── .gitattributes
└── ITRecoveryTool.UI/
    ├── ITRecoveryTool.UI.csproj
    ├── Program.cs                 # Entry point, unhandled-exception logging
    ├── app.manifest               # requireAdministrator
    ├── ÖZET.md                    # Turkish feature summary
    ├── Forms/
    │   ├── MainForm.cs
    │   ├── MainForm.Designer.cs
    │   └── MainForm.resx
    ├── Services/
    │   ├── TeamsService.cs
    │   └── OutlookService.cs
    ├── Helpers/
    │   ├── ProcessManager.cs       # One WMI query, then kill children before parents
    │   ├── ProcessKillingHelper.cs
    │   ├── FileSystemManager.cs    # Directory delete with retry
    │   ├── DirectoryCleanupHelper.cs
    │   ├── ProcessHelper.cs
    │   ├── HealthCheckHelper.cs
    │   ├── RegistryHelper.cs
    │   ├── SystemRepairHelper.cs   # ipconfig /flushdns
    │   ├── FileHelper.cs           # C:\Users\<user>\... paths
    │   ├── UserHelper.cs
    │   ├── AdminHelper.cs
    │   └── Logger.cs
    └── Models/
        └── OperationResult.cs
```

### How the code is split

- `TeamsService` and `OutlookService` own the recovery steps for each application
- `DirectoryCleanupHelper` and `ProcessKillingHelper` are shared by both services
- `ProcessActionResult` has `CreateSuccess`, `CreatePartialSuccess`, `CreateFailure`, `CreateWarning`, and `CreateSkipped`
- The button handlers run the services asynchronously and pass a cancellation token

### Stack

- WinForms, `net8.0-windows`
- C# 12 collection expressions for the process-name lists
- `System.Management` 10.0.1 (`Win32_Process` parent and process ids)
- File logging with a 10-line buffer and a 5-second flush

## Technical notes

- Process trees come from a single `SELECT ProcessID, ParentProcessID FROM Win32_Process` query. Children are killed before the parent
- A success result from the first pass, including "this process is not running", is followed by a 5 second wait. A failure or partial success runs `taskkill /F /IM <name>.exe /T` and then waits 8 seconds
- Directory deletion tries 3 times. After an access-denied error it clears read-only attributes and waits `attempt * 1000` milliseconds (1 second, then 2 seconds). Other IO failures, including a locked file, use the same wait and leave attributes unchanged
- Office identity cleanup opens `HKEY_USERS\<SID>\Software\Microsoft\Office\16.0\Common\Identity\Identities` once and deletes its subkeys

## Cleaned paths

Paths are built as `C:\Users\<user>\` plus the suffix below. `<user>` is the profile selected in the window, which can differ from the administrator account running the tool.

### Microsoft Teams

| What is removed | Location under `C:\Users\<user>\` |
| --- | --- |
| New Teams cache | `AppData\Local\Packages\MSTeams_8wekyb3d8bbwe\LocalCache\Microsoft\MSTeams` |
| Legacy Teams cache | `AppData\Roaming\Microsoft\Teams\Cache` |
| Legacy Teams roaming folder | `AppData\Roaming\Microsoft\Teams` |
| Teams Meeting Add-in WebView2 | `AppData\Local\Microsoft\TeamsMeetingAddin\WebView2` |
| Edge WebView cache | `AppData\Local\Microsoft\EdgeWebView\EBWebView` |
| Teams logs | `AppData\Roaming\Microsoft\Teams\Logs` |
| Teams GPU cache | `AppData\Roaming\Microsoft\Teams\GPUCache` |
| Config files | `settings.json`, `desktop-config.json`, and `logs.txt` in `AppData\Roaming\Microsoft\Teams` |

The legacy roaming folder is its own delete. Cache, logs, GPU cache, and those three config files live under it, and the service also targets them by name.

### Classic Outlook

| What is removed | Location under `C:\Users\<user>\` |
| --- | --- |
| RoamCache | `AppData\Local\Microsoft\Outlook\RoamCache` |
| Forms cache | `AppData\Local\Microsoft\Forms` |
| Offline Address Books | `AppData\Local\Microsoft\Outlook\Offline Address Books` |
| Temp files | `AppData\Local\Microsoft\Outlook\Temp` |
| Logs | `AppData\Local\Temp\Outlook Logging` |
| Config files | `*.xml`, `*.dat`, and `outcmd.dat` in `AppData\Roaming\Microsoft\Outlook` |

### New Outlook

| What is removed | Location under `C:\Users\<user>\` |
| --- | --- |
| New Outlook cache | `AppData\Local\Packages\Microsoft.OutlookForWindows_8wekyb3d8bbwe\LocalCache\Microsoft\Outlook` |
| New Outlook local cache | `AppData\Local\Packages\Microsoft.OutlookForWindows_8wekyb3d8bbwe\LocalCache` |
| New Outlook WebView2 | `AppData\Local\Packages\Microsoft.OutlookForWindows_8wekyb3d8bbwe\LocalCache\Microsoft\EdgeWebView` |
| Outlook WebView2 data | `AppData\Local\Microsoft\EdgeWebView\EBWebView\Microsoft.OutlookForWindows` |
| Temp files | `AppData\Local\Microsoft\Outlook\Temp` |
| Logs | `AppData\Local\Temp\Outlook Logging` |

Outlook data files (OST and PST) are left in `AppData\Local\Microsoft\Outlook`.

## Security and safety

The tool asks for administrator rights so it can:

- Stop Teams, Outlook, Edge, and WebView2 processes
- Delete the cache folders above
- Open the selected user's registry hive
- Flush the DNS cache

Identity cleanup deletes the subkeys of that Office 16.0 identities key. DNS repair runs `ipconfig /flushdns`.

The first process stop uses `Process.Kill` on the WMI tree. A failed or partial result is followed by `taskkill /F /T`. Launch checks use `Process.Responding`. **İptal** cancels the token used by those steps. Actions are also written under `C:\ITRecoveryLogs`.

## Logging

File logs: `C:\ITRecoveryLogs\Log_yyyy-MM-dd.txt`

Levels written by `Logger` are `INFO`, `WARNING`, and `ERROR`. Error entries include the exception type, message, inner exception, and stack trace. The UI log is separate and is not written to that file by itself.

The file logger keeps up to 10 lines in memory and flushes on that threshold, every 5 seconds, and on shutdown.

## Troubleshooting

### Access denied

Run `ITRecoveryTool.UI.exe` and accept the administrator prompt. A non-elevated start stops at **Yetki Hatası**.

### A process is still running

When the first kill fails or only part of the tree exits, the tool runs `taskkill /F /IM <name>.exe /T` and waits 8 seconds.

### A folder cannot be deleted

The delete is tried 3 times. An access-denied failure clears read-only attributes before the next try. The waits between tries are 1 second and then 2 seconds. The log records the failing path.

### Teams or Outlook does not come back

The health check gives up after 30 seconds for Teams, 15 seconds for classic Outlook, and 25 seconds for New Outlook. The on-screen log still finishes, with a note that the first launch may ask for sign-in and settings again. Details are in `C:\ITRecoveryLogs`.

## Contributing

1. Fork the repository
2. Create a branch (`git checkout -b feature/amazing-feature`)
3. Commit with a message that says what changed
4. Push the branch
5. Open a pull request

Match the existing style. Add XML comments on new public helpers, and build the solution before opening the pull request. Try both Teams and Outlook on a machine where those apps are installed.

## License

MIT License. See [LICENSE](LICENSE). Copyright (c) 2026 Ferdi Kanat.

## Acknowledgments

- Teams and Outlook cleanup paths follow Microsoft's published troubleshooting guidance for cache and safe-mode startup
- Process trees use WMI so child processes are stopped before their parents

## Support

Report problems in [GitHub Issues](https://github.com/ferdi-kanat/ITRecoveryTool/issues).

## Version

The window title is **IT Recovery Tool v1.0**. `app.manifest` sets the assembly identity to `1.0.0.0`. The project file does not set `Version`, and there is no tagged release.

The current source includes Teams recovery, classic and New Outlook recovery, shared cleanup and process-stop helpers, optional Office identity cleanup, DNS flush, cancellation, health checks, and file logging.

---

Made for IT support teams.

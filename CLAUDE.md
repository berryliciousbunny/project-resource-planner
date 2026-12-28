# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

Project Resource Planner is a Windows desktop app for one local user: projects, tasks, resources, recaps, a timetable, sticky notes and daily inspiration. It is built with C# on .NET 10, Windows Forms, Blazor Hybrid, EF Core and SQLite.

## Commands

Run these from the repository root in PowerShell. They need the .NET 10 SDK.

```powershell
dotnet build ProjectResourcePlanner.sln
dotnet test tests/Planner.Tests                                                   # all tests
dotnet test tests/Planner.Tests --filter "FullyQualifiedName~DailySelectionIsStable"  # one test
dotnet run --project src/Planner.Desktop                                          # the Windows app
dotnet run --project src/Planner.Web                                              # browser version, http://localhost:5180
powershell -ExecutionPolicy Bypass -File .\publish-desktop.ps1                    # release build
```

- The release build goes to `dist/ProjectResourcePlanner-win-x64`. Exit the planner from its tray icon first: a running copy locks the files, and closing the window can leave it running in the tray.
- `Planner.Desktop` only runs on Windows. On other systems it compiles with `-p:EnableWindowsTargeting=true`, and `Planner.Web` and the tests run normally.

### Protect the real data

Both versions use the same live database, `%LOCALAPPDATA%\ProjectResourcePlanner\planner.db`, and apply migrations to it on startup. Set `PLANNER_DATA_DIR` to a scratch folder before running the app to try something out:

```powershell
$env:PLANNER_DATA_DIR = "$env:TEMP\planner-dev"
```

### Database migrations

After changing an entity or `PlannerDb` in `Models.cs`, add a migration (needs the `dotnet-ef` tool):

```powershell
dotnet ef migrations add DescriptiveName --project src/Planner.Web
```

Review the generated migration and snapshot. Do not edit migrations that are already committed. Running `dotnet ef database update` is not needed: the app migrates at startup, and the command only touches a separate design database.

## Architecture

- `src/Planner.Web` holds almost everything: Razor components, entities, data access and integrations. It is also the optional browser host (`PlannerHost.cs`).
- `src/Planner.Desktop` is a thin Windows shell. `PlannerWindow` shows the `Planner.Web` components in a `BlazorWebView`, `PlannerApplicationContext` owns the tray icon and exit behavior, and `DesktopNotes` draws the floating sticky notes as Windows Forms windows.
- `tests/Planner.Tests` has xUnit tests that run against temporary SQLite databases.
- `tools/Planner.Seed` is a one-off data importer. It is not in the solution, and its `--apply` options write to the live database.

Both hosts call `PlannerServices.Register` and `PlannerServices.Initialize`, so register shared services there. Behavior that differs per host goes behind an interface or option, such as `IBackupExport` (save dialog or download) and `DesktopNotesOptions`.

**Data access.** Components use `PlannerService`, injected as `Store` in `_Imports.razor`, and never `PlannerDb` directly. It is a singleton that takes a lock and opens a short-lived context for each call. `List<T>()` returns whole untracked tables that components filter in memory. `Save<T>()` inserts when `Id` is 0 and updates otherwise. Validation rules live in `PlannerService.Validate` and throw `ArgumentException` with a message the user will read.

**Pages.** Components that save data inherit `PlannerPage` and wrap the work in `Run(...)` or `RunAsync(...)`, which puts exception messages in `Error` for `<Feedback>` to show.

**Background updates.** `ReminderWorker` checks for due reminders every 15 seconds and raises `Changed`, which `MainLayout` listens to. `DesktopNotes` reads the notes again every 2 seconds, which is how edits in the planner reach the floating notes.

**Integrations.** `ProviderService` reads metadata for Notion, Gmail, Drive and GitHub links when the user asks for a refresh, using tokens from the `PLANNER_NOTION_TOKEN`, `PLANNER_GOOGLE_TOKEN` and `PLANNER_GITHUB_TOKEN` environment variables. `GitService` runs the local `git` and pushes only what the user confirmed in a preview.

## Conventions

- Store times in UTC (`StartUtc`, `DueUtc`). Convert with `PlannerPage.ToUtc` when saving and `ToLocalTime()` when showing. Use `DateOnly` for due and completion dates.
- Weeks start on Monday.
- Statuses, priorities, colors and resource kinds are plain strings compared in code, so changing one means finding every use and handling rows already saved.
- All styling is in `src/Planner.Web/wwwroot/app.css`. Use its color variables, and check Light and Dark. The dark colors are listed twice, for `Dark` and for `System`, so change both.
- Reuse `Dialog`, `Feedback`, `Icon`, `TaskRow`, `ProjectCard` and `RecapCard` rather than writing new markup. Add and edit forms open in a dialog.
- Do not commit `tools/seed-data/*.local.json`, databases or `dist/`. They hold personal data or build output and are in `.gitignore`.

### Blazor form traps

Both of these compile and then silently throw away what the user entered:

- Do not `@bind` a `<select>` to a `bool`. Bind to a string, as `itemType` does in `Schedule.razor`.
- Do not add `@bind:format` to `time` or `datetime-local` inputs. The browser sends seconds, so a format such as `HH:mm` fails to parse.

The tests cover data and routes, not forms. After changing a form, run the app and try it.

## Documentation

`README.md` covers use and setup. `docs/README.md` indexes the specifications, and `docs/12-developer-guide.md` is the closest to the code. Several specifications were written before the desktop app: `docs/04-architecture.md`, `docs/09-operations.md` and `docs/10-decisions.md` still partly describe a browser-only design, and `docs/05-data-design.md` lists entities and fields that were never built. When they disagree with the code, trust the code.

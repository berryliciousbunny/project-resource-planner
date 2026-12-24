# Project Resource Planner

A Windows desktop workspace for projects, resources, daily scheduling and inspiration. Built with Windows Forms, Blazor Hybrid, C#, EF Core and SQLite.

## Run the Windows app

Open `dist/ProjectResourcePlanner-recaps-win-x64/ProjectResourcePlanner.exe`, the newest build as of 23 December 2026. Keep the entire published folder together. The build includes .NET and requires the Microsoft Edge WebView2 Runtime. It opens in its own window without a browser, terminal or local web server.

The desktop app uses the same database location as the earlier browser version, `%LOCALAPPDATA%\ProjectResourcePlanner`. Close the earlier version before opening the desktop app.

## Build the desktop app

Install the .NET 10 SDK and run this from PowerShell in the project folder.

```powershell
.\publish-desktop.ps1
```

The script publishes a self-contained Windows x64 build to `dist/ProjectResourcePlanner-win-x64`, replacing the older build there. After running it, open the app from that folder instead. For development, run `dotnet run --project src/Planner.Desktop`.

## Browser version

The optional browser host remains available for development.

```powershell
dotnet restore ProjectResourcePlanner.sln
dotnet run --project src/Planner.Web
```

Open **http://localhost:5180**. The database is created and migrated on startup under `%LOCALAPPDATA%\ProjectResourcePlanner`. Set `PLANNER_DATA_DIR` before starting to use a different data directory.

## Use the planner

- Create a category and project, then add tasks, milestones, resource links and recaps on the project page.
- Use the dashboard for active priorities and recent recaps. Search projects, tasks and resource labels from the header.
- Open Daily workspace for sticky notes, calendar events, reminders and the day/week timetable.
- Add your own Bible verses, affirmations and quotes under the inspiration libraries. Start a lock-in session with a chosen or random quote.
- Select System, Light or Dark in the sidebar. Use Settings to download or restore a database backup.

Reminders appear in the app while it is running. Undismissed reminders appear as overdue after restart. The app does not send Windows notifications when closed.

## Connections

Add a resource of type Notion, Gmail, Drive or GitHub to a project. On the Integrations page, refresh the selected item's metadata. The application reads these optional process environment variables for provider access tokens.

| Variable | Use |
| --- | --- |
| `PLANNER_NOTION_TOKEN` | Notion page metadata |
| `PLANNER_GOOGLE_TOKEN` | Gmail thread and Drive file metadata |
| `PLANNER_GITHUB_TOKEN` | Optional GitHub repository metadata |

Tokens must be provided by the user and may expire. The app does not include an account sign-in or token renewal flow. Public GitHub repository metadata can be refreshed without a token. See [integration setup](docs/13-integration-setup.md) for supported identifiers and publishing behavior.

## Build and test

```powershell
dotnet build ProjectResourcePlanner.sln
dotnet test tests/Planner.Tests
```

The desktop publish script produces the Windows application. The browser host remains a separate development option.

## Repository

| Path | Contents |
| --- | --- |
| `src/Planner.Desktop` | Windows Forms and Blazor Hybrid desktop host |
| `src/Planner.Web` | Shared Razor components, persistence, provider adapters and optional browser host |
| `src/Planner.Web/Migrations` | EF Core database migrations |
| `tests/Planner.Tests` | Automated persistence and behavior tests |
| [docs](docs/README.md) | Product and technical documentation |

## Current scope

The application is designed for one local user. Provider refresh is manual and reads selected metadata. It does not synchronize full documents or mail. Git publishing uses an existing local Git repository and its configured upstream branch. Calendar recurrence and closed-app alerts remain future work.
# Project sections and Windows desktop notes

Open a project and use its Tasks, Resources, and Recaps tabs. Tasks are grouped into incoming and accomplished lists. Set a deadline when creating a task, or record a completion date when marking it Done. Newly completed tasks default to today's date.

In Daily workspace, double-click a timetable cell. Choose a project to-do to link the block, or leave it unlinked and enter a custom title.

For a floating Windows note, open Daily workspace, then select Save and stick to screen on a new note, or Stick to screen on an existing one. You can also right-click the tray icon and select New sticky note. The note can stay above other windows using Always on top. Changes to its text save automatically. Closing the note removes it from the desktop while keeping it in the planner.

When desktop notes are visible, closing the planner window keeps it running in the notification area. Use the tray icon to reopen the planner or select Exit planner to stop it. Desktop notes reappear when the planner starts again.

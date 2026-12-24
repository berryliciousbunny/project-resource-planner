# Developer guide

**Status** Implementation guide

## Application structure

The desktop host uses Windows Forms and Blazor Hybrid. Shared Razor components live in `Planner.Web` and call `PlannerService` for persistence and validation. `PlannerDb` defines the EF Core model. Provider metadata requests and local Git operations live in separate services. The optional browser host uses the same components and services.

| Location | Responsibility |
| --- | --- |
| `Program.cs` | Host configuration, service registration and startup migrations |
| `src/Planner.Desktop` | Windows desktop window, startup and native backup dialog |
| `PlannerServices.cs` | Shared service registration and database initialization |
| `Models.cs` | Entities and database mappings |
| `PlannerService.cs` | Local data operations, backups and reminder worker |
| `Components/Pages` | Routable application screens |
| `Components` | Shared layout, scheduling, notes and inspiration |
| `ProviderService.cs` | Selected provider metadata requests |
| `GitService.cs` | Local repository preview and confirmed push |
| `wwwroot/app.css` | Responsive layout and theme styles |

## Development workflow

1. Restore and build the solution from the repository root.
2. Run `dotnet run --project src/Planner.Desktop` to open the Windows app.
3. Add tests for changes to persistence or behavior.
4. Run the test project before committing changes.

## Database changes

The application applies EF Core migrations at startup. For model changes, use the matching EF Core command-line tool to create a migration from the web project. Review the generated migration and snapshot. Rehearse the upgrade with a backup copy of the database.

```powershell
dotnet ef migrations add DescriptiveName --project src/Planner.Web
dotnet ef database update --project src/Planner.Web
```

The design-time factory uses a separate design database path. The running application uses the data directory described in the root README.

## Test coverage

The test project uses isolated temporary SQLite databases. It covers project and task persistence, validation, daily selection stability, reminder dismissal and backup restoration. Browser interaction and real provider accounts require additional manual verification.

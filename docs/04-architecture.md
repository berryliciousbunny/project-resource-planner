# Architecture specification

**Status** Draft  
**Owner** Developer

## Approach

Use a local-first ASP.NET Core 10 application with Blazor Interactive Server components. Run the application on Windows and open its local address in a browser. Use EF Core 10 with SQLite for persistent data. The initial deployment has one user and one local database.

Microsoft documents the [.NET support lifecycle](https://learn.microsoft.com/lifecycle/products/microsoft-net-and-net-core), [Blazor render modes](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/render-modes?view=aspnetcore-10.0) and [SQLite provider](https://learn.microsoft.com/en-us/ef/core/providers/sqlite).

## Components

| Component | Responsibility |
| --- | --- |
| Planner.Web | Blazor pages, forms, theme and application startup |
| Planner.Core | Project entities, value definitions and domain rules |
| Planner.Application | Project, task, recap and resource use cases |
| Planner.Infrastructure | EF Core persistence, local resource handling and service adapters |
| Planner.Tests | Automated domain and persistence tests |

Keep UI components dependent on application services. Keep external service response models in their adapters. Use dependency injection for component composition.

The initial implementation combines these responsibilities in the `Planner.Web` project, with a separate test project. Split assemblies when the application grows. See the [developer guide](12-developer-guide.md) for the current source layout.

## Runtime behavior

1. A user action invokes an application service.
2. The service validates the request and saves changes through EF Core.
3. A successful change records an activity entry in the same transaction where practical.
4. The UI refreshes the affected view and displays validation or operation results.

Use a short-lived database context per operation. Blazor server circuits can last longer than a database operation, so avoid keeping a context for the lifetime of a component. Use a context factory where appropriate.

## Background work

Begin with manual refresh for integrations. If scheduled refresh is added, use a hosted background service with cancellation, bounded retries and per-connection status. Local views must remain available when a remote service is unavailable.

Use a hosted service to evaluate due reminders while the application is running. Persist reminder state and publish in-app notifications to the UI. The local web host cannot deliver alerts while it is stopped. A Windows companion can be evaluated if that behavior becomes necessary.

## Storage and deployment

Store application data under the user's local application-data directory. Keep project resources at their existing locations. Publish a Windows build and document startup and backup procedures. Use SQLite-compatible migrations and rehearse upgrades against a backup copy.

## Testing

Use xUnit for domain tests and a temporary SQLite database for persistence tests. Exercise key workflows through the browser before each release. Review [the test plan](08-test-plan.md) for acceptance coverage.

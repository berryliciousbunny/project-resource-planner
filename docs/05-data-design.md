# Data design

**Status** Draft  
**Owner** Developer

## Entities

| Entity | Main fields | Relationship |
| --- | --- | --- |
| Project | Id, Name, Description, Status, Priority, CategoryId, DueDate, CreatedAt, UpdatedAt | Optional category; owns tasks, milestones, recaps and resource links |
| Category | Id, Name, IsArchived | One to many projects |
| Tag | Id, Name | Many to many projects through ProjectTag |
| ProjectTask | Id, ProjectId, Title, Status, DueDate, CompletedAt | Belongs to a project |
| Milestone | Id, ProjectId, Title, DueDate, Status | Belongs to a project |
| Resource | Id, ProjectId, Label, Type, Locator, IsPinned, LastCheckedAt | Reference to an existing file, folder or URL |
| Recap | Id, ProjectId, RecapDate, Accomplishments, Blockers, Decisions, NextActions, IsDraft | Belongs to a project |
| Activity | Id, ProjectId, EventType, Summary, OccurredAt | Belongs to a project |
| ExternalReference | Id, ResourceId, Provider, ExternalId, LastRefreshedAt | Maps a resource to a provider item |
| Connection | Id, Provider, DisplayName, State, LastRefreshAt | Tracks a configured integration |
| Preference | Key, Value | Stores local application preferences |
| StickyNote | Id, ProjectId, Text, Color, IsPinned, IsArchived, UpdatedAt | Optional project association |
| CalendarEvent | Id, Title, StartAt, EndAt, TimeZoneId, ProjectId | Optional project association |
| Reminder | Id, CalendarEventId, DueAt, State, SnoozedUntil | Belongs to a calendar event |
| TimeBlock | Id, Title, Description, Color, StartUtc, EndUtc, ProjectId, TaskId | Optional project and task associations |
| Verse | Id, Text, Reference, Translation | User-managed verse library |
| Affirmation | Id, Text, IsArchived | Personal affirmation library |
| Quote | Id, Text, Attribution, IsArchived | Personal focus quote library |
| DailySelection | LocalDate, VerseId, AffirmationId | Stores the daily selection |
| FocusSession | Id, QuoteId, StartedAt, EndedAt | Records an optional quote session |

## Rules

- Require a nonblank project name and task title. Trim surrounding whitespace.
- Category names are unique after normalization. Archiving a category preserves existing assignments.
- Project progress equals completed tasks divided by total tasks. Display “No tasks” when the total is zero. Milestones are tracked separately.
- Store timestamps in UTC and display them in local time. Store date-only deadlines as dates.
- Archiving a project preserves its history. Removing a resource reference leaves the external target unchanged.
- Keep provider identifiers stable across refreshes to avoid duplicate references. Store only metadata needed for the selected workflow.
- Require event and time-block end times to follow start times. Store instants in UTC with the originating time-zone identifier. Preserve the intended local time when editing schedules.
- Enforce one daily selection per local date. Keep referenced inspiration entries available for historical selections when archived.

## Status definitions

Project statuses are Planning, Active, Paused, Completed and Archived. Task statuses are To do, In progress and Done. Priority values are Critical, High, Medium and Low.

## Lifecycle

Apply schema changes through versioned EF Core migrations. Create a consistent backup before an upgrade. Validate restoration against a separate data location before replacing the current database.

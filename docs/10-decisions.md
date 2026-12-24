# Decision log

**Status** Initial planning decisions  
**Owner** Project owner

## Accepted for planning

| ID | Decision | Rationale |
| --- | --- | --- |
| D01 | Windows-first, single-user deployment | Matches the owner's personal workflow and limits initial scope |
| D02 | ASP.NET Core 10 with Blazor Interactive Server | Supports a C#-centered application with interactive browser UI |
| D03 | EF Core 10 with SQLite | Provides local relational storage in a single database file |
| D04 | Store resource references | Preserves existing folders and avoids duplicating files |
| D05 | Manual recaps and activity history first | Delivers catch-up value without requiring an AI service |
| D06 | Explicit external linking and manual refresh | Keeps initial integration behavior understandable and testable |
| D07 | In-app sticky notes and running-app alerts for the first release | Provides a daily workspace without requiring a separate desktop companion |
| D08 | User-managed inspiration libraries | Allows personal verses, affirmations and quotes without requiring a content service |

## Open decisions

| Topic | Decision needed | Timing |
| --- | --- | --- |
| UI styling | Choose custom CSS or a component library after a small prototype | M1 |
| Windows packaging | Choose a launcher or desktop host after evaluating local startup | M4 |
| Progress weighting | Decide whether task counts are sufficient or milestones need weights | After pilot |
| Recap drafting | Decide whether to add an optional AI provider and what content may be shared | M7 |
| Synchronization | Decide whether any provider needs two-way updates | After integration pilot |
| Closed-app reminders | Decide whether to add a Windows companion | After daily workspace pilot |
| Verse content source | Evaluate an optional licensed or public-domain feed | After pilot |

## Revision history

| Date | Change |
| --- | --- |
| 22 December 2026 | Initial documentation baseline created |
| 22 December 2026 | Added daily workspace requirements and decisions |

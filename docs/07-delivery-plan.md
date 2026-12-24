# Delivery plan

**Status** Draft  
**Owner** Project owner

## Delivery approach

Deliver a usable local release first. Review each milestone against the requirements before starting the next. Estimates depend on available development time and are deliberately expressed as milestones.

| Milestone | Deliverables | Exit criteria |
| --- | --- | --- |
| M1 Foundation | Solution, local startup, SQLite migrations, layout and themes | Application starts on Windows and retains theme preference |
| M2 Project tracking | Projects, categories, tasks, milestones and priorities | FR-01 through FR-04 pass |
| M3 Resource workspace | Local references, links, pinning and search | FR-06 and FR-07 pass |
| M4 Catch-up release | Recaps, activity history, backup and restore | FR-05, FR-08 and FR-09 pass; restore rehearsal succeeds |
| M5 Connected workspace | Notion and Drive linking and refresh | Selected items refresh without duplicates |
| M6 Mail and source | Gmail threads, GitHub activity and confirmed push | FR-10 and FR-11 pass |
| M7 Review | Usability fixes and optional recap drafting assessment | Owner reviews pilot feedback and approves follow-up scope |
| M4B Daily workspace | Sticky notes, calendar, running-app reminders, timetable and inspiration libraries | FR-12 through FR-17 pass |

## Dependencies

M2 requires the persistence foundation. M3 and M4 depend on project records and activity tracking. Connected features depend on provider access and stable external reference mappings. Publishing requires a local repository with an existing remote and pending commits.

M4B follows M2 and precedes connected features. Reminder delivery depends on the local application running. Review closed-app alert needs during the pilot.

## Risks

| Risk | Impact | Response |
| --- | --- | --- |
| Scope grows across integrations | Local release is delayed | Complete the local workflow before provider work |
| Remote service changes or limits | Refresh becomes unreliable | Isolate adapters and retain last successful results |
| Local paths move | Resources cannot be opened | Show missing state and allow relinking |
| Recaps become another chore | Catch-up feature goes unused | Prefill recent activity and keep manual fields brief |
| Data loss during upgrades | Project history is unavailable | Rehearse backup and restore before migrations |

## Change control

Record proposed changes with their user value, affected requirements and delivery impact. The project owner decides whether to include them in the current milestone or backlog.

# Product requirements

**Status** Draft  
**Owner** Project owner

## Functional requirements

| ID | Requirement | Acceptance criteria |
| --- | --- | --- |
| FR-01 | Manage projects | Create, edit, pause, complete and archive a project. Archived projects remain available in an archive view. |
| FR-02 | Organize projects | Create and rename categories, assign a category and add tags. Category removal requires reassignment or clearing the category. |
| FR-03 | Prioritize work | Set priority and status. The dashboard lists active projects in priority order with a stable tie-breaker. |
| FR-04 | Track work | Create tasks and milestones with status and optional due dates. Show completed task count and calculated progress. |
| FR-05 | Catch up | Record dated recaps with accomplishments, blockers, decisions and next actions. Show recent activity alongside the latest recap. |
| FR-06 | Manage resources | Attach local file or folder paths and web links to a project. Pin, rename, open and remove references without deleting underlying files. |
| FR-07 | Search | Search project names, task titles and resource labels. Filter results by project status and category where applicable. |
| FR-08 | Appearance | Offer light, dark and system themes. Preserve the selected setting across restarts. |
| FR-09 | Back up and restore | Export a consistent backup and restore it after confirming replacement of current data. Validate the backup before replacement. |
| FR-10 | Connect services | Allow the user to link selected Notion pages, Gmail threads, Drive items and GitHub repositories. Show connection and refresh status. |
| FR-11 | Publish commits | In the integration release, show the repository, remote, branch and pending commits before a user-confirmed push. Report the result. |
| FR-12 | Use sticky notes | Create, edit, pin, color and archive in-app notes. Notes persist across restarts and can optionally link to a project. |
| FR-13 | View calendar and alerts | Create dated events with optional reminders. Show upcoming events and deliver due alerts while the application is running. Allow dismissal or snooze. |
| FR-14 | Schedule time | Create, move and resize time blocks in a daily or weekly timetable. Link blocks to projects or tasks and flag overlaps. |
| FR-15 | Read a daily Bible verse | Display a verse with its reference and translation. Let the user enter or replace verses and retain the selection for the day. |
| FR-16 | Use affirmations | Create, edit and archive personal affirmations. Display a selected affirmation in the daily workspace. |
| FR-17 | Run a focus quote session | Create, edit and archive personal quotes. Start a focus session with a selected or randomly chosen quote and end it explicitly. |

## Quality requirements

- The application runs locally on Windows and remains useful without internet access for local features.
- Primary controls support keyboard navigation and visible focus. Status is communicated with text as well as color.
- Failed operations show a useful message and preserve existing user input where possible.
- Project changes and recaps carry timestamps. Display dates in the user's local time zone.
- External refresh failures must not prevent access to local projects.

## Scope and priority

FR-01 through FR-09 and FR-12 through FR-17 are local release requirements. FR-10 and FR-11 follow in the integration release. Automated recap drafting is a candidate enhancement requiring separate scope approval.

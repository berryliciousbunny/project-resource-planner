# Test plan

**Status** Draft  
**Owner** Developer

## Approach

Test domain rules with xUnit, persistence against a temporary SQLite database and user journeys in a Windows browser. Use controlled provider responses for automated integration tests and selected test accounts for manual checks when available.

## Acceptance coverage

| Test | Requirements | Expected result |
| --- | --- | --- |
| T01 Project lifecycle | FR-01, FR-02 | Create, edit, categorize and archive a project; archived history remains available |
| T02 Priority and progress | FR-03, FR-04 | Dashboard order is stable and task completion updates progress; zero tasks displays No tasks |
| T03 Catch up | FR-05 | Save a recap and reopen it with the correct date, next action and recent activity |
| T04 Resources | FR-06 | Pin and open a reference, identify a missing path and remove a reference without deleting its target |
| T05 Search | FR-07 | Matching projects, tasks and resource labels appear with applicable filters |
| T06 Appearance | FR-08 | Light, dark and system selection work and persist after restart |
| T07 Recovery | FR-09 | Restore a valid backup in a separate location and verify records; reject an invalid backup |
| T08 Providers | FR-10 | Link and refresh selected items; repeated refresh creates no duplicates and failure retains previous metadata |
| T09 Publishing | FR-11 | Show destination and pending commits, require confirmation and report success or failure |
| T10 Sticky notes | FR-12 | Create, pin, edit and archive a note; verify persistence after restart |
| T11 Calendar and reminders | FR-13 | Display a due alert while running; dismiss and snooze it without duplicate delivery |
| T12 Timetable | FR-14 | Open the editor from a cell, change times and color, link a project to-do, flag overlap and reject an end before its start |
| T13 Daily verse | FR-15 | Show the reference and translation; retain the daily selection after restart |
| T14 Affirmations | FR-16 | Add, edit and archive a personal affirmation |
| T15 Focus quotes | FR-17 | Add a personal quote, start and end a session, and verify archived quotes are excluded from selection |

## Additional checks

Check keyboard-only navigation, visible focus, readable contrast in both themes and useful empty states. Verify local features remain usable with no internet connection. Exercise cancellation and error messages for long-running refreshes.

Check reminders and time blocks across midnight and daylight-saving transitions. Restart after a reminder is due and verify the overdue behavior described in the daily workspace specification.

## Release criteria

All requirements in the release scope have passing acceptance tests. Resolve issues that prevent normal use or data recovery. Record remaining defects and owner decisions before release.

## Evidence

Record test date, build identifier, result and relevant issue reference. Keep test data separate from the owner's working database.

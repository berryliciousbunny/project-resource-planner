# User experience specification

**Status** Draft  
**Owner** Project owner

## Navigation

Use a persistent sidebar with Dashboard, Projects, Tasks, Resources, Recaps, Daily workspace, Categories, Integrations and Settings. Keep global search and the theme control in the header. On narrow screens, collapse the sidebar into a menu.

## Dashboard

Place priority projects first, followed by due tasks, recent activity and projects not recently reviewed. Each project card shows name, status, priority, progress and the next action. Provide a prominent New project action and an informative empty state.

## Project detail

Use an overview with status, priority, category, due date and progress. Provide sections for Tasks, Milestones, Resources, Catch up and Activity. Keep pinned resources and the next action visible near the top.

## Catch up

Show the latest recap with its date, followed by recent task changes and linked activity. The recap editor has fields for accomplishments, blockers, decisions and next actions. Save drafts without requiring every field. Clearly identify projects without a recap.

## Resource library

Show label, type, project, pinned state and last checked time. Open a local resource through the Windows host or navigate to a web link. Mark missing local paths and offer an edit action. Removing a reference leaves its target untouched.

## Interaction standards

- Use consistent buttons, labels and validation messages across forms.
- Provide keyboard focus indicators and descriptive accessible names for icon buttons.
- Use text labels alongside status colors and check contrast in both themes.
- Confirm archive, restore and publishing actions where their consequences warrant it.
- Preserve filters when returning from a project detail page during a session.

## Theme behavior

Offer System, Light and Dark. System follows the operating system preference. Store the explicit selection in application preferences and apply it on startup.

## Daily workspace

Show today's timetable, upcoming reminders, pinned notes and daily inspiration. Provide calendar and week views for scheduling. Keep note editing quick and show active alerts in an accessible notification area. See the [daily workspace specification](11-daily-workspace.md) for behavior and edge cases.

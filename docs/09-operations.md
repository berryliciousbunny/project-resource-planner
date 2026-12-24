# Local operations guide

**Status** Draft procedure for the planned application  
**Owner** Project owner

## Deployment model

The desktop application opens in a Windows window using Blazor Hybrid. Open `ProjectResourcePlanner.exe` in the published folder and keep its accompanying files together. The self-contained x64 build requires the Microsoft Edge WebView2 Runtime. No local web server is started.

## Daily use

1. Start the application and open the displayed address.
2. Review priority projects and due tasks on the dashboard.
3. Open a project and review its latest catch-up entry.
4. Update tasks, resources and the next action as work progresses.
5. Save a recap before leaving a project for an extended period.

Use the Daily workspace to review time blocks, pinned notes and inspiration. Keep the application running for timely in-app reminders. On restart, review the overdue reminders list.

## Data location

Use a dedicated directory under the current Windows user's local application data. Display the resolved location in Settings. Project resources remain in their original locations and require separate backup if needed.

## Backup and restore

Provide a backup action that creates a consistent copy of the application database. Record the backup date and application version. Keep copies in a location chosen by the owner.

To restore, select a backup, validate it and preview the replacement. Create a backup of the current data before confirming replacement. After restoring, verify project counts, sample tasks and recaps. Retain the previous copy until verification is complete.

## Updates

Review release notes, create a backup and close the application before replacing the published build. Start the new version and verify migration results and the dashboard. If an upgrade fails, preserve the existing data and use the documented restore procedure with a compatible build.

## Common problems

| Symptom | Check |
| --- | --- |
| Browser does not open | Read the launcher output and open the displayed local address manually |
| Resource is missing | Check whether the original file or folder moved, then update its reference |
| Provider refresh fails | Review the connection status and last successful refresh; retry when the service is available |
| Restore is rejected | Check that the selected file is a valid backup from a compatible version |

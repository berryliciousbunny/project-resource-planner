# Daily workspace specification

**Status** Draft  
**Owner** Project owner  
**Requirements** FR-12 through FR-17

## Purpose

Provide a daily planning area for quick notes, calendar commitments, time blocks and personal inspiration. The dashboard links to this area and shows a compact summary of today's schedule and pinned notes.

## Sticky notes

Users can create a note from the daily workspace or a project page. Each note has text, an optional project, a color and a pinned state. Save changes explicitly or show a clear saved indicator if autosave is implemented. Archive notes to remove them from the active board. Provide an archive view for restoring notes.

Notes live inside the application. In the Windows app, a note can also be stuck to the screen, where it stays while the planner is minimized or closed to the tray. Color is decorative and never the only way to identify a note.

## Calendar and reminders

Provide month, week and day views. An event has a title, start, end, optional project and optional reminder. Let the user edit or cancel an event and change its reminder. The reminder panel shows upcoming and overdue reminders.

While the application runs, a due reminder appears in the app. The user can dismiss it or snooze it to a chosen time. Persist dismissal and snooze state so a refresh does not duplicate the alert. On restart, show undismissed past-due reminders in the overdue list. Alerts do not appear while the application is stopped in the initial design.

Use the event's time zone when entering or editing times. Handle ambiguous or nonexistent local times during daylight-saving changes by asking the user to select a valid time. Recurrence and Windows notifications are future decisions.

## Timetable

Show a weekly table with Monday to Sunday columns and Morning, Noon and Evening rows. Offer an option to hide weekends and a month view for calendar navigation. Double-click a cell or select Add to open the editor.

A time block has a title, description, start and end dates and times, a pastel color and optional project and task links. Selecting a project to-do fills the title when it is empty. Select an existing block to edit its details.

Flag overlapping blocks and allow the user to decide whether the overlap is intentional. Keep calendar events and time blocks distinct. Events represent commitments and reminders, while blocks represent planned work. Show both in the daily view to help identify scheduling conflicts.

## Daily Bible verse

Display the verse text, biblical reference and translation name. The user can add verses to a personal library and select one for the day. If no selection exists, choose at random from the active library, skipping recently shown verses, and retain that choice for the local date. If the app stays open past midnight, show the new day's verse. Show an empty state when the library is empty.

Any bundled or automatically fetched translation requires an appropriate source and permission to display its text. The initial design uses user-entered verses and does not require an external feed.

## Affirmations

Allow the user to add, edit and archive affirmations. Show a daily selection from active entries and provide a control to choose another. Retain the selection for the day. Display an empty state with an Add affirmation action when no entries exist.

## Lock-in quote session

Provide a focused view for a short motivational quote session. The user can add, edit and archive personal quotes, with optional attribution. Start a session by choosing a quote or requesting a random active quote. Show the quote prominently with an End session control. Record the start and end times for an optional session history.

The first version has no enforced timer or distraction blocking. A session does not change project status or start a timetable block automatically.

## Acceptance walkthrough

1. Add and pin a project note, restart the app and confirm it remains visible.
2. Schedule an event with a reminder, observe the alert while running, then snooze and dismiss it.
3. Move a work block into an occupied slot and verify the overlap indication.
4. Add a verse with its reference and translation, an affirmation and a personal quote.
5. Reopen the daily workspace and confirm the daily selections remain stable.
6. Start and end a quote session, then archive a quote and confirm it is excluded from random selection.

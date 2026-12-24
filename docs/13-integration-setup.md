# Integration setup

**Status** Implementation guide

## Supported links

| Resource type | Location |
| --- | --- |
| Notion | Page URL or page ID |
| Gmail | Gmail API thread ID or a link containing the hexadecimal thread ID |
| Drive | File or folder URL, or its ID |
| GitHub | Repository URL or owner/repository |
| Repository | Absolute path to a local Git working folder |

Create the resource on its project page. Open Integrations and select Refresh metadata. The last successful result and refresh date remain visible on the resource. A failed refresh displays an error.

## Provider access

The running process reads `PLANNER_NOTION_TOKEN`, `PLANNER_GOOGLE_TOKEN` and `PLANNER_GITHUB_TOKEN` from its environment. The Google token must cover the requested Gmail and Drive items. The app does not acquire or renew these tokens. Restart the app after changing its process environment.

Notion refresh retrieves a page title. Gmail refresh retrieves a thread subject. Drive refresh retrieves a name and modification time. GitHub refresh retrieves the latest commit message. These operations do not import full content or change the provider's records.

## Git publishing

Git must be available to the application process. Add a Repository resource pointing to an existing local working folder with a configured upstream branch. On Integrations, choose the repository and select Preview push. Review the remote, destination branch and commits before confirming publication.

The preview compares the local branch with its local upstream tracking reference. The application checks the preview again before pushing. Git reports a failed push if the remote rejects the update. The app does not create commits or force-push.

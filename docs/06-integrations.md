# Integration specification

**Status** Draft  
**Owner** Developer

## Scope

Integrations follow the local release. Each provider adapter maps selected external items to project resources and reports refresh status. Begin with explicit linking and manual refresh. Keep the external service authoritative for its content.

## Provider capabilities

| Provider | Initial behavior | Later option |
| --- | --- | --- |
| Notion | Link selected pages and display titles and links | Import selected task records or publish reviewed recaps |
| Gmail | Link selected threads and show relevant message dates and subjects | Include selected updates in a recap draft |
| Google Drive | Link selected files and folders and refresh metadata | Show recently modified linked files |
| GitHub | Link repositories and show branch and commit activity | Offer a user-confirmed push of existing local commits |

Provider references are [Notion API](https://developers.notion.com/reference/intro), [Gmail API](https://developers.google.com/workspace/gmail/api/guides), [Drive API](https://developers.google.com/workspace/drive/api/guides/about-sdk) and [GitHub push documentation](https://docs.github.com/en/get-started/using-git/pushing-commits-to-a-remote-repository).

## User experience

Show the connected account, linked items, last successful refresh and any actionable error. Allow the user to disconnect a provider and choose whether to retain previously linked references. Ask before making changes to external content.

## Publishing commits

The push action applies to an existing local repository. Display the remote, destination branch and commits awaiting publication. Require confirmation and show the outcome. If the remote has diverged, stop and direct the user to resolve the repository state using their preferred Git workflow. Do not automatically rewrite remote history.

## Reliability

Respect provider pagination and service limits. Retain the last successful metadata when a refresh fails and indicate its age. Refreshing the same item must not create duplicates. Avoid copying full message bodies or document contents unless a later feature explicitly needs them.

# Onplana

Onplana is project and portfolio management with AI: projects, tasks, Gantt schedules, timesheets, an issue log and approvals in one workspace. This connector lets a flow, an app or a Copilot Studio agent create and change work in Onplana, log and approve time, file issues, and start when work changes.

## Publisher: Onplana

## Prerequisites

- An Onplana workspace (onplana.com). Actions work on every plan except where noted: the timesheet actions need a plan with time tracking (Professional and above), Create a project from a template needs templates (Professional and above).
- The trigger needs the Business plan or above. On a lower plan Onplana refuses the subscription with HTTP 402 and the flow cannot be saved.
- The trigger also needs an Owner or Admin of the workspace, since it creates a webhook.

## Supported Operations

### Triggers

- **When an event happens in Onplana (Business plan)** (`WhenAnEventHappens`): starts the flow when a task is created, updated or changes status, a project is created or updated, or a comment is added. The flow receives the event name, the time and the ids of what changed.

### Actions

Tasks:

- **List my tasks** (`ListMyTasks`): the tasks you hold or collaborate on, with optional search and due date filters.
- **List the tasks in a project** (`ListProjectTasks`): every task in one project, subtasks included.
- **Get a task** (`GetTask`): one task by id, for example the task an event named.
- **Create a task** (`CreateTask`): a task in a project, with status, priority, assignee and dates.
- **Update a task** (`UpdateTask`): changes status (To do, In progress, Review, Done or Blocked), title, priority, assignee, dates or progress.
- **List the comments on a task** (`ListTaskComments`) and **Add a comment to a task** (`AddTaskComment`), including replies.

Projects:

- **Get a project** (`GetProject`): one project with its tasks and members.
- **Update a project** (`UpdateProject`): name, description, status or dates.
- **Create a project from a template** (`CreateProjectFromTemplate`): a new project from one of your templates or a built-in one.

Issues (every plan):

- **List issues** (`ListIssues`), **Get an issue** (`GetIssue`), **Create an issue** (`CreateIssue`), **Update an issue** (`UpdateIssue`) and **Resolve an issue** (`ResolveIssue`), on a project or for the whole workspace.

Timesheets (time tracking):

- **List timesheet entries** (`ListTimesheetEntries`): your entries for a week or a date range, or everyone's for a manager or approver.
- **Log time on a task** (`LogTime`): a draft entry on your own timesheet.
- **Submit my timesheet week** (`SubmitTimesheetWeek`): sends your draft entries for a week to your approvers.
- **Approve a submitted timesheet week** (`ApproveTimesheetWeek`): approves one person's submitted week, if you are one of their approvers.

## Obtaining Credentials

The connector authenticates with an Onplana personal access token.

1. Sign in to Onplana and open **Settings**, then **Developer**.
2. Choose **New token**, name it, and tick the scopes your flows use: Read tasks, Write tasks, Read projects, Write projects, Read timesheets, Write timesheets, and Manage webhooks for the trigger.
3. Copy the token (it starts with `pat_`; it is shown once).
4. When you create the connection, enter `Bearer ` followed by the token, for example `Bearer pat_...`.

A token missing a scope still connects; only the operations that need it are refused (HTTP 403).

## Getting Started

1. Create a connection with your token.
2. Build a flow with **When an event happens in Onplana**, choose `task.status_changed`, and add a step that posts to a Teams channel when a task reaches Done.
3. Or schedule a weekly flow that runs **Submit my timesheet week** for the week that just ended.

## Known Issues and Limitations

- Event payloads carry ids (and a task's title on creation), not the whole record.
- Creating a risk is not offered: Onplana's risk writes are not open to tokens.
- There is no timesheet-submitted or approval-requested event yet, so those cannot start a flow.
- The connector talks to Onplana's hosted service at api.onplana.com. An Enterprise+ dedicated deployment needs its own custom connector with its own host.

## Frequently asked questions

**Why does the trigger fail with 402?** Triggers use Onplana webhooks, which are part of the Business plan and above.

**Why does an action fail with 403?** The token lacks the scope for that operation, or your role in the workspace does not allow it.

## Deployment Instructions

Use the `paconn` CLI to deploy this connector as a custom connector in your environment:

```
paconn create --api-def apiDefinition.swagger.json --api-prop apiProperties.json --icon icon.png
```

# GetMattered MCP

GetMattered is a job search agent. This connector adds the GetMattered MCP server to an agent as a tool. The agent can then find jobs that fit the signed-in person and rank them by fit. It can tailor their resume for a posting and apply on the employer's own hiring system once the person says yes. GetMattered reaches 30+ hiring systems, Workday among them. An application counts as sent only when the employer confirms it, with a linked receipt or a confirmation screenshot.

## Publisher: GetMattered

## Prerequisites

You need a GetMattered account. You can create one at https://getmattered.com during the first sign-in. A free account can send five applications. Paid plans are listed at https://getmattered.com/pricing.

## Supported Operations

The connector has one operation, InvokeMCP. It speaks MCP over Streamable HTTP to https://mcp.getmattered.com/mcp. The agent reads the tool list from the server, so new tools appear without a connector update.

Tools that only read:

- Get Job Matches: the jobs GetMattered matched for the person, best fit first.
- Search Jobs: search every open job GetMattered can apply to, by words, place, seniority and job type.
- Get Applications: every application and its state, with the employer's confirmation when there is one.
- Get Profile and Get Account: the person's profile, plan and balance.
- Get Recruiter Inbox: employer replies to the person's applications.

Tools that change the account or act outside it:

- Apply to Job and Approve Applications: prepare an application, then send it after the person's yes.
- Cancel Applications and Reject Applications: stop an application before it is sent.
- Score Resume, Optimize Resume and Generate Cover Letter: resume work for one posting.
- Reply to an Employer Email and Send a Follow-up Email: write to an employer in the person's name.

Tools that apply or send email carry the MCP destructive hint, so the agent can ask the person before it calls them.

## Obtaining Credentials

The connector signs in with OAuth 2.0. When you create a connection, a GetMattered sign-in window opens. Sign in, read the consent page and choose Agree and connect. You do not need an API key.

The connection asks for these scopes:

- `mcp:read` reads matches, applications, the resume and the inbox, and keeps changes inside the account.
- `mcp:send` applies to jobs and sends email in the person's name.
- `offline_access` keeps the connection signed in with a refresh token.

## Getting Started

1. In Copilot Studio, open your agent and go to Tools.
2. Select Add a tool, search for GetMattered and select it.
3. Create a connection and sign in to GetMattered.
4. Select Add to agent.
5. Ask the agent: "Show my top job matches."

To apply, ask the agent to apply to a match. It prepares the application and asks you before it sends anything.

## Known Issues and Limitations

- Each IP address may make 300 requests a minute. Over that, the server answers 429 with a Retry-After header.
- GetMattered applies only on the hiring systems it supports. A posting on another system ends without being sent, and the answer says why.
- Applying and resume work spend the account's tokens. Reads, approvals and cancellations are free.
- Sending an application cannot be undone.

## Frequently Asked Questions

### Where do I see what an application sent?

The tracker at https://getmattered.com keeps the employer's confirmation for every sent application.

### How do I disconnect?

Delete the connection in Copilot Studio. You can also withdraw access in GetMattered account settings.

## Deployment Instructions

Run these commands with the [Power Platform Connectors CLI](https://learn.microsoft.com/connectors/custom-connectors/paconn-cli) from this folder:

```
paconn login
paconn create --api-def apiDefinition.swagger.json --api-prop apiProperties.json --icon icon.png
```

Then set the client ID and secret on the connector's Security tab, create a connection, and add the connector to an agent as a tool.

# Directus MCP

Directus is the collaborative backend and self-hostable headless CMS over any database. It gives teams a no-code interface to their data, with permissions on every collection and field.

Directus MCP connects your agents to a Directus project. An agent reads the data model, queries and changes items, manages files and runs flows. With an admin token it can also change the data model and build flows. Every call runs with the permissions of the access token you connect with, so the agent can only do what that token's user can do.

Directus runs on Directus Cloud or on your own infrastructure. Each connection points at your own Directus project, so one connector serves every Directus deployment.

## Publisher: Monospace, Inc.

Directus is built by Monospace, Inc. Website: https://directus.com/

## Prerequisites

1. A Directus project on version 11.12 or later, reachable over public HTTPS. Copilot Studio calls it from the Microsoft cloud, so `localhost` and private-network addresses don't work.
2. MCP turned on for the project. MCP is off by default: in Directus, go to Settings, AI, and turn on **MCP Server**. To let agents delete items, also turn on **Allow Deletes**.
3. A Directus user with a static access token. We recommend a dedicated user for agents, with a role that grants only the access the agent needs.
4. If that role doesn't have App Access, give it read access to `directus_collections`, `directus_fields` and `directus_relations`. The `schema` tool needs them to describe the data model.

## How to get your access token and project URL

1. Sign in to Directus as an administrator.
2. Go to the User Directory and open the user the agent will act as, or create one.
3. Scroll to **Token**, generate a token and copy it, then save the user. The token doesn't work until you save.
4. Your project URL is the address you open Directus at, without `/admin`, for example `https://example.directus.app`. The MCP endpoint is that URL followed by `/mcp`.

## Create a connection

1. Add Directus MCP as a tool to your agent.
2. Create a connection:
   - **Project URL**: `https://{your-project}`, for example `https://example.directus.app`.
   - **Access token**: paste the token only. The connector sends it as `Authorization: Bearer <token>`.
3. Create one connection per project.

## Tools

The agent discovers the tools at run time through `tools/list`. The tools listed depend on your Directus version and on the token's user.

Tools in Directus 12.8.0 and later:

| Tool | What it does | Who sees it |
|---|---|---|
| `schema` | Reads an overview of the data model: collections, fields and relationships. | Everyone |
| `items` | Creates, reads, updates and deletes items in your collections, such as articles, products or pages. | Everyone |
| `files` | Reads, updates and deletes file records, and imports files from a URL. | Everyone |
| `folders` | Creates, reads, updates and deletes file folders. | Everyone |
| `assets` | Reads the contents of an image or audio file so the agent can inspect it. | Everyone |
| `trigger-flow` | Runs an active manual flow. | Everyone |
| `collections` | Creates, reads, updates and deletes collections. | Admins only |
| `fields` | Creates, reads, updates and deletes fields on collections. | Admins only |
| `relations` | Creates, reads, updates and deletes relationships between collections. | Admins only |
| `flows` | Creates, reads, updates and deletes automation flows. | Admins only |
| `operations` | Creates, reads, updates and deletes the operations inside flows. | Admins only |

Delete actions fail unless **Allow Deletes** is turned on in Settings, AI. `trigger-flow` can only run flows the token's user can read. Directus versions before 12.8.0 can also list a `system-prompt` tool.

## Example prompts

- "What collections are in this project?"
- "List the five most recent published articles with their authors."
- "Create a draft post called 'Spring launch' in the posts collection."
- "Set the alt text of every image in the Blog folder that doesn't have one."
- "Add a 'priority' field to the tasks collection." (admin token)

## Data and safety

- Your data stays in your own Directus project. The connector forwards each request to the project URL on the connection, and tool results return to the agent.
- Every tool call is checked against the token user's roles, policies and permissions in Directus.
- Tools can create, change and delete data, files and, with an admin token, the data model and flows. Connect with a token whose user has only the access the agent needs, for example a read-only role.

## Known issues and limitations

- Your Directus project must be reachable from the Microsoft cloud over public HTTPS. On-premises data gateways aren't supported.
- One connection serves one project. Create another connection for another project.
- Authentication uses static access tokens. OAuth sign-in through this connector isn't available yet.
- Delete actions fail unless **Allow Deletes** is turned on in the project's AI settings.
- MCP tools are discovered by agents and can't be selected as ordinary actions in the Power Automate flow designer.

## Support

Documentation: https://directus.com/docs/guides/ai/mcp
Support: https://directus.com/support

## Deployment instructions

Turn on MCP in your Directus project, add Directus MCP as a tool to an agent, create a connection with your project URL and access token, and let the agent call the tools.

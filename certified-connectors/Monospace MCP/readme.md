# Monospace MCP

Monospace gives apps and AI agents governed read and write access to your databases and business systems. You control every row and field they touch, without moving the data.

Monospace MCP connects your agents to a Monospace workspace. An agent reads the workspace schema, queries and changes items, and can change the data model. Every call runs with the permissions of the API key you connect with, so the agent can only do what that key's owner can do.

Monospace runs on your own infrastructure. Each connection points at your own Monospace instance and one workspace, so one connector serves every Monospace deployment.

## Publisher: Monospace, Inc.

Monospace is built by Monospace, Inc., the company behind Directus. Website: https://monospace.io/

## Prerequisites

1. A Monospace instance reachable over public HTTPS. Copilot Studio calls it from the Microsoft cloud, so `localhost` and private-network addresses don't work.
2. A workspace on that instance.
3. A Monospace API key whose owner has the `ai:mcp` entitlement and access to the workspace.

## How to get your API key and workspace URL

1. Sign in to Monospace Studio.
2. Select your avatar to open Settings, then go to Account, Access, and create an API key. The key inherits the permissions of its owner, a user or a service account.
3. Make sure a role attached to the key's owner grants the `ai:mcp` entitlement. Without it, no tools appear.
4. Your workspace URL is `https://{your-instance}/api/{workspace}`. It's the MCP URL from the Monospace docs without the trailing `/mcp`.

## Create a connection

1. Add Monospace MCP as a tool to your agent.
2. Create a connection:
   - **Workspace URL**: `https://{your-instance}/api/{workspace}`, for example `https://monospace.example.com/api/my-workspace`.
   - **API key**: paste the key only. The connector sends it as `Authorization: Bearer <key>`.
3. Create one connection per workspace.

## Tools

The agent discovers the tools at run time through `tools/list`. The tools listed depend on your Monospace version, the workspace's configuration and what the API key can access.

Built-in tools in Monospace 1.2.0 and later:

| Tool | What it does |
|---|---|
| `monospace_read_data_sources` | Reads the workspace's data sources and namespaces. |
| `monospace_read_schema` | Reads the workspace schema: collections and, optionally, their fields and relations. |
| `monospace_mutate_schema` | Applies a schema migration, for example creating collections or fields. It can make destructive schema changes when the key allows editing the data model. |
| `monospace_list_items` | Lists items from a collection, with filtering, sorting, pagination and field selection. |
| `monospace_create_items` | Creates one or more items in a collection. |
| `monospace_update_item` | Updates one item in a collection by key. |
| `monospace_delete_item` | Deletes one item from a collection by key. |
| `monospace_list_agent_tools`, `monospace_read_agent_tool` | List and read the workspace's agent tools. |
| `monospace_create_agent_tool`, `monospace_update_agent_tool`, `monospace_delete_agent_tool` | Create, change and delete agent tools. |

Agent tools are tools a workspace defines for its own collections, for example "Find shipped orders". Each runs one action (list, create, update or delete) on one collection, optionally limited by a filter. Enabled agent tools appear in the tool list alongside the built-in tools.

Monospace 1.1.0 and earlier name the seven data and schema tools without the `monospace_` prefix, for example `list_items`, and don't have agent tools.

## Example prompts

- "What collections are in my workspace?"
- "List the ten most recent orders with their customer names."
- "Create a task called 'Review Q1 report' due next Friday."
- "Mark order 1042 as shipped."
- "Add a 'priority' field to the tasks collection."

## Data and safety

- Your data is stored in your own Monospace instance. The connector forwards each request to the workspace URL on the connection, and tool results return to the agent.
- Every tool call is checked against the API key owner's roles and permissions in Monospace.
- Tools can create, change and delete data and schema. Connect with a key whose owner has only the access the agent needs, for example a read-only service account.

## Known issues and limitations

- Your Monospace instance must be reachable from the Microsoft cloud over public HTTPS. On-premises data gateways aren't supported.
- One connection serves one workspace. Create another connection for another workspace.
- Collections from read-only data sources, such as some external connectors, support reading only. Create, update and delete calls on them fail.
- Authentication uses API keys. OAuth sign-in isn't available yet.
- MCP tools are discovered by agents and can't be selected as ordinary actions in the Power Automate flow designer.

## Support

Documentation: https://docs.monospace.io/en/guides/mcp
Email: support@monospace.io

## Deployment instructions

Add Monospace MCP as a tool to an agent, create a connection with your workspace URL and API key, and let the agent call the tools.

# Improvado MCP

[Improvado](https://improvado.io) is a marketing data platform that connects advertising, analytics and other marketing sources in one workspace. The Improvado MCP server lets an agent work in the signed-in user's Improvado workspace: connect marketing data sources, read live data from Google Ads, Google Analytics 4, Google Search Console, Meta Ads, TikTok Ads and Microsoft Advertising, and change the status and budget of Google Ads and Meta campaigns after the user confirms.

## Publisher: Improvado Inc.

## Prerequisites

- An Improvado account. Every call runs as the signed-in user, so the workspaces and data available are the ones this user can access in Improvado.
- Microsoft Copilot Studio with generative orchestration, to use the server as a tool of an agent.
- Campaign management enabled for your Improvado account, only if the agent should change campaigns. Without it, the agent can still read data.

## Supported Operations

### Improvado MCP server

The Streamable HTTP endpoint of the MCP server. The agent discovers the tools at runtime with `tools/list`. The server exposes these tools:

| Area | What the agent can do | Tools |
| --- | --- | --- |
| Workspaces | Show the current workspace, list the workspaces of the agency and switch between them | `getCurrentWorkspaceTool`, `getWorkspacesTool`, `switchWorkspaceTool` |
| Data sources | List the data sources Improvado supports, the sources connected to the workspace with their status, and the accounts available through a connection | `listDatasourcesTool`, `discoveryListConnectorsTool`, `getConnectionsTool`, `discoveryListAccountsTool` |
| Connecting sources | Return a link that opens Improvado in the browser, where the user finishes connecting a data source | `connectDataSourceTool` |
| Google | Run Google Ads Query Language searches, Google Analytics 4 reports and Google Search Console queries | `google_ads_search`, `ga4_run_report`, `search_console_query` |
| Meta | Read Meta Ads insights, campaigns, ad sets and ads, and search the Meta Ad Library | `meta_ads_insights`, `meta_ads_list_campaigns`, `meta_ads_list_ad_sets`, `meta_ads_list_ads`, `meta_ad_library_ads` |
| TikTok and Microsoft | Run TikTok Ads reports and list Microsoft Advertising campaigns | `tiktok_ads_report`, `microsoft_ads_list_campaigns` |
| Campaign changes | Change the status and budget of Google Ads campaigns, and of Meta campaigns, ad sets and ads | `google_ads_set_campaign_status`, `google_ads_update_campaign_budget`, `meta_ads_set_status`, `meta_ads_update_budget` |

Read-only tools are annotated as read-only. Tools that change campaigns are annotated as not read-only, so a host that shows tool annotations can ask the user to confirm before the change.

### Check service health

Returns the status of the Improvado service and the server time. It needs no input.

## Obtaining Credentials

The connector uses OAuth 2.0 with the Improvado account. No API key, client ID or secret has to be entered by hand.

When you create the connection, Improvado opens in the browser. Sign in with your Improvado account and allow access. Improvado issues a token for your user, and the connection refreshes it automatically. You sign in again only if you revoke access or your account is removed.

If you don't have an Improvado account, contact Improvado at [improvado.io](https://improvado.io).

## Getting Started

1. Add Improvado MCP as a tool of your agent and create a connection. Sign in with your Improvado account when prompted.
2. If your workspace has no connected sources yet, ask the agent to connect one, for example "Connect my Google Ads account", and finish the connection in the browser.
3. Ask about your data.

Example prompts:

- "Which data sources are connected in my workspace?"
- "Show Google Ads spend, clicks and conversions by campaign for the last 30 days."
- "Which Meta ad sets had the highest cost per result last week?"
- "Compare organic clicks from Search Console for our top 10 pages this month and last month."
- "Pause the Google Ads campaign Brand - US." The agent asks you to confirm before the change.

## Known Issues and Limitations

- **Tools only.** The server exposes MCP tools. It doesn't publish MCP resources or prompts.
- **Streamable HTTP only.** Requests are JSON-RPC `POST` requests. A `GET` to the MCP endpoint returns `405`.
- **Live data from the source platforms.** Data is read through the user's Improvado connections, so the permissions and API limits of those platforms apply. A source has to be connected in the workspace before the agent can read it.
- **Limited changes.** The agent can change only the status and budget of Google Ads campaigns and of Meta campaigns, ad sets and ads. These tools need campaign management to be enabled for the Improvado account; without it, the change is refused and the agent can still read data.
- **One workspace at a time.** Tools work in the current workspace. Use the workspace tools to switch to another workspace of the same agency.

## Frequently Asked Questions

### Can the agent see data the signed-in user can't?

No. Every call uses the user's own token and is subject to the same access as the Improvado web app.

### Does the agent change campaigns without asking?

The campaign tools are annotated as making changes, and the server instructions tell the agent to get the user's confirmation first. Campaign changes also need campaign management to be enabled for the Improvado account.

## Deployment Instructions

To deploy this connector as a custom connector, use the [Power Platform connectors CLI](https://learn.microsoft.com/connectors/custom-connectors/paconn-cli):

```
paconn create --api-def apiDefinition.swagger.json --api-prop apiProperties.json --icon icon.png
```

The OAuth client of the certified connector is issued by Improvado. To use your own deployment, contact [support@improvado.io](mailto:support@improvado.io) for a client ID and secret.

## Support

- Email: [support@improvado.io](mailto:support@improvado.io)
- Support portal: [Improvado service desk](https://improvado.io/docs-section/service-desk)
- Privacy policy: [improvado.io/company-legal/privacy-policy](https://improvado.io/company-legal/privacy-policy)
- Terms of use: [improvado.io/legal/terms-of-use](https://improvado.io/legal/terms-of-use)

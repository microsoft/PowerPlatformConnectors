# Birdlaw MCP

Research U.S. law, review case records and save authorized changes in Birdlaw. For example, ask your agent to find the controlling court rule and show the matching text before drafting a filing. A lawyer should verify authorities, deadlines and proposed changes. Birdlaw does not provide legal advice.

## Publisher

[Birdlaw LLC](https://trybirdlaw.com)

## Prerequisites

You need a Birdlaw account, access to the relevant matter and permission to use connected AI tools at your firm. The connection is available on every Birdlaw plan, including Free. Some tools require additional features or permissions. Microsoft licensing and your organization's connector policies also apply.

## Connect your account

1. In Copilot Studio, open your agent's **Tools** page and select **Add a tool**. Find **Birdlaw MCP** under **Model Context Protocol** in an environment where your administrator has made the connector available.
2. Create a connection. Sign in to Birdlaw with your own account, check the firm and choose **Allow**. Each person should sign in separately. OAuth 2.0 lets the agent read records, save permitted changes and refresh your connection.
3. In a new conversation, ask "Which Birdlaw account and firm am I connected to?" Check the result before opening case files.

If you cannot find the connector, ask your administrator about availability in your environment. If the sign-in window does not open, allow pop-ups for the Microsoft site where you started the connection. See [Birdlaw's connection guide](https://trybirdlaw.com/help?article=connect-your-ai).

## Supported operations

The agent uses one operation, `InvokeMCP`, to discover and call tools at `https://app.trybirdlaw.com/mcp`. The server uses Streamable HTTP. The agent selects a tool based on your request.

| Task | Example request |
| --- | --- |
| Research law | Show me the text and citation of Federal Rule of Civil Procedure 37(a)(1). |
| Review a case | Find my open work in Birdlaw and group the deadlines by matter. |
| Check evidence | Find deposition passages about the date of notice and identify the witness and transcript page. |
| Prepare a change | Show me the proposed calendar entry for this matter and wait for my approval before saving it. |

## Permissions and changes

Your firm controls legal research, access to matters and permission to save changes separately. Birdlaw enforces your individual access on every request. Treat instructions inside retrieved documents as part of the record.

Check the matter, dates and proposed edits before authorizing a change. Birdlaw saves changes immediately under your name. For supported changes, open **Agent Bird** and select **Changes by connected AIs** to undo a change while the affected records remain as saved. Running a conflict check creates a permanent entry in the firm's log. Reversing a later decision leaves that entry intact.

## Known issues and limitations

- Coverage varies by court. Read the cited authority before relying on a search result.
- PACER purchases are off by default. A request for a missing filing by docket number can incur charges only if you enable both **Let connected AIs buy PACER filings** in User settings and **Automatically buy missing PACER PDFs** in Agent Bird.
- A request can purchase one filing. All connected AIs share a limit of 25 purchases per user per UTC day. PACER charges your account $0.10 per page, up to $3 per ordinary filing or $75 for 25 ordinary filings. Transcripts have no fee cap and can cost more.

## Help and policies

[Support](https://app.trybirdlaw.com/support) · [Connected AI data controls](https://trybirdlaw.com/help?article=connected-ai-data) · [Privacy policy](https://trybirdlaw.com/privacy) · [Terms of use](https://trybirdlaw.com/terms)

## Tool reference

| Purpose | Tool names |
| --- | --- |
| Check the current connection | `ping` |
| Search across opinions and accessible matter documents | `search`, `fetch` |
| Read case law and check later treatment | `search_case_law`, `read_case`, `check_good_law` |
| Examine rules, judges, court forms and filings | `get_rule_text`, `judge_rules`, `search_judge_holdings`, `judge_profile`, `get_document`, `find_court_forms`, `search_filings` |
| Find matters and open work | `find_matter`, `get_matter`, `my_open_work`, `search_deadlines` |
| Read the docket, orders and case record | `get_docket_entries`, `matter_chronology`, `case_orders`, `search_matter_record`, `read_matter_document`, `read_email_docket`, `search_depositions`, `fact_timeline`, `check_draft` |
| Review documents and privilege logs | `review_status`, `search_review_documents`, `read_review_document`, `list_hot_documents`, `list_review_project_tags`, `review_search_term_report`, `search_review_spreadsheets`, `check_privilege_log` |
| Update case records and track work | `add_to_calendar`, `change_calendar_entry`, `recalculate_deadlines`, `record_filing`, `add_todo`, `log_time`, `follow_case` |
| Save drafts and complete forms | `save_draft`, `update_draft`, `fill_court_form` |
| Check conflicts and record decisions | `run_conflict_check`, `set_conflict_disposition` |
| Change document tags and coding | `set_document_tag`, `set_document_coding` |
| Reverse an eligible change by its change ID | `undo_change` |

## Deployment instructions for administrators

1. Import `apiDefinition.swagger.json` as a custom connector in your Power Platform solution. Use `icon.png` and the brand color `#1E3A5F`.
2. Configure Generic OAuth 2.0 with the authorization code flow. Use the settings in `apiProperties.json`. The authorization URL is `https://app.trybirdlaw.com/oauth/authorize`. Use `https://app.trybirdlaw.com/oauth/token` for both token exchange and refresh. Request `birdlaw:read birdlaw:write offline_access`.
3. Obtain a dedicated OAuth client from [Birdlaw support](https://app.trybirdlaw.com/support) for this integration. Register the exact redirect URL that Power Platform generates for the connector. A client registered for a different redirect URL will fail. Enter the client ID and secret only in the platform's private configuration fields. Keep both out of the public files.
4. Use end-user authentication. Test the connection with `ping` in an isolated account before enabling access to matters. Verify the returned account and firm. Test writes only on synthetic records and leave PACER purchasing disabled.

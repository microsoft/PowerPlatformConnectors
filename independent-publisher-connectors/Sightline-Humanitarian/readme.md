# Sightline Humanitarian

Sightline Humanitarian connects Microsoft Copilot Studio and Power Platform agents to 5,100+ indexed humanitarian reports (UNHCR, IOM, OCHA, WFP, WHO, and 310+ publishers), tiered funding and displacement indicators (OCHA FTS, IOM DTM, HDX, UNHCR), country briefs, and structured SITREP evidence bundles. All 20 MCP tools are strictly read-only and enforce verifiable source citations on every figure.

## Publisher: Serkan Kizilirmak

## Prerequisites

You need a free Sightline Humanitarian account at [sightlinehumanitarian.com/app](https://sightlinehumanitarian.com/app) to generate a read-only API key (`sk_sl_...`). Verified UN, NGO, and academic teams can request free `verified_org` quota upgrades (2,000 indexed queries/day) via `support@sightlinehumanitarian.com`.

## Supported Operations

### Sightline Humanitarian MCP (`InvokeSightlineMCP`)
Connects to Sightline's Streamable HTTP MCP endpoint (`https://sightlinehumanitarian.com/mcp`) using `x-ms-agentic-protocol: mcp-streamable-1.0`, exposing 20 read-only humanitarian evidence tools dynamically to Copilot Studio agents:
- **Evidence & Reports:** `search_evidence`, `browse_corpus`, `list_reports`, `get_report`, `get_index_status`
- **Indicators & Country Briefs:** `get_country_brief`, `list_indicators`, `get_funding_and_displacement`
- **SITREP & Quality Verification:** `list_sitreps`, `get_sitrep`, `build_sitrep_bundle`, `check_sitrep_citations`, `score_sitrep_draft`, `check_smart_indicators`, `check_section_consistency`, `check_ethics_guardrail`, `get_proposal_template`
- **Skills & Quota:** `list_skills`, `get_skill`, `get_quota_status`

## Obtaining Credentials

1. Sign in at [https://sightlinehumanitarian.com/app](https://sightlinehumanitarian.com/app).
2. Open your profile and click **Create API key** (keys are strictly read-only, scoped to `sightline:read`, and revocable at any time).
3. When creating the connection in Microsoft Copilot Studio or Power Platform, enter `Bearer <your_api_key>` (for example, `Bearer sk_sl_...`) in the **API Key (Bearer)** field.

## Getting Started

1. Add the **Sightline Humanitarian** connector as a tool in your Microsoft Copilot Studio agent.
2. Authenticate using your Sightline API key (`Bearer sk_sl_...`).
3. Ask your agent: *"Using Sightline, give me a humanitarian country brief for Sudan (SDN) with source citations."*

## Known Issues and Limitations

- Free accounts include 500 indexed evidence calls/day, 30 live lookups/day, and 1 SITREP bundle/day (burst limit: 30 requests/minute). Quotas reset daily at 00:00 UTC.
- All tools are strictly read-only; no write or delete operations are supported.
- This connector uses Streamable HTTP MCP (`x-ms-agentic-protocol: mcp-streamable-1.0`), intended for Microsoft Copilot Studio agents.

## Frequently Asked Questions

### Is Sightline Humanitarian free for NGOs and UN agencies?
Yes. Every account starts with 500 free indexed evidence queries per day, and verified humanitarian organizations can request a free `verified_org` tier (2,000 queries/day and 5 SITREP bundles/day) at `support@sightlinehumanitarian.com`.

### Does Sightline store user conversations?
No. Sightline only processes the structured tool arguments sent in each MCP tool call and never receives or stores conversation history. See our [Privacy Policy](https://sightlinehumanitarian.com/privacy).

## Deployment Instructions

Upload `apiDefinition.swagger.json` and `apiProperties.json` via the Power Platform CLI (`paconn create --api-def apiDefinition.swagger.json --api-prop apiProperties.json`) or import `apiDefinition.swagger.json` in Power Platform under **Custom Connectors → Import an OpenAPI file**.

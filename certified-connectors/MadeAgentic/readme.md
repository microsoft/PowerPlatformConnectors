# MadeAgentic AI Receptionist

Connect the MadeAgentic AI receptionist and website chatbot directly to Microsoft Power Automate, Dynamics 365, SharePoint Lists, Excel Online, Microsoft Planner, Outlook, and Microsoft Teams without writing custom webhooks.

MadeAgentic answers website visitors by chat or voice and answers inbound phone calls 24/7, qualifies leads, books appointments into Outlook Calendar, Microsoft Bookings, Cal.com, or Calendly, captures callback requests, and sends structured lead and conversation data straight into your Microsoft 365 workflows.

## Publisher: Initphase Pte. Ltd.

## Prerequisites

To use this connector, you need:

- A Microsoft Power Automate, Power Apps, Azure Logic Apps, or Copilot Studio account.
- A MadeAgentic account on the **Plus plan ($249/mo per agent)** with at least one agent created. New agents include a 30-day Core website trial before choosing Free ($0/mo, up to 10 website conversations/month, MadeAgentic link under the widget, no phone), Core ($99/mo, 100 website conversations and 200 phone minutes/month), or Plus ($249/mo, 250 website conversations, 500 phone minutes, warm transfer, webhooks, Power Automate, Zapier, Make, and REST API/MCP access).
- A MadeAgentic Tenant API key (`tak_...`) scoped to the agents you want Power Automate to access.

## Supported Operations

### Triggers

All triggers use real-time webhook subscriptions that register automatically when a flow is turned on and unsubscribe automatically when the flow is turned off or deleted.

- **When a qualified lead is captured**: Fires when a website visitor or phone caller shares an email address or phone number with your receptionist.
- **When an appointment is booked**: Fires when a visitor or caller books a meeting during a website chat or phone call.
- **When a callback is requested**: Fires when a website visitor or phone caller asks your team to call them back, including the callback reason and preferred callback time.
- **When a conversation is completed**: Fires after any website chat, voice, or phone conversation ends and MadeAgentic completes the session summary.

Each trigger supports an optional **Agent** dropdown so you can watch a single receptionist or every agent scoped to your API key.

### Actions

- **Get workspace info**: Verifies your API key connection and returns workspace details, effective plan, and scoped agents.
- **List agents**: Lists all MadeAgentic receptionists accessible to your API key.
- **Look up conversations and leads**: Searches recent conversations by agent, event type, lead email, lead phone number, or start timestamp.
- **Get conversation details**: Retrieves a single conversation by Session ID, including contact details, booking or callback status, summaries, sanitized `messages`, and a ready-to-paste plain-text `transcript_text`.
- **Create a website agent**: Provisions a new MadeAgentic website receptionist from a public website URL and returns its preview URL, dashboard URL, and embed script.
- **Create or update agent knowledge**: Upserts a plain-text knowledge note by title or adds and refreshes a public webpage URL in an agent's knowledge base.

## Obtaining Credentials

1. Sign in to [MadeAgentic](https://madeagentic.com/dashboard) as a workspace Owner or Admin.
2. Open **Organization** and select **API keys**.
3. Enter a key name such as `Microsoft Power Automate`, choose the Plus agents this key should access, and select **Create key**.
4. Copy the generated key (`tak_...`) immediately. It is displayed only once.
5. In Power Automate, create a new **MadeAgentic** connection and paste the `tak_...` key into the **API Key** field.

MadeAgentic sends the key in the `X-Api-Key` HTTP header over HTTPS.

## Getting Started

### Example 1: Create a Dynamics 365 Lead from every qualified conversation

1. Create an automated cloud flow with the **MadeAgentic - When a qualified lead is captured** trigger.
2. Optionally pick a specific receptionist (for example, `Northstar Advisory Receptionist`) in the **Agent** field.
3. Add **Microsoft Dataverse - Add a new row** and select the **Leads** table.
4. Map `Lead First Name`, `Lead Last Name`, `Lead Email`, `Lead Phone`, `Conversation Summary`, and `Dashboard Conversation URL` from Dynamic Content.

### Example 2: Log booked appointments into SharePoint Lists or Excel Online

1. Create an automated cloud flow with **MadeAgentic - When an appointment is booked**.
2. Add **SharePoint - Create item** (or **Excel Online (Business) - Add a row into a table**).
3. Map `Lead Name`, `Lead Email`, `Lead Phone`, `Booking Provider`, `Booking Start Time`, `Channel`, and `Conversation Summary`.

### Example 3: Create a Microsoft Planner follow-up task on callback requests

1. Create an automated cloud flow with **MadeAgentic - When a callback is requested**.
2. Add **MadeAgentic - Get conversation details** using `Session ID` from the trigger to load `Transcript Text`.
3. Add **Planner - Create a task** with title `Callback: @{triggerOutputs()?['body/lead_name']} (@{triggerOutputs()?['body/lead_phone']})`.
4. Add **Planner - Update task details** and map `Callback Reason`, `Callback Preferred Time`, `Dashboard Conversation URL`, and `Transcript Text` into the task description.

### Example 4: Keep receptionist knowledge synced from SharePoint

1. Start a flow with **SharePoint - When a file is created or modified (properties only)** or **When an item is created or modified**.
2. Add **MadeAgentic - Create or update agent knowledge**, choose your receptionist in **Agent**, map the item title to **Title**, and map the page body or public URL to **Content** or **Source URL**.

## Known Issues and Limitations

- **Plus plan required**: Power Automate triggers and actions require an active Plus plan ($249/mo per agent). Free and Core agents return HTTP `403` (`PLAN_UPGRADE_REQUIRED`).
- **Active webhook cap**: Workspaces support up to 20 active automation webhook subscriptions across Power Automate, Zapier, and Make.com. Turning a flow off automatically unsubscribes its hook.
- **API key agent scoping**: Agents created after an API key is generated are not automatically added to existing keys (except agents created by that key via **Create a website agent**). Update key agent access under **Organization > API keys** when adding new agents.
- **Rate limits**: Webhook subscriptions are limited to 30 requests/minute per workspace, knowledge upserts to 30 requests/minute, conversation lookups and agent listing to 60 requests/minute, and website agent creation to 5 agents/hour.
- **Automatic cleanup**: If Power Automate returns HTTP `410 Gone` for a deleted flow callback URL, MadeAgentic automatically disables the stale webhook subscription.

## Deployment Instructions

To test this connector in your own Power Platform environment before Microsoft certification completes, install the Microsoft Power Platform Connectors CLI (`paconn`) and run:

```bash
paconn login
paconn create --api-def apiDefinition.swagger.json --api-prop apiProperties.json --icon icon.png
```

For full API documentation and schemas, visit [https://madeagentic.com/docs/api](https://madeagentic.com/docs/api).

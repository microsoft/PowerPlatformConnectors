# NatureLM-Idun-5-MoE

NatureLM-Idun-5-MoE invokes a Microsoft Foundry research agent through the Agent Service OpenAI Responses protocol. The connector is tenant-agnostic: each connection supplies its own Foundry resource, project, and agent names. Authentication uses Microsoft Entra ID OAuth 2.0 with the scope `https://ai.azure.com/.default`.

## Publisher: Alexander Kleine

## Prerequisites

- An Azure subscription with access to a Microsoft Foundry resource.
- A Foundry project that hosts the target agent.
- Permission to call the agent, such as the Azure AI User role on the Foundry resource.
- A Microsoft Entra ID tenant that can register an application for OAuth.

## Creating the OAuth app (for reviewers and the certification team)

Authentication uses Microsoft Entra ID OAuth 2.0 (delegated). Register the application that this connector uses as follows:

1. In the Microsoft Entra admin center, go to **App registrations** and select **New registration**.
2. Enter a name for the application.
3. Set **Supported account types** to **Accounts in any organizational directory (Any Microsoft Entra ID tenant - Multitenant)**.
4. Under **Redirect URI**, select **Web** and enter `https://global.consent.azure-apim.net/redirect`.
5. Select **Register**, then copy the **Application (client) ID**.
6. Open **Certificates & secrets**, create a client secret, and copy the secret value. The value is shown only once.
7. Open **API permissions**, select **Add a permission**, choose **APIs my organization uses**, search for **Azure Machine Learning Services**, and add the delegated permission **user_impersonation**. This permission issues tokens for `https://ai.azure.com/.default`.
8. Select **Grant admin consent** for the tenant.
9. Place the Application (client) ID in `apiProperties.json` under `oAuthSettings.clientId`, and supply the client secret when the connector is created. OAuth is configured solely in `apiProperties.json` `oAuthSettings`. The authorization URL is `https://login.microsoftonline.com/common/oauth2/v2.0/authorize` and the token URL is `https://login.microsoftonline.com/common/oauth2/v2.0/token`.

## Connection parameters

When a user creates a connection, the following values are required:

- `foundryResource`: the Foundry resource host name, without `.services.ai.azure.com` (for example, `contoso-resource`).
- `projectName`: the Foundry project that hosts the agent.
- `agentName`: the Foundry agent to invoke.

After those values are entered, the user signs in with Microsoft Entra ID. The connector requests a bearer token for `https://ai.azure.com/.default`.

## Supported Operations

### CreateResponse

Invoke the agent with a prompt through the OpenAI Responses protocol. Set `api-version` to `2025-11-15-preview`, set `model` to `model-router` (not the agent name), and place the prompt in `input`. The host, project, and agent are taken from the connection parameters `foundryResource`, `projectName`, and `agentName`.

## Obtaining Credentials

Register the Microsoft Entra application as described above, then create a connection with `foundryResource`, `projectName`, and `agentName`. Sign in with an account that has access to the Foundry resource. The connector obtains a bearer token at sign-in time with the scope `https://ai.azure.com/.default`.

## Getting Started

1. Create a connection and enter `foundryResource`, `projectName`, and `agentName`.
2. Sign in with Microsoft Entra ID when prompted.
3. Call **CreateResponse** with `model` set to `model-router` and your prompt in `input`.
4. Read the assistant text from `output[].content[].text`. The response also includes `id`, `status`, `model`, and `usage`.

## Known Issues and Limitations

- The request body `model` field must be `model-router` when the agent is specified in the URL path.
- Each connection targets one Foundry project and one agent.
- Published agent endpoints currently support stateless Responses API calls.

## Frequently Asked Questions

### Why do I get HTTP 400 invalid_payload?

The `model` field was set to the agent name. It must be `model-router` when the agent is specified in the URL path.

### Which OAuth scope does the connector request?

The connector requests `https://ai.azure.com/.default`.

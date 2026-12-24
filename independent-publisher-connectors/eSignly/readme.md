# eSignly

eSignly provides legally binding electronic signatures (ESIGN, UETA, eIDAS, GDPR), reusable templates, multi-party signing workflows, and AI Contract Intelligence across 11 languages including Arabic and Hebrew RTL.

## Publisher: Cyber Infrastructure LLC (eSignly)

## Prerequisites
An active eSignly account with an API key. Create a free account or generate an API key at [acc.esignly.com](https://acc.esignly.com/?pane=api-settings&ref=power_automate).

## Supported Operations

### Preflight API Key
Validate your eSignly API key, workspace mode, and active plan entitlements.

### List Templates
Retrieve all reusable eSignly templates available in your workspace.

### Send Agreement From Template
Create and send an electronic signature request to one or more recipients from a reusable eSignly template.

### List Signing Requests
List recent eSignly signing requests and their live statuses.

## Obtaining Credentials
1. Sign in to [acc.esignly.com](https://acc.esignly.com/?pane=api-settings&ref=power_automate).
2. Generate a Test or Live API key.
3. Paste the API key when creating your Power Automate connection.

## Known Issues and Limitations
None. For higher monthly signing volume, team seats, or AI Contract Intelligence, manage your plan at [acc.esignly.com/?pane=pricing](https://acc.esignly.com/?pane=pricing&ref=power_automate).

## Deployment Instructions
Use the Power Platform Connectors CLI (`paconn`) or import `apiDefinition.swagger.json` and `apiProperties.json` directly in Power Automate → Custom connectors.

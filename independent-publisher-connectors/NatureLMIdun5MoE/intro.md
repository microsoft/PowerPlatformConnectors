# NatureLM-Idun-5-MoE

NatureLM-Idun-5-MoE invokes a Microsoft Foundry research agent through the Agent Service OpenAI Responses protocol. Callers send a prompt and receive a structured agent response that can be used for literature synthesis, document analysis, and grounded question answering.

## Publisher: Alexander Kleine

## Prerequisites

- An Azure subscription with access to a Microsoft Foundry resource.
- A Foundry project that hosts the target agent.
- Permission to call the agent, such as the Azure AI User role on the Foundry resource.
- A Microsoft Entra ID work or school account that can sign in to the Foundry resource.

## Supported Operations

### CreateResponse

Invoke the agent with a prompt through the OpenAI Responses protocol. Set `api-version` to `2025-11-15-preview`, set `model` to `model-router`, and place the prompt in `input`. The Foundry resource, project, and agent names come from the connection parameters `foundryResource`, `projectName`, and `agentName`.

## Obtaining Credentials

This connector uses Microsoft Entra ID OAuth 2.0 with the delegated scope `https://ai.azure.com/.default`. Register a multitenant application, add the redirect URI `https://global.consent.azure-apim.net/redirect`, create a client secret, and grant the Azure Machine Learning Services delegated permission `user_impersonation`. After the connection is created, sign in with an account that can access the Foundry resource, project, and agent.

## Getting Started

Create a connection and enter the Foundry resource name, project name, and agent name. Then call CreateResponse with `model` set to `model-router` and your prompt in `input`. Read the assistant text from `output[].content[].text`.

## Known Issues and Limitations

- The request body `model` field must be `model-router` when the agent is specified in the URL path.
- Each connection targets one Foundry project and one agent.
- Published agent endpoints currently support stateless Responses API calls.

## Frequently Asked Questions

### Why do I get HTTP 400 invalid_payload?

The `model` field was set to the agent name. It must be `model-router` when the agent is specified in the URL path.

### Which connection parameters are required?

Enter `foundryResource`, `projectName`, and `agentName`. Authentication uses Microsoft Entra ID OAuth 2.0 with the scope `https://ai.azure.com/.default`.

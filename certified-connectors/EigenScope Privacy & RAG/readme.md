# EigenScope OrthoCore Verified Publisher Connector

Two-Axis RAG Defense (`/v1/rag/ingest`, `/v1/rag/retrieve`) and 4-Channel Prompt Separation (`/v1/decompose`, `/v1/rehydrate`, `/v1/vault/scrub`) for Microsoft Copilot Studio, Power Automate, Power Apps, and Azure Logic Apps.

## Strict Customer LLM Boundary
EigenScope never wraps, calls, or proxies external LLM providers. Use this connector inside Power Automate / Copilot Studio flows immediately around your own Azure OpenAI / Copilot Studio generative answers node:
`ragIngest` -> `ragRetrieve` (filters out indirect prompt injection chunks) or `decompose` -> customer model action -> `rehydrate` -> `vaultScrub`.

## Connector Files
- `apiDefinition.swagger.json`: OpenAPI 2.0 schema matching Power Platform / Copilot Studio certification validators.
- `apiProperties.json`: Header API Key (`Authorization: Bearer <ORTHOCORE_API_KEY>`) and publisher branding (`#0B1220`).
- `icon.png`: `230x230` square PNG on solid `#0B1220` background (no rounded corners, no transparency).

# DigiSign - List

Provides actions for envelope and document retrieval. Supports exchanging credentials for a token, listing envelopes, retrieving envelope, document, recipient, and signature tag details, downloading signed envelopes or documents, listing users, viewing account details, and making universal calls.

DigiSign is a Czech qualified trust service provider for electronic signatures and
electronic seals (eIDAS). This connector exposes the DigiSign REST API
(`https://api.digisign.org`) so that envelopes, documents, recipients and signature
tags can be managed from cloud flows, apps and agents.

## Publisher: Lukas Toman

This connector is published as an independent publisher connector. The service
behind it, DigiSign, is operated by DigiSign s.r.o. (https://www.digisign.cz/),
which is not the publisher of this connector.

## Prerequisites

You need the following to proceed:

* An active DigiSign account on the production platform (https://www.digisign.cz/).
* An API key pair issued in the DigiSign web application under **Settings > API access**:
  * **Access Key** (`accessKey`)
  * **Secret Key** (`secretKey`)

The connector uses Basic authentication: the **Access Key** is sent as the user name
and the **Secret Key** as the password. Custom code in the connector exchanges that
key pair for a short-lived Bearer token on every call and caches the token until it
expires, so no manual token handling is required.

## How to get credentials

1. Sign in to https://www.digisign.cz/ with an account that has administrator rights.
2. Open **Settings > API access**.
3. Select **Create new API key**.
4. Copy the generated **Access Key** and **Secret Key**. The secret key is shown only once.
5. When you create a connection in Microsoft Power Platform, paste the Access Key into
   **Access Key (accessKey)** and the Secret Key into **Secret Key (secretKey)**.

## Get started with your connector

A typical end-to-end signing scenario uses all four DigiSign connectors:

1. **DigiSign - Create** — create an envelope draft, upload documents, add recipients,
   place signature tags and send the envelope.
2. **DigiSign - List** — poll the envelope status and download the signed documents.
3. **DigiSign - Update** — correct a draft before it is sent (recipient e-mail,
   document name, signature tag position, reminder settings).
4. **DigiSign - Delete** — discard a draft or remove a document, recipient or tag from it.

## Available actions

| Action | Operation ID | Description |
| --- | --- | --- |
| **Exchange Keys for Bearer Token** | `authToken` | Exchanges your API accessKey and secretKey for a short-lived Bearer token to authorize subsequent requests. |
| **List Envelopes** | `getEnvelopes` | Retrieves a list of envelopes with support for paging and filtering by status, name, or metadata. |
| **Get Envelope** | `getEnvelope` | Retrieves the details and current status of a specific envelope by its ID. |
| **Get Document** | `getDocument` | Retrieves details and metadata of a specific document linked within an envelope. |
| **Get Recipient** | `getRecipient` | Retrieves details of a specific recipient in an envelope. |
| **Get Signature Tag** | `getTag` | Retrieves coordinates and details of a specific signature tag. |
| **Download Signed Envelope** | `downloadEnvelope` | Downloads the completed signed documents from the envelope as a PDF or ZIP file. |
| **Download Document** | `downloadDocument` | Downloads a specific document from the envelope in PDF format. |
| **Get Account Details** | `getAccount` | Retrieves authenticated account details to verify connector health. |
| **List Users** | `getUsers` | Retrieves a list of users associated with the authenticated account. |
| **Universal API Call** | `callApi` | Performs an authenticated HTTP request to any Digisign API endpoint. |

## Known issues and limitations

* Only the production host `https://api.digisign.org` is supported. Staging hosts are
  not part of the certified connector.
* The connector has no triggers. Envelope status changes are detected by polling
  **Get Envelope** in **DigiSign - List**.
* Operations that change an envelope only work while the envelope is in the `draft`
  state. Once an envelope is sent, update and delete operations return HTTP 400.
* `Universal API Call` is an escape hatch for endpoints that have no dedicated action.
  Its response schema is dynamic, so the output has to be parsed with
  **Parse JSON** or `json()`.
* File uploads are limited by the request size limits of the hosting product
  (approximately 100 MB per document on the DigiSign side).
* Czech company registration numbers (`identificationNumber`) are normalised to
  8 digits by the connector's custom code.

## Frequently asked questions

**Which host does the connector call?**
`https://api.digisign.org` only.

**Does the key pair have to be re-entered when the Bearer token expires?**
No. The token is requested and refreshed by the connector.

**Can one connection be shared by all four connectors?**
No. Each connector is a separate connector in the platform, so each needs its own
connection, but the same Access Key / Secret Key pair can be used for all of them.

## Support

| | |
| --- | --- |
| Publisher contact | toman_lukas@icloud.com |
| Service support | podpora@digisign.cz |
| Website | https://www.digisign.cz/ |
| Privacy policy | https://www.digisign.cz/gdpr.pdf |
| Categories | Content and Files; Productivity |

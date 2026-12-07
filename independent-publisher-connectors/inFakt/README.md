# inFakt

The inFakt connector provides access to the account, reference, client, product, and

Release definition: 45 operations from the checked-in production template.
sales-document operations using inFakt REST API. This release exposes mostly read-only operations; additional operations will be added in later releases.

## Publisher: Konrad Kolodziejak

## Prerequisites

- An active inFakt account.
- An inFakt API key with the scopes required by the operations you want to use.

## Supported Operations

### Account and reference data

Get account details, manage bank accounts, and look up countries, VAT, flat-rates, GTUs,
VAT exemptions, transactions, income-document-markings, and OSS VAT-rate operations.

### Clients and products

List the tested clients and products, plus the tested client and product lifecycle operations.

### Sales documents

List the tested invoice, advance invoice, corrective invoice, daily revenue, final invoice, fiscal
report, internal evidence, internal invoice, and margin invoice resources.

### VAT declarations

List unified VAT declarations.

## Obtaining Credentials

Create or retrieve an API key in your inFakt account settings. Enter the key when creating the
connector connection. The connector sends it in the `X-inFakt-ApiKey` header; OAuth is not used.
The key is secret. Do not include it in flow inputs, documentation, or support requests.

## Getting Started

1. Create a connection for **inFakt** and provide your API key.
2. Add the required inFakt actions to your flow. Start with read-only operations when validating
   the connection; use disposable data when testing create, update, and delete operations.

See the [inFakt API documentation](https://docs.infakt.pl/api/) for API details and account scopes.

## Support

Contact [Konrad Kolodziejak](mailto:konrad.kolodziejak@outlook.com). Include the operation name,
HTTP status, and a sanitized description of the issue. Do not send API keys or personal data.


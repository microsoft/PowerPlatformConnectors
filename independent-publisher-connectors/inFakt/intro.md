# inFakt Connector - Independent Publisher Proposal

## Overview

inFakt is a Polish online invoicing and accounting platform that enables businesses to issue sales documents, manage clients and products, and access accounting reference data.

This proposed connector integrates inFakt with Microsoft Power Automate, Power Apps, and supported Power Platform services, enabling users to automate accounting and invoicing workflows.

## Proposed Publisher

- **Publisher:** Konrad Kolodziejak (Independent Publisher)
- **Contact Email:** konrad.kolodziejak@outlook.com
- **Connector Name:** inFakt (Independent Publisher)
- **API Provider:** inFakt (infakt.pl)

## Connector Capabilities

The initial connector release provides 45 operations:

1. **Account details:** Retrieve company and account details for the connected inFakt account.
2. **Bank accounts:** List, create, retrieve, update, and delete bank accounts.
3. **Clients:** List, create, retrieve, update, and delete clients.
4. **Products:** List, create, retrieve, update, and delete products.
5. **Reference data:** Look up countries, VAT rates, OSS VAT rates, flat-rate tax options, GTU codes, VAT exemption reasons, income document markings, and transaction kinds/categories.
6. **Sales document lists:** List invoices, advance invoices, corrective invoices, final invoices, daily revenues, fiscal reports, internal evidences, internal invoices, and margin invoice variants.
7. **VAT declarations:** List unified VAT declarations.

## Authentication

The connector uses inFakt API-key authentication. Users must supply their own valid inFakt API key when creating a connection. The connector sends the key in the `X-inFakt-ApiKey` header.

## Use Cases

- Retrieve account, client, product, and reference data from inFakt in automated workflows.
- Synchronize inFakt clients and products with other business systems.
- List sales documents and VAT declarations for reporting and monitoring processes.
- Use inFakt data in Power Apps and Power Automate flows.

## Development Status

The initial set of 45 operations has been implemented based on the inFakt REST API and validated with sandbox smoke and CRUD tests in the project test flows.

Additional operations, validation, and certification testing can be completed before final submission.

## References

- inFakt: https://www.infakt.pl/
- inFakt API Documentation: https://docs.infakt.pl/api/
- inFakt Security and Privacy Information: https://www.infakt.pl/bezpieczenstwo

This is an independent community-developed integration proposal. Konrad Kolodziejak does not own the inFakt API.
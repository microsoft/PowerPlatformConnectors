# Federal Register (Independent Publisher)
The Federal Register is the daily journal of the United States government, published by the Office of the Federal Register (National Archives and Records Administration) and the U.S. Government Publishing Office. This connector lets you search rules, proposed rules, notices and presidential documents, see documents on public inspection before they are published, and look up the agencies that issue them. Compliance, legal and policy teams can use it to track new regulations and comment deadlines in Power Automate, Power Apps and Copilot Studio.

## Publisher: Sam Timothy

## Prerequisites
There are no prerequisites. The Federal Register API is free and public and does not need an account or API key.

## Supported Operations

### Search documents
Search Federal Register documents published since 1994 by keyword, agency, document type (rule, proposed rule, notice or presidential document), publication date, effective date, docket ID or Regulation Identifier Number (RIN). Results can be sorted by relevance, newest, oldest or executive order number.

### Get document
Get the full details of one document by its document number, including the action, effective date, comment closing date, comment link, dockets, RINs, CFR references and links to the full text.

### Search public inspection documents
Search documents on public inspection by date, keyword, agency, type or docket ID. Documents on public inspection can be viewed before they are officially published.

### Get current public inspection documents
Get all documents currently on public inspection, usually scheduled for publication on the next business day.

### List agencies
List all agencies that publish in the Federal Register, with the slug used to filter searches. The Agency field in other operations uses this list as a dropdown.

### Get agency
Get details for one agency, including its short name, description and parent and child agencies.

## Obtaining Credentials
No credentials are needed. The Federal Register API does not require authentication.

## Getting Started
1. Add the **Search documents** action to a flow.
2. Pick an **Agency** from the dropdown, for example Federal Deposit Insurance Corporation, and choose a **Document Type**, for example Proposed Rule.
3. Optionally enter a **Search Term** such as `artificial intelligence` and set **Order** to `newest`.
4. Use **Get document** with a **Document Number** from the results to get the effective date and comment closing date.

Example uses:
- Post a Teams message each morning listing new rules from your regulators.
- Add proposed rules to a SharePoint list with their comment deadline and assign a reviewer.
- Check the current public inspection list for documents from selected agencies before they are published.

## Known Issues and Limitations
- **Search documents** returns a shorter set of fields for each result. Use **Get document** to get the effective date, comment closing date, dockets and CFR references.
- Each search accepts one agency and one document type. To search several agencies, run the action once for each agency.
- The total count returned by a search is capped at 10,000. Use filters or date ranges to narrow large searches.
- Results are limited to 1,000 per page. Use the **Page** field to get more results.
- Documents are published on federal business days, usually available from 8:45 AM Eastern Time. Public inspection documents are usually available the day before publication.
- Information from the Federal Register API is provided for reference. The official legal edition is the PDF published by the Government Publishing Office.

## Frequently Asked Questions

### What is the difference between published documents and public inspection documents?
Published documents appear in the daily Federal Register. Public inspection documents are filed with the Office of the Federal Register and can be viewed before publication, usually one business day earlier.

### How do I find an agency slug?
Use the **List agencies** operation, or pick the agency from the Agency dropdown. For example, the slug for the Federal Deposit Insurance Corporation is `federal-deposit-insurance-corporation`.

### Is there a rate limit?
The Federal Register does not publish a fixed rate limit. Use reasonable request volumes.

## Deployment Instructions
Please use [these instructions](https://learn.microsoft.com/en-us/connectors/custom-connectors/paconn-cli) to deploy this connector as a custom connector in Microsoft Power Automate and Power Apps.

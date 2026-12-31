# ScreDF
ScreDF creates PDF files and screenshots from HTML, a public web address, or a built-in UK template. Use it in a flow to produce invoices, receipts, quotes and page captures, then save the file or attach it to an email.

## Publisher: Octasoft Ltd

## Prerequisites
- A Power Automate, Power Apps, Logic Apps or Copilot Studio plan that includes premium connectors.
- A ScreDF account. The Free plan includes 50 documents a month and needs no card. Sign up at <https://www.scredf.com>.
- A ScreDF API key, created in the dashboard.

## Supported Operations
Each PDF or screenshot counts as one document. **List templates** and **Get usage** do not count.

### Create a PDF from HTML
Turns HTML you supply into a PDF file.

### Create a PDF from a URL
Opens a public web page and saves it as a PDF file.

### Create a PDF from a template
Fills a UK invoice, receipt or quote with your data and returns a PDF file.

### Take a screenshot from a URL
Captures a public web page as a PNG, JPEG or WebP image.

### Take a screenshot from HTML
Captures HTML you supply as a PNG, JPEG or WebP image.

### List templates
Lists the built-in templates. It also fills the **Template** list in **Create a PDF from a template**.

### Get usage
Shows the documents used and left this month.

## Obtaining Credentials
The connector uses an API key.

1. Sign in at <https://www.scredf.com/login>. ScreDF emails you a sign-in link, so there is no password.
2. In the dashboard, create an API key and copy it. The full key is shown once.
3. When you create the connection, paste the key on its own. Do not add `Bearer`, because the connector adds it for you.

## Getting Started
1. Create an instant cloud flow with the **Manually trigger a flow** trigger.
2. Add **Create a PDF from a template** and choose **UK receipt**.
3. Paste this into **Template Data**:

   ```json
   {
     "receiptNumber": "R-1001",
     "date": "30 December 2026",
     "merchant": { "name": "Example Workshops Ltd", "address": "1 Example Street, London" },
     "customer": { "name": "Alex Taylor" },
     "items": [{ "description": "Workshop ticket", "quantity": 1, "amount": 48 }],
     "total": 48,
     "vatIncluded": true,
     "vatAmount": 8,
     "paymentMethod": "card"
   }
   ```

4. Add **Create file** from OneDrive or SharePoint. End the file name with `.pdf`, and use the ScreDF output as the file content.
5. Save and test the flow.

## Known Issues and Limitations
- The file from a PDF or screenshot action appears as **Body** in the dynamic content list.
- On the custom connector **Test** page, file actions succeed with status 200 but show a schema warning, `Expected: "string binary", Actual: "string undefined"`. The page reads the returned file as plain text. Flows receive the file correctly.
- The **Template** list shows the built-in UK templates. Templates saved in your ScreDF account are not listed yet.
- Web pages must be public. ScreDF cannot open pages that need a sign-in or addresses on a private network.
- HTML can be up to 1.5 MB, template data up to 200 KB, and a PDF up to 50 pages.
- A page has up to 25 seconds to load and 45 seconds to render.
- Each API key can make up to 30 PDFs or screenshots a minute.
- When the monthly allowance is used up, PDF and screenshot actions return error 429 until the next month or until you change plan.

## Deployment Instructions
Use the [Microsoft Power Platform Connectors CLI](https://learn.microsoft.com/en-us/connectors/custom-connectors/paconn-cli) to deploy this connector as a custom connector:

```
paconn login
paconn create --api-def apiDefinition.swagger.json --api-prop apiProperties.json
```

If you import `apiDefinition.swagger.json` in the custom connector wizard instead, add the four policies from `apiProperties.json` by hand on the **Definition** page, because the wizard does not import that file.

Documentation: <https://www.scredf.com/docs>. Support: <hello@scredf.com>.

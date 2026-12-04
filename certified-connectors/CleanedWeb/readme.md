# CleanedWeb

CleanedWeb turns websites into maintained data sources. Its catalog lists ready sources for public sites, such as job boards, stores, marketplaces and listings. Run one with the inputs you need and get structured records back, ready for Excel, SharePoint, Teams, Dataverse or any other step in your flow.

## Publisher: CleanedWeb

## Prerequisites

- A CleanedWeb account. New accounts include 5,000 free records with no card; after that you pay per record delivered.
- A CleanedWeb API key with the **Read metadata**, **Run APIs** and **Read results** permissions.

## Supported Operations

### When a run finishes

Triggers when a run in your workspace finishes, scheduled runs included. Pick a catalog API to hear about only its runs, or leave it empty for every run.

### Run a catalog API

Runs a catalog API with the inputs you set. When the run ends within about 25 seconds, the action returns its records. A longer run keeps going and the action returns its run ID; read the records later with **Get run records**, or start the flow from **When a run finishes**.

### Get run records

Gets the records of a run by its ID, one page at a time. Reading records costs nothing.

### Get a run

Gets the status, record count and charge of a run by its ID.

### Find catalog APIs

Finds catalog APIs by words such as a site, topic or kind of record. Nothing runs and nothing is charged.

## Obtaining Credentials

1. Sign in or sign up at [app.cleanedweb.com](https://app.cleanedweb.com/).
2. Open **API keys** and create a key with the **Read metadata**, **Run APIs** and **Read results** permissions.
3. Paste the key into the **API Key** field when you create the connection.

## Getting Started

1. Browse the [catalog](https://cleanedweb.com/catalog/) or use **Find catalog APIs** to pick a source.
2. Add **Run a catalog API**, choose the catalog API and its endpoint, and fill in the inputs it shows. Keep **Max Records** small for a first test.
3. Use the **Records** output in the next step, for example **Apply to each** with Excel's **Add a row into a table**.
4. For sources you want on a schedule, schedule the catalog API in the CleanedWeb console and start a flow from **When a run finishes**, then **Get run records**.

Full documentation: [Run a catalog API](https://cleanedweb.com/docs/run-catalog-api/).

## Known Issues and Limitations

- **Run a catalog API** waits up to 25 seconds. Runs that take longer return `Finished` = false and a run ID; read them with **Get run records** once **When a run finishes** fires.
- The **Catalog API** dropdown lists the first 100 catalog APIs. For others, use **Find catalog APIs** or enter the catalog API ID as a custom value.
- **When a run finishes** reads the 100 most recent finished runs at each check. If more than 100 runs finish between two checks, the older ones do not start the flow.
- When you turn a flow on or save it, a run that finished in the 15 minutes before can start it once.
- Record fields depend on the catalog API. **Get run records** returns records without a fixed schema; use **Parse JSON** with the record fields from the catalog API's page if you need typed fields.
- Runs are charged per record delivered. A run that returns no records costs nothing.

## Frequently Asked Questions

### What does a run cost?

Each record delivered counts once against your balance. New accounts include 5,000 free records. Reading the records of an earlier run is free.

### Can I ask for a site that is not in the catalog?

Yes. Request it from the [catalog](https://cleanedweb.com/catalog/) or the CleanedWeb console; new sources are added to the same catalog and appear in the connector.

### Where do I get help?

Email [info@cleanedweb.com](mailto:info@cleanedweb.com) or use [cleanedweb.com/contact](https://cleanedweb.com/contact/).

## Deployment Instructions

Use the [Microsoft Power Platform Connectors CLI](https://learn.microsoft.com/en-us/connectors/custom-connectors/paconn-cli) or the custom connector wizard to create a custom connector from `apiDefinition.swagger.json`, `apiProperties.json` and `script.csx`, then create a connection with your CleanedWeb API key.

# Crossly

[Crossly](https://crossly.net) is a crosslisting platform for resellers. A seller keeps one inventory and lists it on eBay, Poshmark, Mercari, Depop, Etsy, Grailed, Vinted, Facebook Marketplace, Shopify and more; when an item sells on one marketplace, Crossly detects the sale and delists it everywhere else. This connector lets flows and agents create and crosspost listings, keep stock in sync, ship orders, answer offers and read sales reports, and start a flow the moment a sale, an order or an offer comes in.

## Publisher: Crossly

## Prerequisites

- A Crossly account ([crossly.net](https://crossly.net)).
- At least one marketplace connected in Crossly for the listing, order and offer actions to have something to act on.
- A Power Platform plan that includes premium connectors.

## Supported Operations

### Triggers

| Trigger | What it does |
| --- | --- |
| When a sale is detected | Runs when Crossly detects a new sale on any connected marketplace, with the price, fees and profit of the sale. |
| When an order is created | Runs when a new order is created from a sale, with the SKU, quantity, line items and buyer details to ship it. |
| When an offer is received | Runs when a buyer makes an offer on one of your listings on any marketplace that reports offers. |

### Account

| Action | What it does |
| --- | --- |
| Get account | Returns the Crossly account the connection signs in as, with its plan and granted scopes. |
| List marketplace accounts | Lists the marketplace accounts connected to Crossly and the status of each connection. |

### Listings

| Action | What it does |
| --- | --- |
| List listings | Lists your listings, newest first. Filter by marketplace, status, SKU or tag. |
| Get listing | Returns one listing with every marketplace copy of it and the status of each copy. |
| Create listing | Creates a listing and publishes it to the marketplaces you choose. |
| Update listing | Changes a listing and pushes the change to every marketplace it is live on. |
| Delist listing | Takes a listing down from every marketplace, or only the ones you name. |
| Crosspost listings | Publishes existing listings to more marketplaces. |
| Delist listings | Takes several listings down from every marketplace they are live on. |
| Relist listings | Ends and lists again several listings so they show as new. |
| Check listing readiness | Lists what a listing is missing before each marketplace accepts it. |
| List listing issues | Lists listing problems that need attention, such as an item sold but still live elsewhere. |

### Inventory

| Action | What it does |
| --- | --- |
| List inventory items | Lists your inventory items with their stock. |
| Get inventory item | Returns one inventory item with its stock and the listings that sell it. |
| Create inventory item | Adds an item to your inventory. |
| Update inventory item | Changes the fields of an inventory item. |
| Adjust stock | Changes the stock of one item by an amount, or sets it to a count, with a reason. |
| Set stock for items | Sets, raises or lowers the stock of several items by one value. |
| Archive inventory item | Archives an inventory item. |
| List items to restock | Lists the items at or below their reorder point with a suggested order quantity. |

### Orders, sales and offers

| Action | What it does |
| --- | --- |
| List orders | Lists your orders from every marketplace with the sale price, fees, SKU and shipping status. |
| Get order | Returns one order with its line items, buyer address and tracking. |
| Update order | Changes the status or the private notes of an order. |
| Add tracking | Adds tracking to an order, marks it shipped and sends the tracking to the marketplace. |
| Message buyer | Sends a message to the buyer of an order through the marketplace. |
| List sales | Lists the sales Crossly detected, with the price, fees and profit. |
| List offers | Lists the offers buyers made on your Crossly shop listings. |
| Respond to offer | Accepts, declines or counters an offer on a Crossly shop listing. |

### Reports

| Action | What it does |
| --- | --- |
| Get sales summary | Returns sales, units sold, net sales, fees and net profit for the last days. |
| Get sales by marketplace | Returns sales, net sales, fees and net profit for each marketplace. |
| Get daily sales | Returns sales and net sales for each calendar day. |

## Obtaining Credentials

The connector signs in with OAuth 2.0 (authorization code with PKCE). When you create a connection, sign in with your Crossly account and approve the access the connector asks for:

| Scope | Used for |
| --- | --- |
| `listings:read`, `listings:write` | Reading, creating, changing and delisting listings. |
| `inventory:read`, `inventory:write` | Reading and changing inventory and stock. |
| `orders:read`, `orders:write` | Reading orders, adding tracking and messaging buyers. |
| `sales:read`, `analytics:read` | Sales and the sales reports. |
| `inbox:read`, `inbox:write` | Reading and answering offers. |
| `accounts:read` | Listing your connected marketplace accounts. |
| `webhooks:read`, `webhooks:write` | Registering and removing the webhook behind each trigger. |
| `openid`, `offline_access` | Signing in and keeping the connection signed in. |

There is no key to copy. To disconnect, delete the connection, or revoke **Crossly for Microsoft Power Platform** in Crossly under Settings > API & developers > Connected apps.

## Getting Started

1. Create a flow with the **When an order is created** trigger.
2. Add **Get order** with the order ID from the trigger to read the buyer address once it is known (the trigger's `Address pending` is true until the marketplace sends it).
3. Ship, then add **Add tracking** with the order ID, tracking number and carrier. Crossly marks the order shipped and sends the tracking to the marketplace.

Other ideas: post every sale to a Teams channel with **When a sale is detected**; set stock from a spreadsheet with **Set stock for items**; let an agent answer "how did I do this week" with **Get sales summary**.

## Known Issues and Limitations

- **List offers** and **Respond to offer** cover offers on Crossly shop listings. **When an offer is received** fires for every marketplace that reports offers, but an offer on another marketplace is answered on that marketplace or in the Crossly inbox.
- Listing, delisting, crossposting and relisting run in the background. The action returns the jobs it started; read the result with **Get listing** a minute later.
- Prices of listings and orders are dollars in the store currency; fields that end in `Cents` are whole cents.
- A trigger's webhook belongs to the connection. Deleting the connection, or revoking the app in Crossly, ends its triggers.
- Crossly sends a `test.ping` event to every webhook when you press **Send test** in Crossly; the trigger then runs with that event's type, so check **Event type** when you test.
- Crossly limits how long one sign-in lasts (90 days). When a connection stops working after that, fix the connection and sign in again.
- Requests are rate limited per account. A flow that loops over thousands of items should use the bulk actions (**Set stock for items**, **Crosspost listings**, **Delist listings**).

## Frequently Asked Questions

### Which marketplaces does Crossly support?

The full list is at [crossly.net/guides/platform-overview](https://crossly.net/guides/platform-overview). Use **List marketplace accounts** to see the ones connected to your account.

### Where is the API reference?

At [crossly.net/docs](https://crossly.net/docs). The connector calls the same API (`https://crossly.net/api/v1`).

### Where do I get help?

Email support@crossly.net or visit [crossly.net/support](https://crossly.net/support).

## Deployment Instructions

To deploy this connector as a custom connector in your own environment:

1. Register an OAuth app in Crossly (Settings > API & developers > Apps) with the redirect URI the custom connector shows on its Security tab (`https://global.consent.azure-apim.net/redirect/...`) and the scopes above. Copy the client ID and the client secret.
2. Install the [Power Platform connectors CLI](https://learn.microsoft.com/connectors/custom-connectors/paconn-cli) (`pip install paconn`) and sign in with `paconn login`.
3. Put your client ID in `apiProperties.json`, then run:

   ```
   paconn create --api-def apiDefinition.swagger.json --api-prop apiProperties.json --icon icon.png --script script.csx --secret <client secret>
   ```

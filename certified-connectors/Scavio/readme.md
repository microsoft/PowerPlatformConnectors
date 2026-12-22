# Scavio

Scavio returns real-time search and product data as structured JSON. Use it to run Google web, Maps, News and Shopping searches, read Google Maps reviews, search YouTube and pull video transcripts, look up Amazon, Walmart, Costco, Allegro and Mercado Libre products, and search Reddit and TikTok.

## Publisher: Scavio LLC

## Prerequisites

- A Scavio account. Sign up at [dashboard.scavio.dev](https://dashboard.scavio.dev). New accounts get 50 free credits with no card required.
- A Scavio API key, created in the dashboard.
- A plan that includes premium connectors.

## Obtaining Credentials

1. Sign up or sign in at [dashboard.scavio.dev](https://dashboard.scavio.dev).
2. Open **API Keys** and create a key.
3. When you add a Scavio connection, paste the key into the **API Key** field.

### For the Microsoft certification review team

A free account is enough to run every operation once or twice. For a review account with more credits, email hello@scavio.dev.

## Supported Operations

Every operation costs credits from your Scavio balance. The response of each call reports `credits_used` and `credits_remaining`.

| Operation | What it returns | Credits |
|---|---|---|
| Search Google | Organic results, AI Overview, ads, People Also Ask, top stories | 1 |
| Search Google Maps | Up to 20 places per page with rating, address, phone, website, hours | 1 |
| Get Google Maps reviews | Reviews for a place with rating, text, date and owner response | 1 |
| Search Google News | Articles with title, link, source and date | 1 |
| Search Google Shopping | Products with price, store, rating and delivery | 1 |
| Search YouTube | Videos, shorts, channels and playlists with views and duration | 2 |
| Get YouTube transcript | A video's transcript as text or timed SRT | 5 |
| Search Amazon products | Products with ASIN, price, rating and Prime status | 1 |
| Get Amazon product | One product by ASIN with price, availability, seller and features | 1 |
| Search Walmart products | Products with price, rating, seller and fulfillment | 1 (2 for Mexico or a store) |
| Search Costco products | Products with item number, price, promotions, rating and stock status | 2 (1 outside the US) |
| Get Costco product | One US or Canada product with price, specifications, variants and optional live online stock | 1 |
| Search Allegro offers | Offers with price, delivery price, seller, rating and units sold | 2 |
| Get Allegro offer | One offer with price, stock, parameters, delivery options and seller | 2 |
| Search Mercado Libre products | Listings with price, discount, installments, seller and shipping | 2 |
| Get Mercado Libre product | One product with price, stock, seller, rating and specifications | 2 |
| Search Reddit | Posts with title, text, subreddit, score and comment count | 1 |
| Search TikTok videos | Videos with caption, author, music and engagement counts | 1 |
| Get account usage | Plan, credit balance and usage | Free |

## Getting Started

1. Create a flow with a trigger such as **Recurrence**.
2. Add the **Search Google** action, enter a query, and set **Country** to the market you track.
3. Add **Apply to each** over **Organic Results** and save each **Title**, **Link** and **Position** to a list or table.

Other common flows:

- Pull new Google Maps reviews for your locations every morning and post low ratings to a channel.
- Run **Search Google Maps** for a category and city, and save each business name, phone number and website to a table.
- Check an Amazon, Walmart or Costco price daily and send an alert when it drops.
- Track a competitor's offers on Allegro or Mercado Libre and log price and stock changes to a spreadsheet.
- Save the transcript of each new YouTube video in a channel to a document library.

## Known Issues and Limitations

- Actions time out after 120 seconds. If a slow source site causes a timeout, retry the request.
- **Get Costco product** covers the US and Canada. Its price is the price before promotions; pass an item number, because the price can be empty for a product ID.
- Results reflect what each site shows at the time of the call; they are not cached history.
- Fields that appear only on some results, such as product specifications or review detail tags, are in the raw response body but are not listed as dynamic content.
- Requests beyond your plan's concurrency limit return HTTP 429. Turn on the action's retry policy, or run fewer requests in parallel.

## Common Errors and Remedies

| Status | Meaning | What to do |
|---|---|---|
| 400 | A parameter is missing or invalid | Check the message in the response body |
| 401 | The API key is missing or invalid | Update the connection with a valid key |
| 402 | Not enough credits | Top up or upgrade at dashboard.scavio.dev |
| 404 | Nothing was found for the ID, URL or query | Check the input value |
| 429 | Too many requests at once | Retry after a moment or lower parallelism |
| 502 | The source site could not be reached | Retry the request |

## Frequently Asked Questions

### How is Scavio priced?
Scavio sells credits. Plans and pay-as-you-go prices are at [scavio.dev/pricing](https://scavio.dev/pricing).

### Which countries does Search Google support?
Any country Google serves. Set **Country** to a two-letter code such as us, gb or de, and **Language** to a code such as en or de.

### How do I get the next page of results?
Google operations take an **Offset**; Amazon, Walmart, Costco, Allegro and Mercado Libre take a **Page**; YouTube, Reddit and TikTok return a cursor to pass into the next call.

### Where can I find every endpoint?
This connector covers the most used operations. The full API, with more than 200 platforms, is documented at [scavio.dev/docs](https://scavio.dev/docs).

## Helpful links

- [Scavio documentation](https://scavio.dev/docs)
- [Pricing](https://scavio.dev/pricing)
- [Support](https://scavio.dev/support)

## Deployment Instructions

Deploy this connector as a custom connector with the
[Power Platform Connectors CLI](https://learn.microsoft.com/connectors/custom-connectors/paconn-cli):

```
paconn login
paconn create --api-def apiDefinition.swagger.json --api-prop apiProperties.json --icon icon.png
```

Then create a connection with your Scavio API key and test any operation.

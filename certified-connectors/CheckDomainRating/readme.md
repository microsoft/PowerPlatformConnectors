# CheckDomainRating.com
Checking how strong a domain is, one site at a time, is slow when you have a list. CheckDomainRating.com gives any domain a rating from 0 to 100: an independent 0 to 100 logarithmic rating based on the number and authority of unique linking domains, computed from our own web-scale link index, refreshed monthly. With this connector your flows and apps can rate up to 100 domains in one step, for example every new lead's website, and fetch the monthly data files.

## Publisher: Two Phase, LLC

## Prerequisites
A CheckDomainRating.com account (free) and an API key. A free key can make 25 requests a day (counted in UTC), with up to 100 domains in each. The monthly plan removes the daily limit and adds the newest data file. The yearly data licence adds every monthly file.

## Supported Operations
### Rate domains
Gets the rating (0 to 100) of up to 100 domains or URLs in one request. Results come back in the order sent, each with the input, the domain it was read as and the rating. A URL is reduced to its domain. An entry that cannot be read as a domain comes back with an empty domain and rating.

### List data downloads
Lists the monthly data files your plan covers, newest first. Each has its size, how many domains it rates and a signed download link that stops working after the time you choose (one hour by default, one day at most). Needs a monthly plan or a yearly data licence.

## Obtaining Credentials
1. Create a free account at [checkdomainrating.com](https://checkdomainrating.com) (a sign-in link is sent to your email).
2. Open your account page and create an API key. It starts with `cdr_`.
3. Copy the key straight away. It is shown only once. If you lose it, create a new one.
4. When you create a connection, paste the key into **API key**. The connector sends it as `Authorization: Bearer <key>`.

## Getting Started
1. Add the **Rate domains** action to a flow.
2. Put the domains in **Domains**, for example the website field of a new lead.
3. Use **Rating** from the result in later steps, for example to send leads with a rating of 40 or more to your sales team first.

## Known Issues and Limitations
- One request takes at most 100 domains. Split longer lists with an **Apply to each** loop over chunks of 100.
- A free key can make 25 requests a day. The 26th returns error 429 `daily_limit_reached` until midnight UTC.
- **List data downloads** returns error 403 `subscription_inactive` without a monthly plan or a yearly data licence.
- The data files are large (Parquet, about 24 GB each). Download them with a tool made for large files, not inside a flow.
- Ratings change once a month, when a new release comes out.

## Frequently Asked Questions
### What does the rating measure?
It is an independent 0 to 100 logarithmic rating based on the number and authority of unique linking domains, computed from our own web-scale link index, refreshed monthly.

### Is the list of domains I send stored?
No. Nothing about the list is logged, cached or stored.

### Where do I get help?
Email hello@checkdomainrating.com.

## Deployment Instructions
Run the following commands with the [Power Platform Connectors CLI](https://learn.microsoft.com/connectors/custom-connectors/paconn-cli) and follow the prompts:

```sh
paconn create --api-def apiDefinition.swagger.json --api-prop apiProperties.json --icon icon.png
```

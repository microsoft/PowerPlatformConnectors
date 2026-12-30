# IPGeolocation.io
IPGeolocation.io gives location, network and security data for IPv4 and IPv6 addresses. This connector looks up the country, city, coordinates, time zone, currency, ASN and company of an IP address or domain, and checks it for VPN, proxy, residential proxy, Tor, relay, bot, spam and known attacker activity, with a threat score from 0 to 100. It also returns ASN details and abuse contacts, converts times between time zones, returns sunrise, sunset and moon data, and parses user agent strings, with bulk actions for up to 50,000 entries per request.

## Publisher: IPGeolocation.io

## Prerequisites
You need an IPGeolocation.io account and API key. Sign up at [app.ipgeolocation.io](https://app.ipgeolocation.io).

- The free plan covers Get IP geolocation (without Include Additional Data or domain lookups), the time zone actions and the astronomy actions, all in English.
- A paid plan is needed for the security actions, the abuse contact actions, ASN details, user agent parsing, all bulk actions, domain lookups, other languages and Include Additional Data.
- API keys from database-only plans are not accepted.

## Supported Operations

### Get IP geolocation
Returns the country, state, city, ZIP code, coordinates, ASN, currency and time zone of an IPv4 address, IPv6 address or domain. Paid plans also get network and company data. Include Additional Data can add security data (VPN, proxy, Tor and threat score), the abuse contact, the hostname and the accuracy radius. 1 credit, plus 2 for security data and 1 for abuse data.

### Get IP geolocation in bulk
The same lookup for up to 50,000 IP addresses or domains in one request, with one result per entry in the same order. Each valid entry costs the same as a single lookup.

### Get IP threat score with VPN and proxy detection
Checks an IPv4 or IPv6 address for VPN, proxy, residential proxy, Tor, relay, bot, spam, cloud provider and known attacker activity. Returns a threat score from 0 to 100, plus provider names, confidence scores and last-seen dates when known. 2 credits.

### Get IP threat score with VPN and proxy detection in bulk
The same check for up to 50,000 IP addresses in one request. 2 credits for each valid address.

### Get ASN details by number or IP address
Returns an Autonomous System Number (ASN), or the ASN that routes an IP address, with its organization, country, registry, allocation date, type and route counts. Include Additional Data adds peers, upstream and downstream networks, routes and the WHOIS record. 1 credit.

### Get IP abuse contact
Returns the abuse contact of the network that owns an IP address: name, organization, address, emails, phone numbers and route. 1 credit.

### Get IP abuse contacts in bulk
The same lookup for up to 50,000 IP addresses in one request. 1 credit for each address that has an abuse contact.

### Get time zone and current local time
Returns the local date and time, UTC offset and daylight saving details for a time zone name, coordinates, location name, IP address, airport code (IATA or ICAO) or UN/LOCODE. 1 credit.

### Convert time between time zones
Converts a date and time from one place to another and returns both times and the difference. 1 credit.

### Get sunrise and sunset times and moon phase
Returns sunrise, sunset, moonrise, moonset, twilight, golden hour, blue hour, solar noon, day length and moon phase for a place and date, plus the current sun and moon positions. 1 credit.

### Get sunrise and sunset times for a date range
The same daily data for one place over up to 90 days. 1 credit per request.

### Parse a user agent string
Returns the browser, device, rendering engine and operating system of a user agent string. Crawlers and scripts have the type Robot. 1 credit.

### Parse user agent strings in bulk
The same for up to 50,000 user agent strings in one request. 1 credit per string.

## Obtaining Credentials
1. Sign in to the [IPGeolocation.io dashboard](https://app.ipgeolocation.io).
2. Copy your API key.
3. When you create a connection, paste the key into **API Key**.

The connector sends the key in the `X-IPGeolocation-API-Key` request header, never in the URL.

## Getting Started
1. Add **Get IP threat score with VPN and proxy detection** to a flow and enter an IP address, for example from a sign-up form or a security alert.
2. Use **Threat Score**, **Is VPN**, **Is Residential Proxy** or **Is Tor** in a condition to flag or block the request.
3. Add **Get IP abuse contact** to find where to report the address.
4. To check many addresses at once, pass an array to a bulk action. Results come back in the same order as the input.

## Known Issues and Limitations
- **Response size.** Power Automate accepts responses of up to 100 MB. A full bulk geolocation result is about 1.8 KB per entry, or about 2.5 KB with security data. With Include Additional Data, send up to 25,000 entries per request, or use Fields to Return.
- **Private and reserved addresses** (for example 10.0.0.1 or 192.168.1.1):
  - single actions return HTTP 423;
  - bulk actions return an entry with only a message field, at no cost. Failed bulk entries have no IP field, so match them to your input by position.
- **Empty input.** IP Address can't be empty in Get IP geolocation, Get IP threat score and Get IP abuse contact. Get ASN details, Get time zone and the astronomy actions are different: with no input, they return data for the IP address of the server that runs the flow, not yours.
- **User agent bulk.** An empty string in the list fails the whole request. Remove empty entries first.
- **Domains.** Internationalized domain names need the punycode form, for example xn--bcher-kva.de.
- **IP allow lists.** If your API key has an IP allow list, requests from this connector are refused (HTTP 403), because they come from Microsoft servers.

## Frequently Asked Questions
### Does the connector store my data?
No. Each action calls the IPGeolocation.io API and returns the result to your flow.

### How do I lower the credits used?
- Use Fields to Return or Fields to Exclude to get only what you need.
- Use the security or abuse actions directly when you don't need location data.
- Use the bulk actions for many addresses.

## Deployment Instructions
Download `apiDefinition.swagger.json` and `apiProperties.json` from this folder and create the connector with the [Power Platform Connectors CLI](https://learn.microsoft.com/en-us/connectors/custom-connectors/paconn-cli):

```
paconn create --api-def apiDefinition.swagger.json --api-prop apiProperties.json
```

Or, in Power Automate, open **Custom connectors**, choose **New custom connector > Import an OpenAPI file**, and select `apiDefinition.swagger.json`.

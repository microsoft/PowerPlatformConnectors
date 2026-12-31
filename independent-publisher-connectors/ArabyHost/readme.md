# ArabyHost (Independent Publisher)

ArabyHost is a hosting and domain company for Egypt and the Arab world. Check, register, renew and manage domain names, their nameservers and DNS records, and follow orders and prices from your reseller account. The connector uses the public ArabyHost reseller API.

## Publisher: ArabyHost

ArabyHost owns and runs this service.

## Prerequisites

- To build and test a flow: nothing. The public key `ahdp_test` answers every operation with sample data. It never buys anything.
- To manage real domains: an ArabyHost reseller account with a balance, and its own key.

## Supported Operations

### Get your account

Returns the name, currency and balance of your account.

### List prices

Returns your price for every domain extension, for one year.

### Check a domain name

Returns whether a domain name is free to register, and your price for it.

### List your domains

Returns the domains of your account with their status and expiry date.

### Register a domain

Registers a domain in the name of its owner. The price is taken from your balance, and it is returned if the registry refuses.

### Get a domain

Returns one domain with its status, expiry date and nameservers.

### Renew a domain

Adds years to a domain. The price is taken from your balance.

### Change nameservers

Points a domain at other nameservers.

### List DNS records

Returns the DNS records of a domain that uses ArabyHost DNS.

### Add a DNS record

Adds one DNS record and leaves the other records as they are.

### Remove a DNS record

Removes one DNS record and leaves the other records as they are.

### List orders

Returns your orders, newest first.

### Get an order

Returns one order and its state.

## Obtaining Credentials

The connector uses an API key. Sign in to the [ArabyHost panel](https://panel.arabyhost.com), open the Domain API page and create a key. Paste the key on its own: the connector adds the `Bearer` prefix. To try the connector without an account, use the public key `ahdp_test`.

## Getting Started

1. Create a connection with the key `ahdp_test`.
2. Add **Check a domain name** and enter `example.com`. The answer says that the name is taken.
3. Add **List your domains** to see three sample domains with their expiry dates.
4. Replace the key with your own when you are ready to manage real domains.

The [API documentation](https://arabyhost.com/en/domain-reseller/docs/) describes every field.

## Known Issues and Limitations

- Registering a domain can take up to 90 seconds. Send your own request ID so that a repeated run never orders twice.
- DNS records can be changed only for domains that use ArabyHost DNS.
- Amounts are text with two decimals, in the currency of your account.

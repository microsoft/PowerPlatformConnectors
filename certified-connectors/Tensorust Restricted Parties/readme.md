# Tensorust Restricted Parties

Screen businesses and people against US restricted-party lists (DoD 1260H, Section 889, FCC Covered List, UFLPA, BIOSECURE) and, with a global plan, the OFAC SDN and non-SDN, UN Security Council, EU, UK, Canada and Australia sanctions lists and the companies those parties own or control. Each answer is a hit, review or clear decision with the reasons and the lists checked, so a flow can approve, hold or route a vendor, customer or counterparty for review.

## Publisher: Tensorust LLC

## Prerequisites

A Tensorust Restricted Parties API key. Subscribe at https://tensorust.com/restricted-parties; the key (it starts with `urp_`) is shown after checkout and sent by email.

## Supported Operations

### Screen a business
Screens one business name (optionally with its registration country) and returns hit, review or clear with reasons, list hits and ownership flags.

### Screen up to 25 businesses
Screens up to 25 business names in one call. Results come back in input order.

### Screen a vendor list
Screens a whole vendor or customer list and returns scored matches with reasons, ownership exposure and a hit, review and clear summary.

### Get ownership exposure
Shows whether listed parties own or control a business under the OFAC 50 Percent Rule and the BIS Affiliates Rule, with the ownership path.

### Screen as of a past date
Screens a business against the lists in force on a past date and returns signed evidence of what was listed then, for audits and look-backs.

### KYB check: company, owners and officers
Screens a company, its owners and its officers in one call against the OFAC SDN and non-SDN, UN Security Council, EU, UK, Canada and Australia sanctions lists and the US restricted lists, and tests known and declared ownership under the OFAC 50 Percent Rule and the EU and UK ownership-and-control rules. Needs a global plan key.

### Global sanctions lists covered
Lists the global sanctions lists screened, entries per list and when each was last refreshed.

### Global sanctions list changes / Was it on a global sanctions list on a date
Additions, removals and amendments on the global lists, and point-in-time answers with signed evidence (Global Pro).

### Watch businesses / List watched businesses / Stop watching a business
Maintain a watchlist of the businesses you work with.

### Get watchlist alerts
Returns new list entries that match businesses on your watchlist, after a cursor. Store `next_cursor` and pass it on the next run (for example from a scheduled flow) to get only new alerts.

### Get list status
Returns when the lists were last updated and the current release.

## Obtaining Credentials

1. Subscribe at https://tensorust.com/restricted-parties.
2. Copy the API key shown after checkout (also sent by email).
3. When you create a connection, paste the key into **API Key**.

## Getting Started

1. Add the **Screen a business** action to a flow that runs when a vendor or customer is created.
2. Pass the business name and, if you have it, the two-letter registration country.
3. Branch on `decision`: `clear` continues, `review` or `hit` sends the record to your compliance reviewer with the `reasons`.

## Known Issues and Limitations

- Results are evidence for a compliance review, not legal advice.
- A key opens the operations its plan includes; other operations return HTTP 403.
- Screen up to 25 businesses accepts at most 25 names per call.
- Screen a vendor list accepts JSON rows through this connector.

## Privacy

https://feed.tensorust.com/privacy

## Support

support@tensorust.com

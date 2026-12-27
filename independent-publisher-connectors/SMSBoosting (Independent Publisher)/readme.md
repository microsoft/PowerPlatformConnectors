# SMSBoosting (Independent Publisher)

SMSBoosting delivers bulk SMS across 200+ countries with per-country pricing, white-label send logs and PDF delivery reports. This connector lets Microsoft Power Platform and Azure Logic Apps get SMS price quotes, send single or batch SMS, query delivery status, check account balance and retrieve sending history.

## Publisher: Echo26731

## Prerequisites

- An active SMSBoosting account at [smsboosting.com/microsoft](https://smsboosting.com/microsoft).
- A workspace interface key (type **API**). Free test credits are available on signup.

## How to get credentials

1. Sign in at [login.smsboosting.com](https://login.smsboosting.com/).
2. Open **WorkSpace**, enter your workspace, and open **Keys / Key Management**.
3. Select **Create Key**, choose key type **API (interface key)**, and copy the plaintext key immediately (it is shown only once).
4. Paste the raw key (without the `Bearer ` prefix) into the **API Key** field when creating the connection. The connector automatically adds the `Bearer ` prefix to every request.

Full API reference is available in the console under **User Guide > API Center** and at [smsboosting.com/api-support/](https://smsboosting.com/api-support/).

## Supported Operations

- `Get SMS Quote` (`GetQuote`): estimate credits for numbers and a message body, with optional country dialing code.
- `Send SMS` (`SendSMS`): send a simple single or multi-recipient SMS, optionally asynchronous.
- `Send Batch SMS` (`SendBatchSMS`): send multiple messages with individual content in one call.
- `Get Delivery Status` (`GetDeliveryStatus`): query delivery reports by comma-separated query IDs.
- `Get Account Balance` (`GetBalance`): query main balance, gift credits and available credits.
- `Get Send History` (`GetSendHistory`): paginated sending history with optional time range and ID filters.

## Known Issues and Limitations

- Only workspace **interface keys** (type API) are supported; login tokens and agent (MCP) keys cannot be used.
- Delivery status is updated asynchronously from downstream delivery receipts; immediately after sending, status may still be pending.
- Messages may trigger content moderation; in that case a response can contain a `review` prefixed ID, which can be checked later with `Get Delivery Status` or `Get Send History`.
- All API calls use HTTPS POST with a JSON body.

## Support

For questions or assistance, contact [support@smsboosting.com](mailto:support@smsboosting.com) or use the support page at [smsboosting.com/contact-us/](https://smsboosting.com/contact-us/).

Privacy policy: [smsboosting.com/privacy-policy/](https://smsboosting.com/privacy-policy/)

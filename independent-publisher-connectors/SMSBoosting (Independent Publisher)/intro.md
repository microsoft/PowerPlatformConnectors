# SMSBoosting (Independent Publisher)

## Publisher

Echo26731 (GitHub: https://github.com/Echo26731)

## Connector overview

SMSBoosting delivers bulk SMS across 200+ countries with per-country pricing, white-label send logs and PDF delivery reports. This connector exposes the SMSBoosting public HTTPS Open API v1 to Microsoft Power Platform and Azure Logic Apps so users can get SMS price quotes, send single or batch SMS, query delivery status, check account balance and retrieve sending history.

## API documentation

- Public API reference: https://smsboosting.com/api-support/
- Service website: https://smsboosting.com/microsoft
- Privacy policy: https://smsboosting.com/privacy-policy/
- Contact / support: https://smsboosting.com/contact-us/

## Authentication

API Key (Bearer token). Users create a workspace interface key (type API) in the SMSBoosting console under WorkSpace > Keys, then paste the raw key into the connector's API Key field. The connector automatically prepends "Bearer " to the Authorization header via the setheader policy. OAuth2 is not used.

Base URL: https://login.smsboosting.com/sms-boot
Base path: /sms-boot/sms/boosting/v1
All operations use HTTPS POST with a JSON body.

## Supported operations

- Get SMS Quote (GetQuote): estimate credits for numbers and a message body, with optional country dialing code.
- Send SMS (SendSMS): send a simple single or multi-recipient SMS, optionally asynchronous.
- Send Batch SMS (SendBatchSMS): send multiple messages with individual content in one call.
- Get Delivery Status (GetDeliveryStatus): query delivery reports by comma-separated query IDs.
- Get Account Balance (GetBalance): query main balance, gift credits and available credits.
- Get Send History (GetSendHistory): paginated sending history with optional time range and ID filters.

## Prerequisites

An active SMSBoosting account at https://smsboosting.com/microsoft with a workspace interface key. Free test credits are available on signup.

## Known issues and limitations

- Only workspace interface keys (type API) are supported; login tokens and agent (MCP) keys cannot be used.
- Delivery status is updated asynchronously from downstream delivery receipts; immediately after sending, status may still be pending.
- Messages may trigger content moderation; in that case a response can contain a "review" prefixed ID, which can be checked later with Get Delivery Status or Get Send History.
- All API calls use HTTPS POST with a JSON body.
- External infrastructure connector, so it is classified as a premium tier connector.

## Support

Questions or assistance: support@smsboosting.com or https://smsboosting.com/contact-us/.
For certification correspondence, the GitHub account email associated with Echo26731 can also be used.

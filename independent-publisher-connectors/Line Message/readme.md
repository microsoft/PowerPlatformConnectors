# Line Message

Send LINE messages (text, sticker, image, location) from Power Automate, Power Apps, Logic Apps and Copilot Studio through your own LINE Official Account (Messaging API).

**Coming from LINE Notify?** LINE Notify ended on March 31, 2025. This connector is a direct replacement: create a LINE Official Account once, add it as a friend, and your flows can push messages to you or your team again.

## Publisher: Felaray Ho

## Prerequisites

- A LINE account
- A LINE Official Account with the Messaging API enabled (free plan is fine), see [Getting started with the Messaging API](https://developers.line.biz/en/docs/messaging-api/getting-started/)
- Every person who should receive messages must **add the Official Account as a friend** (scan its QR code in the console). Messages cannot be pushed to people who have not added it.

## Getting your credentials

### 1. Channel access token (used to create the connection)

1. Open the [LINE Developers Console](https://developers.line.biz/console/) and select your provider and channel.
2. Open the **Messaging API** tab.
3. At the bottom, under **Channel access token (long-lived)**, click **Issue** and copy the token.
4. Paste it into **Channel Access Token** when creating the connection. The `Bearer ` prefix is optional: the connector adds it if missing.

### 2. User ID (the `to` field)

The `to` field is a **user ID** like `U4af4980629...` (a `U` followed by 32 characters). It is **not** the LINE ID you search for in the app.

- **Your own user ID:** console > your channel > **Basic settings** tab > **Your user ID**.
- **Other people's user IDs:** they are delivered to your bot's webhook when the person adds the account as a friend or sends it a message (`source.userId` in the webhook event). Group IDs (`C...`) and room IDs (`R...`) can also be used in `to`.

## Supported Operations

### Send Message To User
Push one or more messages to a user, group or room.

### Broadcast Message To All Friends
Send messages to everyone who has added the Official Account as a friend. No user ID needed, so this is the easiest way to replace LINE Notify for personal or team alerts. Each recipient counts toward the monthly quota.

### Send Message To Multiple Users
Send the same messages to up to 500 user IDs.

### Get Monthly Message Quota
Returns the monthly message limit (`type` is `none` or `limited`, with `value`).

### Get Messages Sent This Month
Returns `totalUsage`. Compare it with the quota before sending to avoid `429` errors.

### Get User Profile
Returns the display name, picture URL, status message and language of a friend by user ID.

### Message fields
All send operations use the same message format:

| Message type | Fields to fill |
|---|---|
| `text` (default) | `text` |
| `sticker` | `packageId`, `stickerId` (see the [sticker list](https://developers.line.biz/en/docs/messaging-api/sticker-list/)) |
| `image` | `originalContentUrl`, `previewImageUrl` (public HTTPS URLs, JPEG or PNG) |
| `location` | `title`, `address`, `latitude`, `longitude` |

Up to 5 messages can be sent in one call.

## Quick start: your first flow (2 minutes)

1. In Power Automate, create an **Instant cloud flow** with a manual trigger.
2. Add the action **Line Message > Broadcast Message To All Friends** (or **Send Message To User** if you have a user ID).
3. Create the connection with your channel access token.
4. In `messages`, add one item with `text` = `Hello from Power Automate`. For **Send Message To User**, set `to` to your own user ID from **Basic settings**.
5. Run the flow. The message arrives in the chat with your Official Account.

Ideas once it works: notify LINE when a Microsoft Forms response arrives, when an approval is needed, when a SharePoint item changes, or send a daily summary on a schedule.

## Troubleshooting

| Error | Cause | Fix |
|---|---|---|
| `401` Authentication failed | Token revoked or reissued, or the channel secret pasted instead of the token | Edit the connection and paste a current long-lived channel access token |
| `400` The property, 'to', in the request body is invalid | A LINE ID or display name was used instead of a user ID | Use the `U...` user ID (see above) |
| `400` on other fields | Fields for the wrong message type filled, image URL not HTTPS | Fill only the fields for the chosen type |
| `429` You have reached your monthly limit | The Official Account's monthly free message quota is used up | Check with **Get Messages Sent This Month** / **Get Monthly Message Quota**, upgrade the plan, or send fewer messages |
| `429` Too many requests | Rate limit hit (loops sending many messages quickly) | Add a delay or batch messages (up to 5 per call) |
| Nothing arrives, no error | The recipient has not added (or has blocked) the Official Account | Ask them to add it as a friend |

## Known Issues and Limitations

- Free plans include a limited number of push messages per month (for example 200 in Taiwan and Japan). Exceeding it returns `429`.
- Broadcast sends to every friend; each recipient counts as one message toward the quota.
- Receiving messages (webhook trigger) and reply messages are not supported yet.

## Deployment Instructions

Please use [these instructions](https://learn.microsoft.com/en-us/connectors/custom-connectors/paconn-cli) to deploy this connector as a custom connector in Microsoft Power Automate and Power Apps.

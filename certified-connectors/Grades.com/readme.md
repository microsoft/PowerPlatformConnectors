# Grades.com
Grades.com is a review management platform for businesses. It collects a business's reviews from Google, Facebook,
BBB and other review sites in one place, sends review requests by email or text, and drafts replies with
Grades.com AI. This connector starts flows when reviews, replies, AI drafts or review request activity happen, and
lets flows and apps send review requests, add contacts, reply to reviews, approve AI drafts and find reviews.

## Publisher: Melen, LLC
Melen, LLC publishes Grades.com (https://www.grades.com).

## Prerequisites
- A Grades.com account (https://www.grades.com) with at least one business. Plans: Starter, Pro and Premium.
- Triggers need the Pro or Premium plan. Send a review request sends email on every plan (Starter: 50 a month) and
  texts on Pro and Premium, only to customers who agreed to texts.
- A Grades.com API key (see Obtaining Credentials).

## Supported Operations
The connector supports the following triggers and actions. Every operation asks for the **Business** (a business
location in Grades.com), picked from a list of the businesses the API key can reach.

### Triggers
#### When a new review is found
Triggers when Grades.com finds a new review of the business on Google, Facebook or another connected review site, or a customer leaves one on Grades.com. Triggers need the Pro or Premium plan.

#### When a review is removed
Triggers when a review disappears from its review site. Grades.com keeps the review in its archive. Triggers need the Pro or Premium plan.

#### When a review gets a reply
Triggers when a review gets an owner reply from Grades.com, Grades.com AI or the review site. Triggers need the Pro or Premium plan.

#### When AI drafts need approval
Triggers when Grades.com AI has new drafts waiting for approval. One notification can carry several drafts in the Drafts list: use Apply to each to handle them one by one. Triggers need the Pro or Premium plan.

#### When an AI reply is posted
Triggers when Grades.com AI posts a reply, approved by you or automatic. Triggers need the Pro or Premium plan.

#### When a new review page is found
Triggers when Grades.com finds new pages about the business on the web. One notification can list several pages in the Pages list: use Apply to each to handle them one by one. Triggers need the Pro or Premium plan.

#### When the AI Reputation changes
Triggers when what an AI assistant (ChatGPT, Perplexity, Gemini or Claude) says about the business changes. Triggers need the Pro or Premium plan.

#### When a review request link is clicked
Triggers when a customer clicks the link in a review request email or text. Triggers need the Pro or Premium plan.

#### When a review page is opened from a request
Triggers when a customer opens the review page from a review request. Triggers need the Pro or Premium plan.

#### When a review is left after a request
Triggers when a new review is matched to a review request, meaning the customer left a review. Triggers need the Pro or Premium plan.

#### When a customer opts out of review requests
Triggers when a customer opts out of review requests (unsubscribe link, bounce or complaint). Triggers need the Pro or Premium plan.

### Actions
#### Send a review request
Sends a review request by email or text asking a customer to review the business. Everyone gets the same message of the chosen campaign, and sending again with the same reference returns the first request instead of sending twice. Texts need the Pro or Premium plan and a customer who agreed to texts; Starter sends email (50 a month).

#### Add or update a contact
Adds a customer to the review request contacts of a business, or updates the contact with the same email, phone or customer ID. Fill in an email or a phone.

#### Reply to a review
Posts an owner reply to a review. Google replies go to Google; replies for other sites are saved in Grades.com with a link to paste them on the site.

#### Approve an AI draft
Approves a reply draft of Grades.com AI, optionally with your own text, and carries it out.

#### Find reviews
Returns the newest reviews of a business that match a text, rating, site or reply status.

#### List all businesses
Returns every business (location) your API key reaches, with its Grades.com ID, website and phone. Use a Filter array action to pick one by name or website.

## Obtaining Credentials
The connector uses an API key.

1. Sign in at https://my.grades.com.
2. Open **Reviews MCP** > **API keys** and create a key with the scopes
   `reviews:read`, `reviews:write`, `companies:read`.
3. Copy the key (it starts with `gk_live_` and is shown once).
4. When you create a connection, paste only the key into **API Key**. The connector sends it as
   `Authorization: Bearer <key>`.

A key reaches the businesses of the user who created it. Revoke a key at any time on the same page.

## Getting Started
1. Create an automated cloud flow with the trigger **When a new review is found** and pick the business.
2. Add an action that uses the dynamic content Review Rating, Review Author, Review Text and Review Link, for
   example an email to the team.
3. Save the flow. The next new review of that business runs it.

To answer reviews from a flow, add **Reply to a review** with the business and the Review ID from the trigger. To
ask customers for reviews when a job is done, add **Send a review request** to a flow started by your CRM or
scheduling system.

## Known Issues and Limitations
- Triggers need the Pro or Premium plan; on Starter the subscription is refused with 402 `plan_upgrade_required`.
- **When AI drafts need approval** and **When a new review page is found** return a list (Drafts, Pages); loop
  over it with **Apply to each**.
- Flows cannot check the `X-Grades-Signature` header of a delivery; the callback URL of the flow is itself secret.
- Grades.com disables a webhook subscription after repeated failed deliveries; turning the flow off and on again
  subscribes it again.
- Texts go out only to customers with a recorded consent to texts, between 9:00 and 20:00 in the customer's time
  zone. A customer who answers STOP is opted out of texts from every business.
- The API limits how many requests a key can send per minute and answers 429 when the limit is reached.
- **Reply to a review** posts to Google when the business has connected Google in Grades.com. Replies for other
  sites are saved in Grades.com with a link to paste them on the site.

## Frequently Asked Questions
### Which review sites are covered?
Google, Facebook, BBB and other review sites a business connects in Grades.com, plus reviews left directly on
Grades.com. The Review Site field of each review names its platform.
### Does the connector post replies on its own?
No. The connector posts a reply only when a flow runs **Reply to a review** or **Approve an AI draft**. Separately,
a business can turn on automatic replies for Grades.com AI in Grades.com; **When an AI reply is posted** reports those.

## Deployment Instructions
Deploy the connector as a custom connector with the Microsoft Power Platform Connectors CLI (paconn):

1. Install the CLI: `pip install paconn`, then sign in with `paconn login`.
2. In this folder, run
   `paconn create --api-def apiDefinition.swagger.json --api-prop apiProperties.json`
   (add `--icon <file>` to upload an icon).
3. Open the custom connector, create a connection with your Grades.com API key and test the operations.

`paconn update` refuses a connector whose apiProperties.json has `stackOwner`; remove that line in a local copy
before you update a private custom connector with the CLI.

More about paconn: https://learn.microsoft.com/connectors/custom-connectors/paconn-cli

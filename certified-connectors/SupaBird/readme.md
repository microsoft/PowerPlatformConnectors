# SupaBird

SupaBird is your social media growth agent. It supports all major social media platforms. This connector lets a flow schedule and manage posts on your connected social accounts, read your drafts, saved ideas, posting slots and analytics, and generate post ideas, from Power Automate, Power Apps and Copilot Studio.

## Publisher: SupaBird

SupaBird, https://supabird.io. Support: farid@supabird.io. Privacy policy: https://supabird.io/privacy. Terms: https://supabird.io/terms.

## Prerequisites

- A SupaBird account (https://x.supabird.io) on a Pro plan or a free trial. Without one every call answers 402 "plan required".
- A SupaBird API key.

## Supported Operations

The connector covers the public SupaBird REST API (https://api.supabird.io/v1/docs): 22 actions. It has no triggers (see Known Issues and Limitations).

### Get account
Returns the SupaBird account behind the API key: name, plan, connected handles and how many social sets it has. Use it to check that the connection works.

### List social sets
Lists your social sets, each with its connected social accounts. A social set is one brand or persona with its own accounts on X, LinkedIn, Threads, Bluesky, Instagram and TikTok.

### List connected socials
Lists the social accounts connected to your SupaBird account, grouped by social set, with whether each can post and whether it needs to be reconnected.

### Schedule a post
Schedules a post to your connected social accounts, or posts now or in your next free posting slot. Send text or a thread, and exactly one of Scheduled at, Post now or Next slot. When the account has several social sets, choose one.

### List scheduled posts
Lists your scheduled posts, newest first, with their scheduled time and networks. Returns up to 100 per page; use the cursor to get the next page.

### List published posts
Lists posts SupaBird published for you, newest first, with their public URL on each network. Returns up to 100 per page; use the cursor to get the next page.

### Get a post
Returns one post with its status, its time and its public URL on every network it posts to.

### Unschedule a post
Cancels a scheduled post on X and on every other network. A post that has not gone out moves to Drafts. A scheduled repost is cancelled instead.

### Save a draft
Saves a post to Drafts without scheduling it, like Save as draft in the SupaBird composer. Send text or a thread.

### List drafts
Lists your drafts, newest first, with whether each one can be scheduled. Returns up to 50 per page; use the cursor to get the next page.

### Schedule a draft
Schedules a draft or saved post as it is, with its text, thread, media and social set. It leaves Drafts and keeps its id. Send exactly one of Scheduled at, Post now or Next slot.

### List saved posts
Lists the ideas and posts you saved in SupaBird, newest first, optionally only those from one source such as Ideas Lab. Returns up to 50 per page.

### Generate post ideas
Starts a background job that writes post ideas in your voice or in the style of creators you pick, and saves them to Saved posts. It returns a job id; use Get a job to read the ideas.

### Get a job
Returns the status and result of a background job: ideas from Generate post ideas, or a call that answered with a job id because it took longer than about 20 seconds. Jobs are kept for 1 hour.

### Create a media upload
Creates an upload link for images or videos to attach to a post. Upload the files to the returned upload URL, then pass the upload id in the Media IDs of a post or draft. Upload links expire after 2 hours.

### Get a media upload
Returns the status of a media upload and, once it is ready, the files it holds.

### Get daily report
Returns the daily performance report for X, LinkedIn and TikTok: for one day. The report can take a while; if it answers with a job id, use Get a job.

### Get analytics overview
Returns the analytics overview for X, LinkedIn and TikTok: what works and what to improve, with examples. It can take a while; if it answers with a job id, use Get a job.

### List posting slots
Returns your weekly posting calendar and which slots are free, filled or past on the days you ask for.

### Add a posting slot
Adds a weekly posting slot: a weekday and a time your posts can go out.

### Update a posting slot
Moves a weekly slot to a new time, for every week or for one date, or changes its label.

### Remove a posting slot
Removes a weekly posting slot. Posts already scheduled at that time stay scheduled.

## Obtaining Credentials

Sign in to SupaBird at https://x.supabird.io, open Profile, then API & Apps, and create an API key. The key starts with `sb_live_` and is shown once. Paste it into the connection as "SupaBird API key". It is sent in the `X-API-Key` header. Revoking the key in SupaBird stops the connection on the next call.

## Getting Started

1. Create a connection with your API key.
2. Run "Get account" to check that it works: it returns your name, plan and connected handles.
3. Use "Schedule a post" with Text and a Scheduled at time. When your account has several social sets, pick one in Social set.

## Known Issues and Limitations

- No triggers. The SupaBird API has no webhooks and its list calls have no "since" filter, so a Power Automate polling trigger could not tell new items from old ones. Use a Recurrence trigger with "List published posts" or "List scheduled posts" instead.
- Rate limits: 60 requests a minute and 20 writes a minute per API key. Over the limit the API answers 429 with a Retry-After header.
- "Schedule a post" has no idempotency key: retrying a failed call can create a duplicate post.
- Calls that take more than about 20 seconds (ideas, reports, analytics, some posts) answer with a job id: use "Get a job" until its status is completed. Jobs are kept for 1 hour.
- "Schedule a post" takes one social set at a time. The API also accepts a list of sets; this connector does not offer that.
- Media upload is two steps: "Create a media upload" returns an upload URL; send the files to it with multipart/form-data (field `images`), for example with the HTTP action, then pass the upload id in Media IDs. Videos use a flow that is not described in the API specification, so use Media URLs for images.
- Posting is paid from your SupaBird credit wallet, as in the SupaBird app.

## Frequently Asked Questions

### Which networks can it post to?
The ones connected in your SupaBird account: X, LinkedIn, Threads, Bluesky, Instagram and TikTok. TikTok posts need the TikTok settings (privacy and music usage consent).

### Does it post immediately?
Only if you set Post now. Scheduled at and Next slot schedule the post instead.

## Deployment Instructions

1. Download this folder.
2. In Power Automate, Power Apps or Copilot Studio, go to Custom connectors, New custom connector, Import an OpenAPI file, and choose `apiDefinition.swagger.json`.
3. On the Security tab choose API Key, parameter label "SupaBird API key", parameter name `X-API-Key`, location Header.
4. Create the connector, then create a connection with your SupaBird API key.

# GetMattered

GetMattered is an AI job agent. It finds jobs that fit a candidate and ranks them by fit, scores and tailors resumes, writes cover letters, and applies on the employer's own hiring system. An application counts as sent only when the employer confirms it, with a linked receipt or a confirmation screenshot.

## Publisher: GetMattered

## Prerequisites

You need a GetMattered account and a developer API key. Calls that run AI work or send an application spend tokens from the account's API balance. Reads, approvals and cancellations are free. Prices are on https://getmattered.com/docs/pricing.

## Supported Operations

### Get API balance
Reads the API tokens the account can spend now. API calls spend this balance, never the GetMattered app plan.

### Get candidate profile
Reads the candidate's name, contact details, location, work authorization and links. GetMattered fills application forms with these facts.

### List job matches
Lists the jobs GetMattered matched for the candidate, best fit first.

### Search jobs
Searches all jobs by title and place, with filters for pay, remote work, visa sponsorship and posting age. It returns at most 10 jobs that GetMattered can apply to now. Leave the title and place empty to search the candidate's saved preferences.

### Get job
Reads one of the candidate's matches in full: description, pay, fit, and whether GetMattered can apply to it.

### Score resume for ATS
Scores resume text for ATS compatibility. Send a job posting too, and the score is against that posting.

### Write cover letter
Writes a first-person cover letter for a job posting from the resume.

### Apply to job posting
Applies to one job posting for the account that owns the key. It needs a key made with the apply scope. GetMattered resolves the link to the employer's posting, prepares the application and sends it, or holds it for approval. The call answers at once. Read the outcome with Get application.

### List applications
Lists the account's applications, newest first, with their state.

### Get application
Reads one application, its state and the employer's confirmation when there is one.

### Approve held application
Sends an application that is held for review. It needs a key made with the apply scope.

### Cancel application
Cancels an application before GetMattered starts sending it. It needs a key made with the apply scope.

## Obtaining Credentials

1. Sign in at https://getmattered.com.
2. Open https://getmattered.com/dashboard/developers.
3. Choose Create key and give it a name. Give it the apply scope if flows should send applications. Copy the key. GetMattered shows it once.
4. Paste the key, which starts with `gm_live_`, into the API key field when you create the connection. The connector sends it as `Authorization: Bearer <key>`.

Keep the key on the server side. Anyone with the key can spend the account's API balance.

## Getting Started

A simple flow: run List job matches on a schedule, then Apply to job posting for each match you want, with the mode set to review. Each application waits in GetMattered until someone approves it there, or until a flow calls Approve held application.

The full API reference is at https://getmattered.com/docs.

## Known Issues and Limitations

- A key may make 60 calls a minute, and an account 120 calls a minute across all its keys.
- Apply to job posting answers with status 202 while the application is still being prepared. Poll Get application for the final state.
- GetMattered applies only on the hiring systems it supports. A posting on another system ends without being sent, and the answer says why.
- An application started by the API needs 40,000 API tokens in the balance to start.
- This connector does not cover the API's candidate and webhook calls yet. The optional Candidate ID field is for platform keys only.

## Frequently Asked Questions

### Does this connector use my GetMattered plan?
No. API calls spend the API balance. The app plan is separate.

### Where do I see what an application sent?
The GetMattered tracker keeps the employer's confirmation for every sent application.

## Deployment Instructions

Run these commands with the [Power Platform Connectors CLI](https://learn.microsoft.com/connectors/custom-connectors/paconn-cli) from this folder:

```
paconn login
paconn create --api-def apiDefinition.swagger.json --api-prop apiProperties.json --icon icon.png
```

Then create a connection with your API key and test Get API balance.

# Automatio
Automatio is an AI agent for research, coding and repeated work on the web. With this connector a flow or an agent can search the web, read a page as text and capture a page as a picture. It can also give the Automatio agent a task in plain words and use the answer in later steps.

## Publisher: Automatio OÜ

## Prerequisites
An Automatio account and an API key. An account is free to start: it comes with 1,000 credits and needs no card. Every call is paid in credits. [Paid plans](https://automatio.ai/pricing) start at $18 a month.

## Supported Operations
### Search the web
Returns the title, address and a short preview of the pages that match a search. You can ask for results of one country, one language or one place. Costs 1 credit.

### Read a web page
Returns the main text of a public web page as Markdown, with its title and length. Costs 1 credit.

### Capture a web page
Takes a picture of a public web page, of the visible part or of the whole page, on a desktop, tablet or mobile screen. Returns a link to the picture and the time when the link stops working. Costs 2 credits.

### Start an agent task
Gives the agent a goal in plain words. The agent searches the web, reads pages and writes the result. The action answers at once with a task ID and does not wait for the result. What a task costs depends on the work and on the model. The key has a limit for it.

### Get an agent task
Returns the status of a task, the credits spent and, once the task has ended, the answer.

### Cancel an agent task
Stops a task that is running. What the agent did so far is kept and its credits are charged.

## Obtaining Credentials
1. Create an account at [automatio.ai](https://automatio.ai).
2. Open [Integrations, API Keys](https://automatio.ai/integrations?tab=api-keys) and create a key.
3. Allow the tools `web_search`, `web_read_url` and `web_screenshot`. For the task actions, also turn on **Agent runs** and set how many credits one task may spend.
4. Copy the key. It starts with `aut_`.
5. When you create a connection, paste the key into **API key**. The connector sends it as `Authorization: Bearer <key>`.

## Getting Started
To read a page, add **Read a web page**, put the address in **Address** and use **Text** in a later step.

To run a task:
1. Add **Start an agent task**. Write the goal, and set **Request ID** to the expression `guid()`.
2. Add a **Do until** loop that ends when **Status** is not `running`. Inside it, add a **Delay** of 15 seconds and then **Get an agent task** with the **Task ID** of the first step.
3. Use **Answer** after the loop.

## Known Issues and Limitations
- Only public web pages can be read and captured. A page behind a sign-in cannot.
- A task can take several minutes. **Start an agent task** does not wait for it, so read the answer with **Get an agent task**.
- **Request ID** must be new for every task. The same value again returns the same task and starts no second one.
- A task with the status `awaiting_input` has a question or needs an approval. It is answered in Automatio, not in the flow.
- When **Stopped early** has a value, the answer is not complete. The value says why, for example `credit_limit`.
- If a task used the Google data of the key's owner, **Answer** is empty and **Answer withheld** says `google_data`. The owner reads the answer in Automatio.
- A key can make a limited number of requests a minute. Error 429 means that a limit of the key was reached.

## Frequently Asked Questions
### Can the key be limited?
Yes. For each key you choose the tools, whether it may run tasks, and how many credits it may spend.

### Where do I see what a call cost?
Search, read and capture return **Credits charged**. A task returns **Credits spent**.

### Where do I get help?
Read the [API documentation](https://automatio.ai/api-docs) or write to support@automatio.ai.

## Deployment Instructions
Run the following command with the [Power Platform Connectors CLI](https://learn.microsoft.com/connectors/custom-connectors/paconn-cli) and follow the prompts:

```sh
paconn create --api-def apiDefinition.swagger.json --api-prop apiProperties.json --icon icon.png
```

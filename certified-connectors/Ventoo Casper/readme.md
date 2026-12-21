# Ventoo Casper

Casper runs AI agents for organizations: people and other systems give an
agent work in a conversation, and the agent answers with the models and
permissions its organization gave it. This connector lets a flow ask a
Casper agent, wait for its answer and continue the conversation.

## Publisher: Ventoo

## Prerequisites

- An organization in Casper at [app.ventoo.ai](https://app.ventoo.ai),
  with an agent that has a published version.
- A service account in that organization with an API key, which the agent
  lets use it (below).
- A plan that includes premium connectors.

## Supported Operations

### Ask an agent

Starts a conversation with an agent, sends it a message and waits for the
agent's answer. The output is the reply: its status, `completed` or
`failed`, and the answer, whose text is in Answer text. Conversation ID,
under Answer, continues the conversation.

### Send a message

Sends a message into a conversation and waits for the agent's answer, with
the same output as Ask an agent.

### Get a reply

Returns what became of a message that woke the agent, with the agent's
answer once it has finished. Ask an agent and Send a message call it
themselves while they wait.

### Get a conversation

Returns a conversation, with the link to its page in Casper.

### List agents

Lists the agents that the connection's service account may use. The Agent
field of Ask an agent offers them.

## Obtaining Credentials

The connection takes the API key of a Casper service account:

1. In Casper, an administrator opens Settings, then Service accounts, and
   creates one with New service account.
2. On its page, under API keys, Create API key shows the key once. Copy
   it.
3. The service account may use only the agents shared with it: open the
   agent, choose Manage access, add the service account and give it Can
   use.
4. When you create the connection, paste the key alone. The connector
   adds the `Bearer` prefix itself.

Deactivating the service account or revoking the key ends the
connection's access at once.

## Getting Started

1. Create a flow with a manual trigger.
2. Add Ask an agent, choose the agent, and add one Content part with your
   question as its Text.
3. Use Answer text from its output in the next step, for example in an
   email.
4. To ask a follow-up, add Send a message with the Conversation ID from
   Ask an agent's answer.

Set an Idempotency key, such as a case number, where a flow may run twice
for the same work: a repeated request then returns the first one's
conversation instead of starting another.

## Known Issues and Limitations

- Answers are written by AI models and can be wrong. Check an answer
  before a flow acts on it where a mistake would matter.
- An agent in Copilot Studio that calls Ask an agent directly as a tool
  doesn't wait for the answer: it receives the new conversation instead
  of the reply. Use the action inside an agent flow, which waits.
- In a conversation that people take part in, a message wakes the agent
  only when Mentions names the agent's ID. Otherwise Send a message
  stores it and ends without a reply.
- Messages carry text only, not files or images.
- An agent whose output format is `json` answers with JSON in Answer
  text; Parse JSON reads it.

## Deployment Instructions

Create the connector as a custom connector with the Power Platform CLI,
from this folder:

```bash
pac connector create \
  --api-definition-file apiDefinition.swagger.json \
  --api-properties-file apiProperties.json \
  --script-file script.csx \
  --icon-file icon.png
```

Add `--solution-unique-name <solution>` to create it inside a solution.
Then, in the connector's editor under Code, check that the code runs on
GetReply: the CLI may leave that setting out. Wait a few minutes before
the first connection: a new connector takes a moment to be ready.

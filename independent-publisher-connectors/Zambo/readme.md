# Zambo

Zambo is the verifiable work layer for AI, built by Brennan Zambo. Every job run through Zambo's 154 tools returns an AER-1 receipt: the saved record of which tool ran, what it was given, what it returned, and when. AER-1 is an open IETF draft standard for agent execution receipts (draft-zambo-aer1-26), worked with by 50+ implementers, with a public conformance corpus of 144 test vectors and 147 checks.

This connector brings the two receipt operations a flow needs most into Power Automate, Power Apps, Logic Apps, and Copilot Studio: fetch a receipt, and verify one. Verification rechecks the saved record behind the receipt and reports whether it still matches what was issued, which is the proof a freelancer or agency hands a client when the client asks whether the AI work they paid for is the work that was actually delivered, unchanged.

## Publisher

Brennan Zambo (independent publisher)

## Prerequisites

None. Both operations are public and free. No account, no API key, and no Zambo purchase is required to fetch or verify a receipt.

## Supported Operations

### Verify a receipt

Rechecks the saved record behind an AER-1 receipt by receipt ID and returns the verification result, including the record that was rechecked.

### Get a receipt

Returns the full AER-1 receipt record for a Zambo job by receipt ID: which tool ran, what it was given, what it returned, and when it ran.

## Obtaining Credentials

No credentials are used by this connector. Receipt verification is always free at https://zambo.dev/verify as well.

## Known Issues and Limitations

- The connector covers receipt reading and verification only. Running new work through Zambo happens through the Zambo MCP endpoint at https://zambo.dev/mcp (free 72-hour trial, then Day Pass $0.99 for 24 hours, Zambo Pass $29 for 30 days, or Lifetime $250).
- A receipt proves the saved result was not changed after it was issued. It does not, by itself, prove the result was correct.

## Deployment Instructions

Add the connector from the Power Platform connector gallery and use the two actions in any flow. No connection sign-in is required.

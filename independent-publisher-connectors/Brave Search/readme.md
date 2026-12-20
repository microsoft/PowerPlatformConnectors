# Brave Search
Brave Search allows you to query Brave and get back search results from the web.

## Publisher: Troy Taylor, Hitachi Solutions

## Prerequisites
You will need to register for an account with [Brave Search](https://api.search.brave.com/register).

## Obtaining Credentials
Once logged in to your dashboard, open the API Keys section and create new API keys. Please note that you will need different API keys for each subscription.

## Supported Operations
### Search web
Retrieve the results of a general web query.
### Search web for images
Retrieve the results of an image web query.
### Search web for videos
Retrieve the results of a video web query.
### Search web for news
Retrieve the results of a news web query.
### Search web for suggestions
Retrieve the results of a suggestions web query.
### Search web for spellcheck query
Retrieve the results of a spellchecked web query.

## Known Issues and Limitations
For the Search web action, UI Language (`ui_lang`) takes a Brave market code in the format `<language_code>-<country_code>` (for example, `en-US` or `ja-JP`). Search Language (`search_lang`) takes a language code (for example, `en` or `ja`), and Country (`country`) takes a country code (for example, `US` or `JP`).

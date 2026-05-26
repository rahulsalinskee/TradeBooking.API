## Problem Statement

You have been asked to automatically book trades that have been done on the company’s behalf by a broker. As the first step in the Trade Booking process you need to extract the appropriate information from the trade recap files that have been provided, and map to the Trade Booking System Trade object so that these can be submitted the Trade Booking API for entering into a downstream system.

For the purpose of this exercise we are looking for you to process the attached CSV files using a dotnet app and generate a JSON file which could be uploaded to the Trade Booking API’s /trade POST endpoint.

## Trade Booking API specification

/trades/:tradeId GET endpoint - returns a TradeResponse object for a given tradeId

/trade POST endpoint - accepts JSON payload containing TradeRequest object

/trades POST endpoint - accepts JSON payload containing TradeRequest[]

**TradeRequest**

```json
{
	ExternalTradeId // External Trade Id reference
	TradeDate // Date that the trade was executed
	ExecutionTime // DateTime
	Product // Product Name
	CommodityType // Type of Product Traded
	Period // Tenor traded
	Counterparty // Counterparty facing other side of the deal or Exchange venue
	Clearing Account // Account Number (optional)
	Price // Price that the trade was done at
	Quantity // Amount of Instrument traded
	Trader // Trader Name (optional)
	Memo //Additional Info (optional)
}
```

## Submission

Please ensure you’ve committed all of your changes to this repo, including the JSON to be sent to the Trade Booking API, and created a Pull Request (Gitlab’s terminology for a Pull Request) before replying to the original Technical Assessment email to let us know that you have completed the assessment.

- If you were to add new functionality to the Trade Booking API, what suggestions do you have to improve the API?
- Having completed the assessment, what enhancements would you look to make in the future?
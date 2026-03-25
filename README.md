# TipCalculator

An ASP.NET Web API tip calculator with a built-in frontend.

## Features

- **API Endpoint:** `POST /api/tip/calculate` — calculates tip, total, and per-person amount
- **Frontend:** Clean, responsive HTML/CSS/JS UI at the root URL
- **Swagger:** Interactive API docs at `/swagger` (dev mode)
- **Validation:** Input validation with descriptive error messages

## Getting Started

```bash
cd TipCalculator
dotnet run
```

Open http://localhost:5062 in your browser.

## API Usage

```bash
curl -X POST http://localhost:5062/api/tip/calculate \
  -H "Content-Type: application/json" \
  -d '{"billAmount": 85.50, "tipPercentage": 18, "numberOfPeople": 3}'
```

Response:
```json
{
  "billAmount": 85.50,
  "tipPercentage": 18,
  "tipAmount": 15.39,
  "totalAmount": 100.89,
  "perPersonAmount": 33.63
}
```

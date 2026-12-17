---
paths:
  - "apps/api/src/PizzaStore.Api/Chat/**"
  - "apps/api/src/PizzaStore.Api/Endpoints/ChatEndpoints.cs"
  - "apps/api/src/PizzaStore.Api/Program.cs"
  - "apps/api/src/PizzaStore.Api/appsettings*.json"
---

# Chat LLM provider

- Model: `gemini-3.5-flash-lite` (Google Gemini), set in `Gemini:Model` in `appsettings.json`. Do not change it without asking.
- **Free tier only, always.** Never use a paid model, a paid-only feature (for example Google Search grounding), or a setup step that enables billing. Before suggesting another model, check that https://aistudio.google.com/docs/pricing lists its input and output as "Free of charge" under Standard.
- If a rate limit is hit, wait or reduce calls. Never suggest upgrading to a paid tier.
- Google may use free-tier prompts and replies to improve its products, so use made-up names and addresses, never real customer data.
- Do not add the Anthropic SDK: its API has no free tier. The design spec in `docs/superpowers/` predates this and still says Claude.
- Depend on `IChatClient` (`Microsoft.Extensions.AI`). `Program.cs` is the only place that may reference `Google.GenAI`, so the provider stays swappable.
- The API key lives in user secrets (`Gemini:ApiKey`), never in `appsettings*.json`.
- Free-tier rate limits are low. Automated tests must use a fake `IChatClient`, never the real API.

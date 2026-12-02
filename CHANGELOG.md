# Changelog

All notable changes to this package are listed here. It follows [Semantic Versioning](https://semver.org/).

## 0.3.0 (2 December 2026)

### Added

- Add test funds to your Test balance (`POST /balance/test-funds`): `Balance.AddTestFundsAsync()`.

## 0.2.0 (29 November 2026)

### Added

- `Offers.GetAsync(offerId)`: reads one Offer (`GET /offers/{offer_id}`), with the same fields as an item of `Offers.ListAsync`. An Offer of another account or of the other mode raises `NotFoundException`.
- Offer analytics (`Offers.GetAnalyticsAsync`) now include `TimeZone`, `ByDay` (views and clicks for each day) and `Demographics` (views and clicks by age group and gender, with groups of fewer than 5 hidden). `AudienceGroup.Count` is an `int?`: `null` when the group is hidden. Existing fields are unchanged.

### Changed

- `Offer` now derives from `AgilisResponse`, so the result of `Offers.GetAsync` carries `HttpResponse`. List items are unchanged.
- README: the same layout as the other Agilis SDKs, with links to the developer hub, the SDKs page and the MCP server.
- Live-mode wording: a Live Offer or Event is paid from the balance of the person who owns the API key; the organisation balance is the total of everyone's balances.
- NuGet metadata: the project URL is the SDKs page, and the description and tags are updated.

## 0.1.0 (22 November 2026)

- First release: `AgilisClient` with every operation of the Agilis Advertising REST API (categories, interests, Offers, Events, webhook endpoints and webhook events), for `netstandard2.0` and `net8.0`.
- Typed parameters and responses, with unknown fields kept in `ExtensionData`.
- Automatic `Idempotency-Key` on Offer creation and Event publishing, kept across retries.
- Retries with `Retry-After` and exponential backoff.
- Cursor pagination with `IAsyncEnumerable` (`ListAutoPagingAsync`).
- Webhook signature verification (`Webhooks.ConstructEvent`).
- C# and Visual Basic examples.

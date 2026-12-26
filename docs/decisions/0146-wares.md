# 0146: Wares: buying and selling with coins

Status: accepted; the prices are proposed, the owner's to judge. Date: 24 December 2026.

## Decision

Whoever trades has a shelf for as long as they stay (`TavernShelf`), drawn from what is theirs (`TavernWares.cs`). They buy whatever is worth anything (`ItemKind.Worth`), and for the one thing they are after just then they pay double. Everything is paid in coins, an item like any other.

The window has their shelf on one side and the player's bag on the other (`Layout.For(… forWide)`), as wide as the screen lets it be without covering the player. A buying or selling is an order (`Order.Buy`, `Order.Sell`), shown by the preview as a making is (0036).

## Consequences

`TavernYouTests.TradingWithThem` plays it. Nothing sold there can be sold back for more, not even to one who pays double: the table refuses to load otherwise (`TavernWares`).

# Lower-level choices and prices · Decisions v1

[Guide index](README.md) · LilThink 1.1.0 · Windows x64 Mono / IL2CPP

For new integrations start with [Decision sessions](DECISION-SESSION.md). Use this guide when an existing game manages its own LilThinkWorld and price tickets. Decisions v1 is the lower-level API introduced with 0.18 and included in this SDK. No separate package is required.

## Compare choices

The two snippets on this page are C# method bodies. Include `using BitTrace.LilThink;` at the top of the file.

Use a named LilThink activity with two to four fixed labels. Pass a LilThinkOption for each known offer with benefit and service in -10000..10000, risk in 0..10000 and an allowed flag. Declare integer weights in 0..255. Score equals weighted benefit plus service, minus risk, plus the memory weight times personal strength for the favorite. ChooseWeighted excludes blocked options and ranks the rest. Only the leaders reach the final choice. Available shows that shortlist. Keep the full [host menu and scores](WEIGHTED-CHOICES.md) when explaining a decision. Report the actual result once with Complete or cancel if no lesson was possible. Pass one to four distinct options. An all-blocked menu returns a skipped decision. An empty input array is invalid.

~~~csharp
using var routes = new LilThinkSetup("routes", seed:903).Actor("Sam").Activity("Buyer","Mill","Fair").Open();
var actor = routes["Sam"];
var trip = actor.ChooseWeighted("Buyer", new LilThinkWeights(5,0,0,2), out string why,
    new LilThinkOption("Mill",2), new LilThinkOption("Fair",3));
if (!trip.Skipped) trip.Complete(true); // Simulated successful arrival
~~~

## Let a trader set a price

~~~csharp
using var market = new LilThinkSetup("market-v1", seed:903)
    .Actor("Mara").Activity("Bread","P1","P2","P3","P4").Open();
var trader = market["Mara"];
var offer = LilThinkPrice.Post(trader,"Bread",TradeStyle.Cautious,QuoteSide.Sell,12,20);
int posted = offer.price;
// After five eligible customers, three bought.
offer.Close(trader.Pending("Bread"),5,3);
var tomorrow = LilThinkPrice.Post(trader,"Bread",TradeStyle.Cautious,QuoteSide.Sell,8,20,offer);
~~~

Use one stable activity per contract and one trader ID per person. Supply available stock, a desired level and a four-bit mask of allowed price tiers. Tier one is the low bit. Use a nonempty subset of 1..4. A host may map one tier to one coin per unit or lot. Skip posting when trading is impossible. For each held price, pass real opportunities and fills, 0..1000000. Exclude shortages and other interruptions. Close with zero opportunities when overridden or interrupted. No feedback is provided in that case. Orders are not reservations.

Enterprising meets its goal when fills × value × 4 is at least opportunities × 5. Value is the ask on a sale or five minus the bid on a purchase. Generous requires at least 85% of eligible offers to fill. Cautious requires 60%. At ordinary stock their initial asks are 3, 1 and 2. Bids are 2, 3 and 2. Stock below half the target raises the starting tier by one. Stock above twice the target lowers it by one. Tiers stay between one and four. Personal preference and previous success can retain a tier. An unmet goal favors a one-tier concession, up for bids and down for asks. The allowed mask always wins. The withoutMemory field holds the same quote using only current style, stock and permissions. It is a decision comparison, not a simulated alternate economy.

Serialize the LilThinkPrice records, style, offer counts, binding and matching LilThinkWorld.Save bytes together at the same tick. After Restore reacquire Pending and call Validate on each open record. Use the original ticket to Close once. Keep the prior closed record for the next Post by that actor and activity. Restore only trusted local saves. Single simulation thread. The game owns inventory, customer demand, trading hours, contracts, movement and payment. These styles are authored profiles with adaptive memory. No economic calibration or optimality is implied.

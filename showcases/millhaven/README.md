# Millhaven · Why keep bread cheap?

[Home](../../README.md) · [Get the Windows player](../../docs/DOWNLOADS.md) · [Try Alderwick](../alderwick/README.md)

Bram has flour. Cora needs it. Neither will accept the other's price. Advance two mornings to see what happens to the village's bread supply.

**Millhaven Persistence 0.12.1** · Windows x64 · Earlier self-contained LilThink 1.0.0 build

After extracting the ZIP, open **START HERE.txt** beside the game for [Windows launch help](../../docs/DOWNLOADS.md#windows-first-launch). Open **PLAY.txt** for a walkthrough.

This standalone Unity game includes LilThink. Get the free [player license](../../docs/legal/Players.md) to play. Developers can [try the decision API without Unity](../../docs/STANDALONE.md).

**The decision to watch** is Cora’s day-five bread price. Open **Shop prices**. Choose **Next dawn** once to see the new flour prices, then choose **Next dawn** again and select **Bread**. Compare **Now 1p** with **Fresh 2p**. Cora already knows how to bake. What changes is the price she asks after yesterday’s sales. The game defines the four price tiers and determines who can buy.

## Try it

[Verify the unsigned Windows ZIP and check first-launch guidance](../../docs/DOWNLOADS.md#windows-first-launch) before opening the game.

Extract the complete ZIP into its own writable folder. Open `Millhaven.exe`. Start with **Shop prices** and leave weather, roads and styles alone for the first run.

| Morning | What to do | What to look for |
| --- | --- | --- |
| Day 3 | Compare **Sell flour** and **Buy flour** | Bram asks 4p for eight sacks. Cora will pay at most 3p. No deal. |
| Day 4 | Click **Next dawn**, then **Sell flour** | Yesterday's ten offers failed. Bram now asks 3p. Cora will pay 4p. A trade is possible. |
| Day 5 | Click **Next dawn**, then **Bread** | Nine paid deliveries produced 64 loaves. Yesterday Cora sold to 56 of 56 eligible visitors at 1p. Today she keeps 1p. |

![Bram's failed offers and the new agreement on day four](../../assets/millhaven-flour.png)

## Read the comparison

**Now** is the owner's price. **Fresh** calculates a comparison using the same inputs without sales experience. It leaves the existing memory intact. Cora's 2p versus 1p is a comparison at one moment. The village has only one actual trading history. **Filled** starts over at dawn, so 0/0 means no eligible offer yet. Look under **Yesterday** for the completed period.

![Cora's bread price with and without memory on day five](../../assets/millhaven.png)

**Try a change.** Save, then choose **Close road** and advance a day. Inspect **Deliveries**, stock and eligible offers. Relaunch, **Load** the same morning and advance without the closure. Compare results, including any ties. This changes the world and can affect several inputs. Use Fresh versus Now to isolate the quote's memory effect. The local slot is `MillhavenPersistence.save`. Keep older slots with their original player.

**For developers.** This player uses an earlier runtime build. Leave its files together and use the [current SDK](../../docs/DOWNLOADS.md) for your own projects. The game supplies its own world fields and checks that orders, shopkeepers and balances agree before accepting a load. LilThink restores the decision session with the declared data. [Run the smaller C# example](../../docs/DECISION-SAVE.md) to see where the two meet.

## Take it into your game

Five traders manage eight price contracts in a village of 120. The game supplies owners, stock, styles and eligible visits. LilThink posts prices and retains outcomes for each owner. The game handles production, transport, payment and consumption.

Use [a decision session](../../docs/DECISION-SESSION.md). Call `Post` for a new period. Call `Record(true)` for a sale and `Record(false)` for a genuine refusal. Skip stockouts. If the player overrides a quote, suspend the period. Save the session alongside the matching world. Try the [small checkpoint example](../../examples/README.md) before connecting your economy.

[Give a second baker the same rules](../../docs/TWO-BAKERS.md) and see what happens when the two sellers get different results. This standalone exercise uses a smaller, separate scenario.


[Showcase player license](../../docs/legal/Players.md)

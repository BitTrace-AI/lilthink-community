# Where LilThink fits in a game

[Start here](GETTING_STARTED.md) · [Standalone C#](STANDALONE.md) · [Unity](UNITY.md) · [API reference](REFERENCE.md)

A baker has five opportunities to sell bread. One customer turns away and the player saves. On reload the game still owes the baker four results. That is the integration problem LilThink solves. Your game models the customers and decides whether a sale was possible. LilThink keeps the baker’s history, tracks the unfinished offer and uses the completed period to quote the next price.

## Start with a decision you can test

| Point in the game | Your host | LilThink |
| --- | --- | --- |
| Start a session | Assign stable actor IDs, action labels, legal limits and a clock. | Create a session with the supplied plan. |
| A character needs a choice | Build the allowed options from stock, access, costs and current conditions. | Select an eligible option or post a price according to the configured policy and personal state. |
| Time passes | Execute the action. Animate, simulate or defer it. | Retain the pending decision until resolved. |
| The result is known | Report an actual outcome once. Exclude impossible purchases. Cancel an interrupted attempt when it teaches nothing. | Update personal preference or accumulate the sales period. |
| Save or reload | Specify fields and schema, store the record safely and restore the matching world. | Check the plan and restore the tick, declared fields, memory and pending work together. |

Use the [two-process bakery](DECISION-SAVE.md) as the first test. Preserve the tick, IDs, field schema and plan. Reacquire the saved offer. Complete the remaining four refusals and check for **0/5 sold, 1p now, 2p fresh**. Restore a clean backup after a failed load. Then run [two bakers](TWO-BAKERS.md) to see different choices with the same rules.

For a non-price decision, [Route.cs](../examples/Route.cs) demonstrates an attractive route that is physically unavailable. Your game sets the clearance test. LilThink ranks the permitted routes. Keep mandatory rules in the host regardless of a character’s prior experience.

## Choose your host

| Host | Tested configuration | First step |
| --- | --- | --- |
| Windows x64 standalone C# 8, .NET Framework 4.8 | Tested without installing Unity into the project or loading its runtime | [Run Shop in two processes](STANDALONE.md) |
| Windows x64 Unity 6.3 LTS, Mono | Tested with 6000.3.31f1 | [Import Two Markets](UNITY.md) |
| Windows x64 Unity 6.3 LTS, IL2CPP | Tested with 6000.3.31f1 | [Build and check a player](IL2CPP.md) |
| Windows and glibc Linux x64 | 1.2.0 with .NET 10 and Godot 4.8 .NET, including the Linux server | [Run Mara's Bakery](portable/README.md) |
| Unreal, other engines or other operating systems | Unqualified | Check runtime compatibility in isolation before planning a port. No supported integration is supplied. |

The supported contract is C#. Standalone hosts reference `BitTrace.LilThink.dll` and deploy the four matching x64 libraries beside their executable. The Unity package adds an editor check and samples. Its archive format also carries the standalone files. Use the C# API on one simulation thread. The native exports are implementation details. No public C++ ABI, engine scene, physics system, pathfinder, model download or remote inference is required for the standalone example.

## What the examples prove

[Millhaven](../showcases/millhaven/README.md) shows the price decision with and without personal sales history. [Alderwick](../showcases/alderwick/README.md) shows trust and feedback in a local incident involving 32 participants in a city with 100,000 persistent residents. The city renders a subset. Neither scenario predicts your frame rate. If your rule always gives the same answer regardless of history, an ordinary game rule may be enough.

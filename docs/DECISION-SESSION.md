# Connect a decision to your game loop

For game data and decisions in one checkpoint, start with [SaveGame](DECISION-SAVE.md).

[Guide index](README.md) · [C# signatures](REFERENCE.md) · [Trace a weighted choice](WEIGHTED-CHOICES.md)

Use one `LilThinkDecisionSession` for decisions that share a timeline. Keep it alive across frames. The session manages pending trips, preferences, posted prices and feedback. The game still owns the clock, movement, stock, payments and whether a transaction was possible.

| Event | Call | Next responsibility |
| --- | --- | --- |
| Start a new timeline | `plan.Open()` | Keep the session on one simulation thread. |
| Start an errand | `Choose` | Handle `Skipped` or execute the chosen action. |
| Finish the errand | `Complete(success)` or `Cancel()` | Resolve exactly once. Use cancellation if the action produced no evidence. |
| Open a trading period | `Post` | Show the price only when `Active`. The next posting closes this period. |
| Customer gets a real offer | `Record` | Report whether the offer was filled. Exclude stockouts and closed counters. |
| Save during play | `Save(tick)` | Store bytes with the matching host state. Keep playing if desired. |
| Load | `plan.Resume(bytes, tick)` | Validate the game state, recover pending work and use the new session. |

## One trip and one open price

This example simulates a save after one customer visit and before the cart arrives. It uses a new session in the same process. [Shop](STANDALONE.md) runs a two-process check.

Save as `Checkpoint.cs` in the Shop working directory. Keep the C# class outside Unity’s Assets folder when using this console entry point.

~~~csharp
using System;
using System.IO;
using BitTrace.LilThink;

static class Checkpoint
{
    static void Main()
    {
        var plan = new DecisionSetup("Bakery", seed: 903)
            .Actor("Sam").Actor("Mara", TradeStyle.Cautious)
            .Weighted("Buyer", new LilThinkWeights(5, 0, 0, 2), "Mill", "Fair")
            .Price("Bread", QuoteSide.Sell);

        const long tick = 17;
        string destination;
        byte[] bytes;
        using (var live = plan.Open())
        {
            var bread = live.Post("Bread", 1, "Mara", stock: 20, target: 20);
            bread.Record(false);
            var trip = live.Choose("Sam", "Buyer", out var why,
                new LilThinkOption("Mill", 2), new LilThinkOption("Fair", 3));
            if (trip.Skipped) return;
            destination = trip.Choice;  // host state
            Console.WriteLine($"Depart {destination} | {why}");
            bytes = live.Save(tick);
        }

        using var loaded = plan.Resume(bytes, tick);
        var pending = loaded.Pending("Sam", "Buyer");
        var board = loaded["Bread"];
        if (pending == null || pending.Choice != destination ||
            board.Owner != "Mara" || board.Period != 1 ||
            board.Offers != 1 || board.Fills != 0)
            throw new InvalidDataException("Host and session disagree");

        // Arrival succeeds. Four more eligible customers decline.
        pending.Complete(true);
        board.Record(opportunities: 4, filled: 0);
        var next = loaded.Post("Bread", 2, "Mara", stock: 20, target: 20);
        Console.WriteLine($"Arrived {destination} | last {next.Last.Filled}/{next.Last.Opportunities}");
        Console.WriteLine($"Bread {next.Price}p | fresh {next.Current.WithoutMemory}p");
    }
}
~~~

~~~powershell
& $csc /nologo /langversion:8 /platform:x64 /reference:BitTrace.LilThink.dll Checkpoint.cs
if ($LASTEXITCODE) { throw 'Checkpoint compile failed' }
.\Checkpoint.exe
if ($LASTEXITCODE) { throw 'Checkpoint test failed' }
~~~

Expected result

~~~text
Depart Fair | Higher weighted value
Arrived Fair | last 0/5
Bread 1p | fresh 2p
~~~

## Make the save reliable

- **Before saving** — finish the current simulation step. Store a game schema version, actor IDs, tick, destination, due time, cargo, pending transactions, world state and `Save(tick)` bytes together. Write a temporary file and replace the previous good slot only after the write succeeds. Save separate LilThink systems at the same simulation boundary.
- **On load** — reconstruct the original plan with the same ID, seed, actor order, initial styles, activity order, option order, weights and sides. Use the stored tick. Changed live styles are already in the checkpoint. Keep the current game alive while validating the candidate.
- **Before swapping** — check that every expected trip exists and matches the destination and actor. Check for unexpected pending trips too. Match posting owner, period, counts and remaining work. If anything fails, dispose the candidate and retain the last good game. On success replace both host and session together, then dispose the old session.
- **After loading** — recover the trip with `Pending` and the price with the session indexer. Calling `Choose` again duplicates work. Posting the same period again is invalid. Never reuse handles from another timeline.

A checkpoint tick and a trading period are separate. The tick identifies a specific game state. A period is a strictly increasing number for one contract. Several ticks may belong to one period.

## What counts as a lesson?

A customer declined an available loaf at the posted price? Call `Record(false)`. The customer bought it? Call `Record(true)`. There was no loaf? Omit that visit. If a player overrode the price, use `Suspend()` to exclude the whole period from learning, including prior fills. Post a higher period number to resume. A suspended counter may still display its old price, so check `Active` before trading.

`WithoutMemory` recalculates one quote at the same stock, target, mask and style. It does not simulate the rest of the economy. For policy details see [pricing rules](DECISIONS.md).

## Acceptance test for a new game

Run the same scenario continuously and with a process restart mid-trip. Compare event order, host state and final checkpoint bytes. Repeat with a wrong tick and a damaged checkpoint. Both loads should fail and the good slot should still resume. Use trusted local data. The digest detects corruption and cannot authenticate the sender.

# Why did Nell take the canal?

[Guide index](README.md) · [Decision sessions](DECISION-SESSION.md) · [C# reference](REFERENCE.md)

**For a weighted call, `trip.Available` is the highest-scoring eligible set.** A route can be legal and still disappear from this list. `trip.Explanation` describes the final selection. The host knows why an option was barred.

Nell’s cargo trike is 118 cm wide. The game rules exclude the 117 cm arch. On the first day, Canal beats Orchard. The delivery succeeds. On the second day, Orchard has a better surface, but Nell remembers the canal.

| Route on day two | Host rule | Score without experience | Memory bonus | Total | Reaches final selection? |
| --- | --- | ---: | ---: | ---: | --- |
| Arch | Too narrow | 31 | 0 | 31 | No, barred even though it scores well |
| Canal | Open | 20 | 12 | 32 | Yes |
| Orchard | Open | 23 | 0 | 23 | No, lower score |

`LilThinkDecisions.Score` calculates a value even for a barred option. It does **not** decide eligibility. The weighted call first removes barred options, ranks the rest and asks the character to choose among the leaders. Only a tie can leave multiple options in the final set.

## Run the comparison

Finish [Shop](STANDALONE.md) and stay in its working directory. Save the following as `Route.cs` beside `BitTrace.LilThink.dll`. It uses two separate sessions. One remembers the first delivery. The other sees the same day-two options for the first time.

~~~csharp
using System;
using BitTrace.LilThink;

static class Route
{
    static void Dispatch(LilThinkDecisionSession game, int gateCm, bool improved)
    {
        bool fits = gateCm >= 118;
        var roads = new[] {
            new LilThinkOption("Arch", 9, 3, 1, allowed: fits),
            new LilThinkOption("Canal", 6, 2, 1),
            new LilThinkOption("Orchard", improved ? 7 : 5, 2, 1)
        };
        var prior = game.Inspect("Nell", "Restock");
        foreach (var road in roads)
        {
            int score = LilThinkDecisions.Score(weights, road, prior);
            int fresh = LilThinkDecisions.Score(weights, road, default);
            string rule = road.Allowed ? "open" : "too narrow";
            Console.WriteLine($"{road.Key} {rule} | fresh {fresh} | score {score}");
        }

        var trip = game.Choose("Nell", "Restock", out var why, roads);
        if (trip.Skipped) { Console.WriteLine("No route"); return; }
        Console.WriteLine($"Winner {trip.Choice} | {why} | {trip.Explanation}");
        // Simulated delivery. In a game, report only after the trip ends.
        trip.Complete(true);
    }

    static readonly LilThinkWeights weights = new LilThinkWeights(3, 2, 2, 6);
    static void Main(string[] args)
    {
        int gate = args.Length == 0 ? 117 : int.Parse(args[0]);
        var plan = new DecisionSetup("Bellwheel1", 2718).Actor("Nell")
            .Weighted("Restock", weights, "Arch", "Canal", "Orchard");
        using var live = plan.Open();
        using var fresh = plan.Open();
        Console.WriteLine("First delivery");
        Dispatch(live, gate, false);
        Console.WriteLine("Second delivery with experience");
        Dispatch(live, gate, true);
        Console.WriteLine("Second delivery with fresh memory");
        Dispatch(fresh, gate, true);
    }
}
~~~

~~~powershell
& $csc /nologo /langversion:8 /platform:x64 /reference:BitTrace.LilThink.dll Route.cs
if ($LASTEXITCODE) { throw 'Route compile failed' }
.\Route.exe
if ($LASTEXITCODE) { throw 'Route test failed' }
.\Route.exe 118
if ($LASTEXITCODE) { throw 'Wider gate test failed' }
~~~

At **117 cm** expect Canal → Canal → Orchard. The second dispatch should say `Memory outweighed value`. Its `available [Canal]` still leaves Orchard legal in the game. At **118 cm**, Arch becomes eligible and wins all three dispatches.

## What to log in your own game

1. Record the original menu, input values, weights, actor ID and game tick. Give each blocked option a host reason.
2. Before deciding, read `Inspect`. Compute the score with that history and with `default`. Log both alongside `Allowed`.
3. Keep the weighted reason from `out string reason` and the returned `Choice`, `Before` and `Available`. Use the chosen option as the action. Avoid treating explanation text as a stable machine interface.
4. Record the actual outcome and the preference returned by `Complete`. A canceled trip carries no lesson. If you need a full explanation after a restart, save your menu and reason with the game. The checkpoint preserves the pending selection and its shortlist.

A higher score means a preference under these weights. This example assumes successful deliveries and makes no claim that the familiar route is faster.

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

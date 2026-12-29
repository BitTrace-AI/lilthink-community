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

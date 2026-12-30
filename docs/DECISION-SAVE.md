# Save game data with a decision session

Windows x64 compiled SDK 1.1.0 · C# 8 · single simulation thread

For a new local save, describe your game fields **once**. LilThink writes them together with the game tick and the full decision session. You own the save slot and the meaning of game fields. Existing session-only Save and Resume calls still use LDS1.

~~~csharp
using System;
using System.IO;
using BitTrace.LilThink;

sealed class Progress : IDisposable
{
    const int Schema = 1;
    public int Chapter;
    public long Tick;
    public readonly int[] Scores = new int[2];
    public LilThinkDecisionSession Session;

    void Fields(WorldFields f)
    {
        f.Field(ref Chapter);
        f.Block(Scores);
    }

    public byte[] Save() => Session.SaveGame(Tick, Schema, Fields);

    public static Progress Load(byte[] data, DecisionSetup plan)
    {
        var saved = DecisionSave.Read(data);
        var next = new Progress { Tick = saved.Tick };
        next.Session = saved.Resume(plan, Schema, next.Fields, candidate =>
        {
            if (next.Chapter < 0) throw new InvalidDataException("Invalid chapter.");
        });
        return next;
    }

    public void Dispose() => Session?.Dispose();
}
~~~

On a new game initialize Session with plan.Open(). Continue using the same decision API. On load assign the returned object only after success, then dispose the old session. Recover any pending work from the **new** session. The example is a class to include in a project, not a console entry point.

| API | Contract |
| --- | --- |
| `session.SaveGame(long tick, int schema, Action<WorldFields> fields)` | Returns one byte array. Positive game schema, nonnegative nondecreasing tick. Captures the existing session, including open offers and pending trips. |
| `DecisionSave.Read(byte[] data, long? expectedTick = null)` | Verify the outer record. Use the returned `int Schema` and `long Tick` properties for plan selection and the host clock. Supply an expected tick when matching a separate world. |
| `saved.Resume(DecisionSetup plan, int schema, Action<WorldFields> fields, Action<LilThinkDecisionSession> validate = null)` | Checks the schema, decision plan and tick. Fills a new host object, requires exact consumption and optionally validates the pair. Returns an owned session. A decode or validation exception disposes the candidate. Discard the partial host object. |

Use `f.Field(ref value)` for int, long, float, byte, bool and string fields. Use `f.Block(array)` for preallocated int[], long[] or byte[] of fixed length. Allocate them before decoding. `f.Reading` is true during restore. Keep field order and types fixed within a schema. Include each game value once. The tick already travels with the record. Do not save a second copy of data owned by the session. Keep callbacks synchronous and free of gameplay changes.

**Changing a layout or roster.** Assign a new positive schema. Switch on the verified Schema to construct the matching empty game and original plan. Pass the expected constant for that plan to Resume. Throw InvalidDataException for unsupported versions. Retain the previous schema and writer for old slots or migrate explicitly. Restore a matching plan including original IDs, order, styles and weights. There is no automatic migration.

**Boundaries.** LDG1 checks version, lengths and SHA-256 for the combined record. LDS1 validates decision state. No extra checksum or binary reader is needed. Your validation callback should check domain constraints, expected posting owners and periods, or trips matching your world. Do not modify the active object during a load. Keep the last good slot until the new one is verified. Use trusted local files only. Digests detect accidental damage and do not authenticate a file. Maximum encoded game fields 16 MiB, decision checkpoint 128 MiB. This synchronous helper returns bytes in memory. The caller handles file writes, backups and storage errors.

## Try a save across two launches

Use a fresh working folder from [standalone Shop](STANDALONE.md) with `BitTrace.LilThink.dll`, the native libraries and `$csc` ready. Save the first block above as `Progress.cs` and the next one as `Reopen.cs`. Keep both out of Unity's Assets folder for this console check.

The first process stores the chapter, two scores and a baker's open offer. The second process recovers that one refusal before recording four more. If you reset the shop or accidentally count a visit twice, the check fails.

~~~csharp
using System;
using System.IO;
using BitTrace.LilThink;

static class Reopen
{
    static void Main(string[] args)
    {
        const string slot = "lesson.ldg";
        var plan = new DecisionSetup("Bakery", seed: 903)
            .Actor("Mara", TradeStyle.Cautious)
            .Price("Bread", QuoteSide.Sell);
        if (args.Length == 0)
        {
            using var game = new Progress { Session = plan.Open(), Chapter = 2, Tick = 17 };
            game.Scores[1] = 8;
            game.Session.Post("Bread", 1, "Mara", stock: 20, target: 20).Record(false);
            using var stream = File.Open(slot, FileMode.CreateNew, FileAccess.Write);
            var data = game.Save();
            stream.Write(data, 0, data.Length);
            Console.WriteLine("Saved one refusal at tick 17");
            return;
        }

        using var loaded = Progress.Load(File.ReadAllBytes(slot), plan);
        var bread = loaded.Session["Bread"];
        if (loaded.Tick != 17 || loaded.Chapter != 2 || loaded.Scores[1] != 8 ||
            bread.Owner != "Mara" || bread.Period != 1 || bread.Offers != 1 || bread.Fills != 0)
            throw new InvalidDataException("Reopened the wrong game.");
        bread.Record(opportunities: 4, filled: 0);
        var next = loaded.Session.Post("Bread", 2, "Mara", stock: 20, target: 20);
        if (next.Last.Opportunities != 5 || next.Price != 1 || next.Current.WithoutMemory != 2)
            throw new InvalidDataException("Unexpected quote or visit count.");
        Console.WriteLine("Restored chapter 2 | 0/5 sold | now 1p | fresh 2p");
    }
}
~~~

~~~powershell
& $csc /nologo /langversion:8 /platform:x64 /reference:BitTrace.LilThink.dll Progress.cs Reopen.cs
if ($LASTEXITCODE) { throw 'Compile failed' }
.\Reopen.exe
if ($LASTEXITCODE) { throw 'Save failed. Use a fresh folder.' }
.\Reopen.exe resume
if ($LASTEXITCODE) { throw 'Resume failed' }
~~~

Expect `Saved one refusal at tick 17` followed by `Restored chapter 2 | 0/5 sold | now 1p | fresh 2p`. The first launch refuses to overwrite `lesson.ldg`. Use a new folder to repeat. For a real game, validate a temporary slot before replacing a known good save. In Unity, keep the session on the simulation thread and release it when its owner is destroyed.

# Activity timelines

[Guide index](README.md) · LilThink 1.1.0 · Windows x64 Mono / IL2CPP

For a stable roster of up to 100,000 characters making [routine decisions](BACKGROUND.md) with delayed outcomes. Follow the [Unity installation guide](UNITY.md). Keep one timeline on the simulation thread. The Rust runtime makes choices and updates experience. The managed SDK runs the activity clock, applies feedback in batches, keeps residents busy and restores outstanding activities. Your game owns destinations, timing policy, stock, presentation and meaning of service.

## First integration

Use BitTrace.LilThink and System.IO. Here profile is a CharacterProfile with three destination needs. Replace the two keys and simple timings with game data. The game can inspect a resident without allocating a scene object. This snippet demonstrates an in-memory paused save.

```csharp
var setup = new CharacterSetup("Market", profile, seed:903);
var keys = new[] { "Ada", "Pip" };
var plan = new ActivityPlan(setup, "Market-v1", keys, 4, new[] { 12 }, 0,
    (slot, need, venue) => new ActivityTiming(3, 2, 3));
using var town = plan.Open();
int stock = 50;
NeedResult Serve(ScheduledTrip job) {
    if (job.Task.Activity != "Food") return NeedResult.Success;
    if (stock == 0) return NeedResult.Failure;
    stock--;
    return NeedResult.Success;
}
for (int t = 1; t <= 30; t++)
    town.Advance(t, setup.All, 32, Serve);
ActivityInfo ada = town.At(0);
LilThinkPreference food = town.Inspect("Ada", "Food");
byte[] bytes = town.Save(f => f.Field(ref stock));
int recovered = 0;
using var reopened = plan.Resume(bytes, f => f.Field(ref recovered));
if (stock != recovered || reopened.Tick != 30 || reopened.At(0).Phase != ada.Phase)
    throw new InvalidDataException();
```

## Contract

- Construct ActivityPlan(setup, schema, keys, reviewsPerDay, intervals, level, timing, wakeSpread=1, rotation=0, groups=1, groupOf=null). Use an empty CharacterSetup roster. Supply unique stable keys in order. Slot equals variant. All use one scheduling level. The review cap and shared legal menu follow OpenRoutineStream. For changing membership, per-actor restrictions or different detail levels use [StreamingPopulation](STREAM.md). Existing stream calls remain supported. No LST1/LST2 conversion.
- timing(slot, activityName, choiceLabel) is a pure rule returning ActivityTiming(travel, stay, returnTicks). Travel must be positive. Stay and return are nonnegative with positive sum. One-way travel can differ from return duration. Travel, stay and return are integer ticks. No rescheduling mid-trip. Version the schema when data layout or game rules change.
- Advance(tick, menu, budget, resolve, started=null, settled=null, ready=null) advances exactly one tick, starting at 1. Run replenishment first. Budget 1..100000 limits decision checks, never due service. Watch LastChecked, LastEvents and NextDue (next planner review). Advance returns starts. Choices stay legal according to the supplied menu at departure. No retroactive cancellation.
- At arrival, resolve(ScheduledTrip job) runs on the owner and returns one NeedResult. Debit the world once here. ready(int slot) signals release from the busy period. Same-tick events use ascending slot order starting at the first slot at or beyond tick * rotation modulo count and wrap. Homecoming advances the next review to at most tick + 1 + ((slot * 31 + tick * 7) modulo wakeSpread). Earlier reviews are retained. Choose the rotation explicitly when residents compete for stock.
- After those events, started(ScheduledTrip job) observes each new departure. Then the SDK completes arrivals once, blocks choices until ready and invokes settled(ScheduledTrip job, NeedResult result) after updating memory. Inspect(job.Key, job.Task.Activity) now shows the updated preference. Log game-specific receipts here. Use job.Before and job.ChoiceReason at departure. Do not resubmit results, advance, dispose or save inside callbacks. Read full state between ticks. A throwing game callback invalidates the current simulation. Recover the world and timeline from a known good save.
- At(slot) is a value view. Index, Started, Arrival, Leave, Ready, Activity, Choice, Pending, Phase, Active and nullable Result describe the current or most recent activity. Phase is Idle, Outbound, AtDestination or Returning. No activity yet means Started=0. Pending holds the actual ScheduledTrip only until service. Result is retained until next departure. No unbounded history. Reacquire views after advancing or reloading. KeyAt(slot), Count, BusyCount, PendingCount and Tick are available.
- ActiveIn(group) and DueAt(futureTick) return transient read-only slot lists. ActiveIn uses the fixed groupOf(slot) projection in 0..groups-1, default zero. It includes all active phases. DueAt includes both arrival and release events. Filter by Pending and Choice to find approaching shoppers. Never rely on presentation list order for outcomes. Never change simulation detail to follow a character.

## Persistence with a single host schema

Use the same field order and version for capture and restore. Prepare empty arrays at the right lengths. Example owner methods with an immutable string and numeric counters per resident follow.

```csharp
struct Receipt { public int visits; public string favorite; }
static void ReceiptFields(WorldFields f, ref Receipt row) {
    f.Field(ref row.visits);
    f.Field(ref row.favorite);
}
void Fields(WorldFields f) {
    f.Field(ref tick);
    f.Block(stock);
    f.Rows(receipts, ReceiptFields);
}
```

- Field supports int, byte, long, float, bool and nullable string passed by ref. Block copies fixed int[], byte[] or long[] columns. Rows copies a value-type array with only primitive values and immutable strings. Use a static pure row function with Field calls. It can branch on fields already processed. During asynchronous encoding it runs on a worker against the copy. Never read live game data or call Unity in the row function. Top-level capture runs synchronously. Never retain the WorldFields object. Reading distinguishes load. Keep up to 16 MiB of encoded game data.
- Use town.SaveAsync(absolutePath, state.Fields). Keep the returned Task and poll it. Call GetAwaiter().GetResult() after completion to catch errors. Prevent overlapping saves or loads. Await outstanding writes before exit. The host copy and native freeze still cost owner time. Each timeline retains its most recent block and value-row buffers to reduce allocations on repeat saves. The first capture can cost more. Write errors leave the prior file intact. Use town.Save(state.Fields) for a paused binary snapshot. WorldFields.Encode(state.Fields) provides just the host bytes for independent test digests. Leave it out of the interactive save path. An empty schema may omit the callback.
- At a pause, create a fresh world and call plan.Resume(File.ReadAllBytes(path), candidate.Fields). LTA1 checks checksum, profile, rules, roster order, tick, current pending tickets, busy state and recomputed deadlines. It rebuilds the queues and groups. Validate game-specific invariants and candidate tick before replacing either live object. Dispose the candidate on failure. Discard previous views and dispose the old timeline only on success. Use trusted local files.
- Windows x64 Mono / IL2CPP release. The gameplay projection can cache deterministic route geometry by slot and venue. Never persist a second timer, feedback ticket, blocked flag or visibility list. A useful regression test changes the pure timing rule on a pending trip and expects the checkpoint to be refused.

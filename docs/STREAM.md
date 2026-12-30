# Stream v1 • one changing population

[Guide index](README.md) · LilThink 1.1.0 · Windows x64 Mono / IL2CPP

For varied routines on coarse tiers use [Routine streams](BACKGROUND.md) with LST2. The original LST1 workflow below remains supported. Follow the [Unity installation guide](UNITY.md) and keep all native libraries with their package. Use a new slot for LST1. Existing fixed scheduled, dynamic and character APIs retain their formats.

Use **StreamingPopulation** for people who can arrive, leave, return or switch simulation detail without losing their preferences. Keep them in this one population even when a visible scene object comes and goes. The game provides who is nearby, when an actor leaves, legal destinations, capacity and actual results. LilThink handles the due queue, needs, destination choice, learned history, batching and snapshot.

## Working example

Use BitTrace.LilThink, System.IO and System.Threading.Tasks. Each growth or calendar need has 2–4 destinations. The stream supports a shared menu narrowed per person. Use the character API for local-only tasks, numeric fact terms, interrupting decisions or shadow comparison. This example creates a new save path in your temporary folder. Use a writable location for game saves. Compile [ExampleProfiles.cs](EXAMPLE-PROFILES.md) with this example.

```csharp
var profile = ExampleProfiles.Markets();
var path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), System.Guid.NewGuid().ToString("N") + ".bin");
var setup = new CharacterSetup("Relay",profile,seed:903); // no setup.Actor calls
int[] intervals = {30,600,3600}; // level 0 most detailed
using var pop = setup.OpenStream(100000,intervals);
for(int i=0;i<100000;i++){
    int level=i<500?0:i<10000?1:2;
    int offset=i<500?i:i<10000?i-500:i-10000;
    int size=i<500?500:i<10000?9500:90000;
    int first=1+offset*intervals[level]/size;
    pop.Arrive("P"+i.ToString("D6",System.Globalization.CultureInfo.InvariantCulture),level,i,first);
}
var jobs=new ScheduledTrip[96];
var answers=new ScheduledResult[96];
pop.Restrict("P000000",setup.All.Only("Meal","Miso"));
for(int t=1;t<=90;t++){
    int n=pop.Decide(t,setup.All,jobs,jobs.Length);
    for(int j=0;j<n;j++){
        bool served=j<48; // replace with game-owned outcome
        answers[j]=new ScheduledResult(jobs[j],served?NeedResult.Success:NeedResult.Failure);
    }
    pop.Complete(t,answers,n);
}
pop.Depart("P000492");
pop.Arrive("P000492",2); // same identity and memory
pop.SetDetail("P000492",0);
byte[] host=System.BitConverter.GetBytes(pop.Tick); // include your world for a real save
Task writing=pop.SaveAsync(path,host);
pop.SetDetail("P000492",1); // affects the live timeline only
writing.GetAwaiter().GetResult(); // automated test only, see player flow below
using var restored=setup.ResumeStream(File.ReadAllBytes(path),100000,intervals,out byte[] world);
if(restored.Tick!=System.BitConverter.ToInt32(world,0) || restored.Detail("P000492")!=0)
    throw new InvalidDataException();
```

## Membership and timing

- One owner thread. Keep setup, population and buffers as fields. Call Dispose on a discarded timeline. Capacity is 1–100000 known keys including away people, with at most two million actor/activity pairs. Count includes away, ActiveCount excludes them. Capacity is fixed at open. Keys are 1–32 ASCII letters, digits, underscore or hyphen starting with a letter. Repeated keys, changed case and colliding stable IDs are rejected.
- Arrive(key,level,variant,firstTick) returns a zero-based slot. A new person starts at the current Tick, with variant defaulting to zero. A return preserves the existing variant, filters and memory. Omit variant when returning. Default first check is Tick+1. Spread initial arrivals as above. Use KeyAt(slot) to inspect a slot, null if vacant. Key is identity. Slots can be reused. Detail(key) returns -1 while away. Variant(key) and Inspect(key,"Meal") work while away. Pending(key) returns the outstanding ScheduledTrip or null.
- Depart(key) stops scheduling and retains the record. Settle unfinished work first. Forget(key) permanently clears an away person and releases the slot. A newly arriving replacement starts neutral. A return catches up need growth at the next check. No orders are invented during absence.
- Supply 1–32 strictly increasing positive tick intervals at open. Choose a level from game proximity or relevance. SetDetail(key,level) preserves memory, pending work and outstanding trip references. Promotion brings a check forward to at most Tick+1. Demotion schedules from the current tick. A pending trip keeps its original start time for the next cadence. Wake(key,at) advances a settled active actor's due time. Idempotent detail assignments never postpone work.
- Restrict(key,menu) narrows the global menu for new starts. An empty intersection disables that need. Pass setup.All to clear. A closure cannot be overridden. See [scheduled batches](SCHEDULED.md) for job fields and settlement. Pass the first n results to Complete. Only live jobs can settle. Tick is the last Decide or Complete tick. LastChecked counts checks including idle people. NextDue returns long.MaxValue for an empty queue. The host controls frame budget and fixed logical time.

## Background saves in a player

1. On the owner thread capture the current host world, tick, current service rules, any pending trip records and versioned scenario binding. Use plain bytes up to 16 MiB. Keep the same tick throughout the call. Use a writable absolute path, one writer per slot, and keep the returned Task. SaveAsync does a short synchronous capture. Serialization, checksumming, flush and same-directory file replacement run on a worker. Subsequent game ticks and changes do not alter this snapshot.
2. Poll task.IsCompleted in Update. Once true, use task.GetAwaiter().GetResult() inside try/catch to surface failure before showing Saved. Never block the play loop. Saving reports an in-flight write. Reject overlapping requests and avoid loading over a pending write. Allow completion on orderly exit. Errors can occur either on submission or via the task. Retain the previous valid slot on failure. Synchronous Save(hostBytes) is for deterministic checks or an explicitly paused game.
3. Load at a pause or scene boundary. ResumeStream validates checksum, exact profile, ID, seed, capacity and intervals. It restores membership and the queue from the data. Do not call Arrive or Schedule again. Check host tick against candidate.Tick, scenario binding, keys, variants and physical tasks independently. Check PendingCount and replace old job references with candidate.Pending(key). Swap only after all checks succeed and dispose the unused instance. Load is synchronous. Use trusted files only. Checksums detect accidental corruption.

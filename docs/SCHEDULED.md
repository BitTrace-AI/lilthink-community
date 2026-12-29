# Shared scheduled populations

[Guide index](README.md) · LilThink 1.0.0 · Windows x64 Mono

Use one ScheduledPopulation for a known list of persistent people. One native Live session holds the roster. Each person has independent needs and destination history. No GameObject is required. Keep changing membership such as new arrivals in a separate [dynamic population](POPULATION.md) with distinct identities. Never give a character two brains.

## Wire it up

Install via the supplied AGENTS.md. Use BitTrace.LilThink and a [CharacterProfile](CHARACTERS.md) with growth or calendar needs, each with 2–4 destinations. The Starport Needs.json works unchanged. No local-only actions, fact inputs, comparison shadow or interrupts on this path. One shared CharacterMenu per call. Variants control initial need spread. The following code belongs on the game timeline thread. Run setup once at a loading boundary.

```csharp
var setup = new CharacterSetup("Relay", profile, seed:903);
for(int i=0;i<100000;i++)
    setup.Actor("P"+i.ToString("D6",System.Globalization.CultureInfo.InvariantCulture), i);
using var crowd = setup.OpenScheduled(); // In a game keep this as a field until shutdown.
crowd.Schedule(0,500,1,30);
crowd.Schedule(500,9500,1,600);
crowd.Schedule(10000,90000,1,3600);
var jobs = new ScheduledTrip[96];
var answers = new ScheduledResult[jobs.Length];
var restricted = setup.All.Only("Meal","Kelp");
for(int tick=1;tick<=3600;tick++) {
    var menu = tick>=600 && tick<1200 ? restricted : setup.All;
    int n=crowd.Decide(tick,menu,jobs,jobs.Length);
    for(int j=0;j<n;j++) {
        ScheduledTrip job=jobs[j];
        // Replace this example capacity with your world logic.
        bool served=j<48;
        answers[j]=new ScheduledResult(job,served?NeedResult.Success:NeedResult.Failure);
    }
    crowd.Complete(tick,answers,n);
}
byte[] save=crowd.Save();
using var restored=setup.ResumeScheduled(save,3600);
```

Use a game tick independent of render rate. Call one iteration per simulation step, with bounded catch-up. The example simulates 60 steps/second. Scale authored need timing accordingly. The host handles capacity, prices, rendering, travel, and whether the work succeeded. Only the first n entries are new. Read job.Key, job.Index (zero-based actor slot), job.Task.Activity, job.Task.Index (need slot), job.Task.Started, job.Choice, job.Before and job.ChoiceReason. Inspect(index,"Meal") returns the current preference without running a decision. The game can retain job objects and report a subset later in any order. Supply an optional LilThinkPreference[] fourth argument to Complete for feedback results in submission order.

## Scheduling contract

* New actors sleep. Schedule(first,count,at,interval) sets the first due tick to at + floor(offset × interval / count), then checks at most once per interval from the actual check. Calls use absolute nonnegative int ticks. Schedule replaces any previous cadence for that range. Sleep(index) parks one person, Schedule(index,1,tick,interval) reactivates them. Wake(index,tick) brings an existing due time forward for an event. Settle outstanding work before changing that actor's schedule.
* Decide(tick,menu,buffer,budget) checks up to budget due people in earliest-time then roster order. Backlog stays queued. LastChecked includes checks with no qualifying need. NextDue is the earliest queued tick, or long.MaxValue if none. Interval(index) is zero for sleeping actors. Use positive budgets up to 100000. A tick jump catches up pressure once and skips missed opportunities. No imaginary visits. Delayed feedback requeues at the later of completion or next due.
* Make menus once. Only("Meal","Kelp") permits Kelp only. Only("Meal") suppresses Meal. Restrictions apply at start. Report actual Success or Failure after execution. Postpone or Abandon cancel destination learning. Never submit stale, duplicate or foreign results. Expected argument errors leave the batch unapplied. On unexpected native failure discard the timeline and reload the last good save.
* At most 100000 stable keys and 2 million actor × activity pairs. Keys follow the character API. Hash collisions fail registration. The sample keys above are checked. Use one setup per roster and finish declaring it before opening. Native destination choices and reports are batched. Needs advance only on checked people and settlement. Time spent initializing, saving and loading is separate from ticking.

## Restart

Save the LSP1 byte array with the host tick, rules, pending actions and world state in one slot. Tick is the last Decide or Complete time. Create the same setup with identical ordered keys, variants, profile, ID and seed. ResumeScheduled(bytes,tick) restores cadence, backlog, sleep, pending work and preferences. Do not reschedule on load. Check PendingCount and Pending(index) against your independent travel records. Replace old job references with the restored ones. Validate the candidate before swapping and dispose the discarded instance. Use a fresh slot distinct from LDP1 or LCW1. This is a synchronous full snapshot for trusted game data. The checksum detects corruption and does not authenticate a sender.

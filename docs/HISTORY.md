# LilThink for Unity · history, interruptions and saves

[Guide index](README.md) · LilThink 1.1.0 · Windows x64 Mono / IL2CPP

Use the supplied package as a local Unity tarball. Start from [activity timelines](LIFECYCLE.md) for Advance, event order, job ownership, groups, host fields and limits. WithHistory opts into LTA2 and extends the fixed-roster API. The base timing callback still gives the normal duration and must stay pure. The host can now revise individual journeys. An ordinary plan keeps LTA1 and all its original semantics.

## Small integration

Use BitTrace.LilThink. This example uses Food, Shift and Tea in a one-column world with an interruption and a validated restore. Compile [ExampleProfiles.cs](EXAMPLE-PROFILES.md) with this example.

```csharp
var profile = ExampleProfiles.Town();
var setup = new CharacterSetup("Market", profile, seed:903);
var plan = new ActivityPlan(setup, "Market-v2", new[]{"Ada","Pip"}, 4,
    new[]{12}, 0, (i,need,place)=>new ActivityTiming(3,2,3)).WithHistory(3);
using var game = new ActivitySession<int[]>(plan, ()=>new[]{5},
    (world,fields)=>fields.Block(world),
    (world,town)=>{ if(world[0]<0)throw new System.IO.InvalidDataException(); });
for(int t=1;t<=30;t++)
{
    game.Town.Advance(t, setup.All, 32,
        job=>{
            if(job.Task.Activity!="Food")return NeedResult.Success;
            if(game.World[0]==0)return NeedResult.Failure;
            game.World[0]--;
            return NeedResult.Success;
        },
        started:job=>game.Town.Revise(job, job.Task.Started+6, 3, tag:7));
}
byte[] saved = game.Snapshot();
game.Restore(saved);
if(game.Town.HistoryCount(0)>0)
{
    ActivityRecord last=game.Town.Recent(0);
    string line=$"{last.Choice} / {last.ChoiceReason} / {last.Result} / {last.Before} -> {last.After}";
}
```

## Save one world

- Construct ActivitySession<State>(plan, ()=>new State(), (s,f)=>s.Fields(f), Validate). The optional Action<State,ActivityTimeline> validates the fresh pair. Pass optional initial:bytes for a direct restart. Use properties pointing to game.World and game.Town. Never cache references across a load. The session owns the timeline.
- Call game.BeginSave(absolutePath) once, keep ticking, call game.PollSave() each frame. It returns true once on completion and throws once for a failed write. Saving stays true until observed. FinishSave waits if needed. Dispose joins the writer on exit. Refuse concurrent save/load and report errors to the user. Capture is synchronous, emission, checksum and replacement run on a worker. Do not save from inside callbacks.
- Pause for game.Load(path) or game.Restore(bytes). Loading is synchronous. Snapshot() makes a paused byte array. Create fresh state in the factory. The validator must only inspect that candidate pair and its own world rules, throwing on invalid data. Failed loads preserve the old pair. On success clear stale views, paths cached for rendering and ticket references. Never mix direct timeline saves with session writes.
- [WorldFields](LIFECYCLE.md) supports ref scalars, primitive columns and pure row serializers in one schema. Limit the game payload to 16 MiB. Version the world schema for changed layout, timing logic, tag meanings or rules. Use trusted local files. LTA2 requires the original plan including ordered identities and depth. Use a new slot. LTA1, LST1 and LST2 are separate.

## Resident evidence

- plan.WithHistory(depth) returns a new plan, depth 1 to 4. After settlement, town.Recent(slot, age) gives ActivityRecord, newest at age 0. Check town.HistoryCount(slot) first. Access is by stable slot. Records hold Activity, Choice, Started, Finished (settlement tick), ChoiceReason, Priority, Before, After, Result and the host's integer Tag. Consult town.At(slot).Pending for the in-progress choice. Pre-service reasons come from the decision, not a reconstructed narrative.
- town.Totals(slot, ruleIndex) or Totals(slot, activityName) returns Starts, Pending (bool), Successes, Failures, Cancelled. Counts cover all time since opening the plan, including entries evicted from the bounded window. Cancelled includes Postpone and Abandon. Query after Advance returns for a consistent view. Store domain-only details such as wages and parcel identity in the host. No need for a second visit ledger.
- Storage per slot beyond LTA1 is 4 × (6 + 3 × needs + 4 × depth) bytes plus one equal capture buffer in memory. Three needs at depth 3 add 108 bytes per resident on disk. Host memory and framing are separate.

## Interrupt and reconsider

- town.Revise(job, arrival, returnTicks, tag) changes an outbound trip. Supply the exact live ScheduledTrip, an absolute future arrival tick, a nonnegative return duration and optional integer tag (default 0). Stay duration is unchanged. Stay plus return must be positive. Call directly in started for that departure or between ticks using town.At(i).Pending. The old deadline is removed. The same choice and feedback ticket survive. town.Tag(i) returns the last supplied tag, including after service, until next departure. Include it again if only changing time.
- town.ReviseReturn(slot, started, readyTick) between steps retimes an existing stop or return. Use the current Started as a guard and a future absolute tick at or after Leave. It never repeats service. Keep a continuous path in the host if already moving.
- town.Cancel(job, homeTicks:3, retry:true) between steps cancels an outbound job at the current tick. The next phase is Returning. The job no longer calls resolve or settled. Positive homeTicks determines the remaining busy period. Postpone requests a normal retry after eligibility and cooldown. With retry:false Abandon clears the retry marker. Neither learns a failure. A retry is a new decision against the current menu. No immediate forced destination or automatic critical-need preemption. Account for any host reservations yourself. Stale, duplicate and foreign jobs are refused.
- World example: Unity builds legal paths, estimates signal and queue time, and can use Recent records for that same choice and route tag to adjust predicted time. Compare alternatives at a real fork. Keep one chosen tag, call Revise and execute the chosen path. A queue delay is not failed service. Store any required path progress, queue and signal state in the world schema. LilThink supplies the trip clock, personal experience and destination decision. The game owns street legality, cost function, route selection and movement. A selected route alone does not demonstrate learning. Compare identical traffic with and without the history term.

Windows x64 Mono / IL2CPP release. No live device, network or Forge model required.

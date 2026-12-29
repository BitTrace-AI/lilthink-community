# Routine streams

[Guide index](README.md) · LilThink 1.0.0 · Windows x64 Mono

For a living town that needs several different activities per day even off screen. This opt-in mode uses [Stream](STREAM.md) membership, batches and feedback with two changes. Each tier has a maximum scheduled gap, and ordinary needs take turns when several are ready. Replace the whole package including the native DLL. Keep old OpenStream saves on ResumeStream. Use a new slot for LST2.

## Start here

Use BitTrace.LilThink and System.IO. Supply a [character profile](CHARACTERS.md) with a 900-tick day and three destination needs. For example Food, Shift and Tea can grow with different initial pressures and use cooldowns 330, 420 and 490. Each needs two or more legal choices in its definition. Give the game enough time for services, travel, and retries.

```csharp
var setup = new CharacterSetup("Port", profile, seed:903);
int[] intervals = {150,190,1250};
const int capacity=100000, reviews=4;
using var pop=setup.OpenRoutineStream(capacity,reviews,intervals);
for(int i=0;i<capacity;i++)
    pop.Arrive("P"+i.ToString("D6",System.Globalization.CultureInfo.InvariantCulture),
               i<360?0:i<1440?1:2,i);
var jobs=new ScheduledTrip[1024];
var done=new ScheduledResult[1024];
for(int tick=1;tick<=900;tick++){
    int count=pop.Decide(tick,setup.All,jobs,jobs.Length);
    for(int j=0;j<count;j++){
        var job=jobs[j];
        // Simple host service limit for this example. Record the actual outcome.
        done[j]=new ScheduledResult(job,j<430?NeedResult.Success:NeedResult.Failure);
    }
    if(count>0)pop.Complete(tick,done,count);
}
byte[] host=System.BitConverter.GetBytes(pop.Tick);
byte[] snapshot=pop.Save(host); // paused test only
using var restored=setup.ResumeRoutineStream(snapshot,capacity,reviews,intervals,out var world);
if(restored.Tick!=System.BitConverter.ToInt32(world,0))throw new InvalidDataException();
```

## What changes

- reviewsPerDay is an integer from 1 through dayTicks. ReviewInterval(level) is min(tier interval, floor(dayTicks / reviewsPerDay)). This gives 150, 190 and 225 ticks above. Use 4 as a starting point for three activities, then measure. A smaller gap costs more work. The old tier still describes simulation detail. ReviewsPerDay is zero on ordinary streams.
- Omit firstTick to spread initial and returning checks deterministically by slot, from Tick+1 to Tick+ReviewInterval(level). An explicit firstTick must be between Tick and Tick+ReviewInterval(level), inclusive. Avoid old 1250-tick offsets. Demotion preserves an earlier review already scheduled. Promotion may wake a settled resident next tick. A pending job stays pending with its new interval measured from departure.
- At each check Rust respects the current shared and personal legal menus, thresholds, cooloffs, retry times and calendar windows. Critical needs take precedence, then commitments. Among ordinary eligible needs, try those without an attempt in the current round first. Within a group higher pressure times weight wins, then profile order. A repeated ordinary winner begins the next round when all currently eligible options already took a turn. An urgent repeat preserves the round. A failed or cancelled attempt counts. A blocked activity never wins. The round survives changing detail, leaving and returning, and save/load. Forget clears it.
- Reviews are opportunities. There is no fixed itinerary, guaranteed service, fabricated activity while away, automatic backfill for skipped ticks or immunity to starvation under continuous emergencies. Drive each logical tick. Pending tasks, closed windows, low budgets or long travel can reduce coverage. Plan at least the sum of active tier sizes divided by their review intervals in checks per tick, with spare capacity for spikes. Track LastChecked, NextDue and distinct **completed** activities per key over multiple days. A short calendar window can be missed.
- Use job.Task.Activity and job.Choice to start the trip. Resolve job.Before and job.ChoiceReason for inspection. Use [scheduled feedback](SCHEDULED.md). Off-screen work may settle immediately and must use the same inventory, costs and success conditions as local work. Recalculate restocking when the number of visits changes. The game owns addresses, route length, walking or driving, parking and the meaning of a shift. Keep these rules out of the preference model.
- For travel, retain the actual pending job until arrival. If returning home occupies the character after feedback, temporarily Restrict the key to a menu with all activities empty (chain Only with the activity name and no choices). Reapply any personal filters at home and Wake the key with a small stagger. Do not wake pending jobs. Keep each key on one timeline.
- SaveAsync and owner-thread rules follow [Stream](STREAM.md). LST2 binds the review rate, capacity, profile, seed, intervals and per-identity attempted bits. Only ResumeRoutineStream accepts LST2. No automatic migration. Capture host state, including routes, timing, stock and travelling vehicles. Validate its version, tick and identity, and rebind outstanding jobs with Pending before swapping. Use trusted local files.

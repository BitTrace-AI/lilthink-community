# LilThink Needs v1 for Unity

[Guide index](README.md) · LilThink 1.1.0 · Windows x64 Mono / IL2CPP

This optional planner uses the BitTrace.LilThink namespace. Keep the existing named world for destination preferences. Add one NeedPlanner per character. The native planner selects the task, LilThinkActor.Choose selects a legal option within it, and the game executes it. No extra runtime install. Do not also schedule the same activities via Routines or an authored sequence.

## Two needs, one clock

```csharp
var p = new NeedPlanner("Jo", 120,
    new NeedRule("Work", initial:55, days:127, start:10, end:32, cooldown:80),
    new NeedRule("Food", initial:65, every:5, rise:5, critical:85, retry:8));
var job = p.Next(10, p.All);                 // Work commitment outranks ordinary hunger
var urgent = p.Next(20, p.All, true);      // Food reaches 85. Work is deferred.
p.Finish(urgent, 23, NeedResult.Success);
var retry = p.Next(28, p.All);              // Work, Retrying is true
```

## Define the resident

Constructor arguments are a stable actor key, day length in integer ticks (1–1,000,000) and 1–32 ordered NeedRule objects. Rules use unique names matching the host's activity keys. The planner can also select a host-only activity such as Sleep. Multiple needs can be mapped to the same world activity by the host. Declarations do not themselves register any destinations.

NeedRule(activity, initial=0, every=1, rise=0, threshold=50, weight=1, relief=100, cooldown=1, retry=5, critical=101, days=0, start=0, end=0)

- Pressure is unmet need from 0 to 100. Every complete interval of every ticks adds rise (0–100). Intervals start at tick 0. The host can instead use rise=0 and Observe(tick,index,pressure) with a measured deficit such as low cash or kit supply. Observe resets that slot's growth clock. Advance(tick) updates all levels without choosing. Repeated calls at the same tick do not add pressure. Ticks must be nondecreasing and fit a nonnegative Int32.
- Only allowed slots past cooldown can start. A critical need (pressure >= critical) beats a due commitment. Commitments beat ordinary needs at or above threshold. Ties within each tier use pressure times weight, then earlier declaration. Threshold and weight are 1–100. Critical is threshold–101, where 101 disables it. Every and retry are 1–1,000,000. Cooldown is 0–1,000,000.
- Optional days is a seven-bit weekly commitment mask. Day zero starts at tick zero. 127 means every day. Start is inclusive, end exclusive, both within the day. Both must be zero if days=0. A commitment promotes the activity even below threshold until a successful task begun within that window. It does not forbid ordinary requests outside it. Use the availability mask for hard time windows. Critical needs can override commitments.
- Success subtracts relief (0–100) from current pressure, floored at zero. The original growth cadence continues. Cooldown runs from settlement. Failure and Postpone keep pressure and mark a retry after retry ticks. Abandon drops the retry marker, retaining the cooldown of retry ticks and pressure. A deferred need must qualify again. A retry is a new task and can select a different destination.

## Run the game

At each decision point obtain allowed as a uint bitmask, bit i for rule i (p.All for all rules, 0 for none). Remove activities with no legal options or insufficient time. Use p.Next(tick, allowed). A null result means idle. Repeated queries return the same Pending object while travelling, even if the mask changes. Do not launch that task twice. Use task.Index, Activity, Reason, Pressure, Score, Started, Retrying and Explanation. Inspect current values with p.Pressure(i), ReadyAt(i), Deferred(i), Tick and Pending.

1. For a new task call actor.Choose(task.Activity, availableNames) once, preserving the trip with the game task. Skipped has no trip to settle. Postpone its task. For a host-only task such as sleeping at home directly execute it.
2. At real arrival call trip.Complete(ok) then p.Finish(task, tick, ok ? NeedResult.Success : NeedResult.Failure). The game owns prices, payments, travel, legality, causes and effects across activities. Update observed deficits from real state. Keep this path synchronous and guard callbacks by current task identity before side effects.
3. When interruptible, retain old=p.Pending before p.Next(tick,allowed,canInterrupt:true). Only a higher-tier commitment or critical need can preempt. If old was non-null and replaced, the planner has already deferred it. Cancel the old LilThinkTrip without feedback and stop the game's old action before starting the replacement. Never Finish the old task again. For a voluntary pause or lost access, cancel its trip and Finish the current task with Postpone or Abandon. Never call Complete(false) for a cancellation.
4. At a stable boundary pair each p.Save() byte array with world.Save() and the host clock, active task, destination and travel state. Use Convert.ToBase64String with JsonUtility. Reconstruct identical planners, call p.Restore(bytes), obtain the new p.Pending reference and match world[actor].Pending(activity) to the game task. Never ask again on load. Reject mismatched host state before swapping. A failed planner restore leaves that planner intact. Earlier task references are invalid after restore. Use separate save slots when bindings or rules change.

Single owner thread. The planner has no unmanaged handle. Snapshots are 100 + 20 bytes per rule per actor, including a binding and checksum for accidental corruption. Trusted local saves only. No continuous optimizer, cross-version migration or automatic handling of host side effects. The planner uses deterministic authored priorities, while destination habits learn from experience.

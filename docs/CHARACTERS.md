# LilThink Characters v1 • Unity quick start

[Guide index](README.md) · LilThink 1.1.0 · Windows x64 Mono / IL2CPP

[Install the local package](UNITY.md) once. Use BitTrace.LilThink. The character API owns the existing native planner, destination trips, feedback and checkpoint. Do not open an extra LilThinkWorld or NeedPlanner for the same characters.

For changing rosters see [Dynamic characters](POPULATION.md) and use OpenDynamic, Arrive, Depart, Inspect and validated ResumeDynamic. The fixed roster example below uses the same profile and decision methods.

## Two tasks and one save

Deserialize this profile with UnityEngine.JsonUtility.FromJson<CharacterProfile>(json). Use a plain file in StreamingAssets. The SDK itself has no UnityEngine dependency.

```json
{"version":1,"dayTicks":120,"rules":[
  {"name":"Work","choices":["Farm","Mill"],"offset":90,"terms":[{"fact":"Coin","factor":-20}],"threshold":50,"weight":2,"cooldown":60,"retry":8},
  {"name":"Food","choices":["Fair","Shop"],"initial":65,"every":5,"rise":5,"threshold":80,"critical":85,"weight":3,"cooldown":72,"retry":8}
]}
```

```csharp
var profile = UnityEngine.JsonUtility.FromJson<CharacterProfile>(json);
var setup = new CharacterSetup("valley", profile, seed:903).Actor("Ada");
using var town = setup.Open();
var ada = town["Ada"];
var work = ada.Observe("Coin",0).Decide(1, setup.All);
var legal = setup.All.Only("Food","Fair");
var food = ada.Observe("Coin",0).Decide(20, legal, canInterrupt:true);
// Stop the old physical movement. LilThink already cancelled its trip.
var checkpoint = town.Save(20);
using var loaded = setup.Resume(checkpoint,20);
var again = loaded["Ada"];
again.Validate(20,1,20,"Fair"); // match the host's in-flight action
var result = again.Complete(again.Pending,23,true);
var retry = again.Observe("Coin",0).Decide(28,setup.All);
```

Here the game authorizes interruption and a real meal succeeds three ticks later. In your game use the actual outcome. The retry is a fresh Work decision. The same code works for a roster. Register each actor key once in stable order. Use a single owner thread and dispose each CharacterWorld.

## Author the relationships

- Profile version 1, dayTicks 1–1,000,000, ordered rules 1–32. Use stable ASCII keys beginning with a letter, up to 32 letters, digits, underscores and hyphens. At least one rule must have 2–4 ordered choices. For a host action such as Sleep set local to true and omit choices. The index is its zero-based position in rules.
- Each rule needs name, threshold and weight (1–100) and retry (1–1,000,000 ticks). Cooldown is 0–1,000,000 ticks. Critical is threshold–100 or zero for disabled. Success removes up to 100 pressure. A failed or postponed task keeps pressure and a retry marker. Abandon omits the marker. All three wait retry ticks before requalification.
- For a growing need, set initial (0–100), optional every (default 1) and rise (0–100). For variation supply both spread and positive stride. Actor(key,variant) accepts a stable nonnegative integer. Initial pressure adds (variant × stride) modulo spread. Initial + spread must be at most 101. For example variants 0, 1, 2 with stride 23 and spread 94 add 0, 23, 46. Set zero or omit both to skip variation.
- For an observed deficit use offset plus terms, instead of growth. LilThink sums offset and each fact × factor, clamps the total to 0–100 and feeds the native planner. Up to 32 distinct terms per rule with nonzero integer factors of magnitude at most 1,000,000. A rule may also specify require and minimum for a hard eligibility check, for example require "Coin" and minimum 1. Every named fact, including required facts, must be supplied before **each** Decide. Observe overwrites earlier values for that frame. Unknown or missing facts fail. ClearObservations discards a partial frame.
- Days is a weekly bit mask, 127 for every day starting at day zero. Use start inclusive and end exclusive inside the day. A positive commitEvery limits the window to variants divisible by that value. Zero applies to all variants. For no shift use zero days, start, end and commitEvery. HasCommitment(index) reports scheduled membership. Critical beats due commitment, which beats ordinary pressure. Within a tier use pressure × weight then declaration order. Only higher tiers can interrupt. A retry still needs to qualify.
- Editing a rule or changing roster order requires a new game. Use a stable setup id and seed. The setup compiles a copy of the profile at construction. Use compare:true only to add a separate no-feedback actor world for debugging. Comparison then holds the alternative destination under the same offers. It cannot change the real choice.

## Integrate an existing game

1. Keep one reference to town[key] per character. Report game facts and pass an explicit menu. setup.All means every declared destination is legal. Chain Only(activity, legalNames) to narrow it, or Only(activity) to disable that task. Reuse menus. Allowed is the most recent eligibility mask after required facts, before priority and cooldown. Check Pressure(index), Deferred(index), ReadyAt(index) and Tick. Inspect(activity) reads learned preferences for destination rules.
2. Retain old = actor.Pending. Call actor.Decide(tick, menu, canInterrupt) once even during an uninterrupted rest. It returns null if idle or the same object if continuing. If old equals the result, do not depart again. If old is replaced, stop that movement. The old task is already deferred and its trip cancelled without feedback. Run any new movement using the returned Activity and Choice. Local tasks have null Choice. Changing a menu affects new starts. On physical loss of access explicitly call actor.Finish(old, tick, NeedResult.Postpone) and stop movement before the next Decide. For a deliberate cancellation without retry use NeedResult.Abandon.
3. The returned CharacterDecision exposes Index, Activity, Started, Reason (need tier), Retrying, Pressure at start, Score, Explanation, Choice, ChoiceReason (string), ChoiceExplanation, Available, Before and Comparison. A local task has no destination information. Use these fields for displays and logs. No travel, market, inventory or financial changes happen inside LilThink.
4. At arrival first check the original decision is still actor.Pending before applying physical effects. Execute once, then call actor.Complete(decision, tick, success) once. It returns the updated LilThinkPreference. A wrong actor, old decision or duplicate callback is rejected. Never send a failure for a cancelled action. The host owns what counts as a success and when to stop a trip.
5. At a stable boundary, save town.Save(clock) once for the entire roster. Pair the returned bytes with physical state, host clock and pending movements in one host save. For JsonUtility use Convert.ToBase64String. Keep the host checksum. Use a new save slot. Load into a temporary world with setup.Resume(bytes, clock). Reacquire characters and Pending. Validate(tick, activeIndex, startTick, choice) checks against host state. Use -1 when idle, null choice for local. Inactive actors may have stopped earlier, so use their last tick. Also check your own travel times, locations and world constraints. Dispose a rejected candidate before swapping. Never decide again to reconstruct an unfinished action.

Snapshots include a checksum, clock, binding, optional comparison world, live preferences, pending actions and every planner. The binding covers the compiled rules, mapping, roster, variants, seed and comparison mode. Equivalent JSON whitespace is immaterial. Trusted local saves only. No migration from older split saves. Tick is nonnegative Int32 and must not decrease. This first facade uses Live context 0. Existing lower-level APIs remain available for existing games.

## How small is a habit?

One character’s preference for one activity uses **four bytes** in the core habit record. Each of four contexts holds a favorite and its strength in one byte. The character planner uses the first context. Five activities therefore use 20 bytes for habit values alone. The game, social state, character schedules, pending actions and save headers use additional space.

A preference summarizes outcomes. If the player should see every event, keep a game log as well. [Try two markets](LOCKPORT.md) or [return to LilThink](../README.md).

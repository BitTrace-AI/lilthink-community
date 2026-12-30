# LilThink · reactions

[Guide index](README.md) · LilThink 1.1.0 · Windows x64 Mono / IL2CPP

Use the complete local UPM package, including all four Windows x64 plugins. Read [calendars](CALENDAR.md) for duty, sleep and offers and [sessions](HISTORY.md) for persistence. This layer is optional. It does not schedule trips, move people, detect events, dispatch responders, invent observations, harm anyone or override the game's legal choices.

## First decision

Use BitTrace.LilThink. One person receives the same stimulus a day apart. The negative feedback is a test input. For gameplay report the observed result of executing the selected action.

~~~csharp
var minds = new ReactionBank(1, i => new Personality(50,50,50,50));
var first = minds.Observe(0,1,10,Stimulus.Disturbance,70,Reaction.All);
minds.Resolve(0,1,ReactionResult.Bad);
var second = minds.Observe(0,2,1450,Stimulus.Disturbance,70,Reaction.All);
if (first.Action == second.Action || minds.Bias(0,Stimulus.Disturbance,first.Action) != -48)
    throw new System.InvalidOperationException();
minds.Resolve(0,2,ReactionResult.Neutral);
~~~

## One owner thread

- Put one ReactionBank per world next to your host data. Example field inside State is `public ReactionBank minds = new ReactionBank(100000,i=>Personality.FromSeed(701,i));`. Call `minds.Fields(f);` once inside its top-level Fields(WorldFields f) method, in the same order on load and save. Change your schema identity and use a new slot. Always use the new World after load. No old references. Include ongoing event ID, witnesses, locations, movement and deadlines in the host fields. Never write a second sidecar. This adds 44 bytes per person plus a short identity and two column lengths within the 16 MiB host allowance.
- Use 1..100000 fixed, stable indices in the same order as your ActivityPlan. Profile(i) exposes Courage, Aggression, Curiosity, Empathy, each 0..100. Generate with FromSeed(seed,index) or set individually in that order. A different profile table is rejected on load.
- Send actual observers only. Use an increasing positive serial per person, absolute simulated minute since the town started and an intensity of 0..100. Minute must not predate their last observation. One unresolved event per person. Do not re-observe during drawing or load. Inspect(i,minute) is read-only. It returns Serial (0 if none), Minute of observation, Kind, Action, Pending, Result, current Fear, Anger, Stress, and the winning Score and MemoryTerm at observation.
- Legal flags are Reaction.Flee, Freeze, Call, Watch, Help, Fight. Combine with |. The empty menu is invalid. Stimulus.Disturbance accepts any nonempty subset. For Stimulus.Fire and Stimulus.Crash remove Fight, e.g. `Reaction.All & ~Reaction.Fight`. Fight means a game-defined stand or confront intent. No combat execution is included. Avoid offering actions the host cannot perform. A Call decision can start a request to a responder using the [calendar](CALENDAR.md) API. A reaction never steals an existing trip. Restrict eligibility or use the explicit trip interruption API as appropriate.
- Resolve(i,serial,ReactionResult.Good) once after a successful outcome. Bad and Neutral are alternatives. Bad subtracts 48 and Good adds 48 from/to that action's score on later events of that kind, capped at ±96. Neutral leaves the score unchanged. Bias(i,kind,singleAction) exposes this term. Inspect.Result is meaningful only when Serial > 0 and Pending is false. Duplicate and stale feedback are rejected.
- All actions compete by deterministic integer score from traits, stimulus, emotion and their own memory. Ties use flag order. New observations add fear, anger and stress. Between observations they drop toward zero by one per 2, 3 and 4 simulated minutes respectively. Reading does not accelerate recovery. Long-term bias persists across days, by stimulus class and action, independent of location. This is a compact gameplay policy with authored rules and outcome feedback. It has no psychological calibration or online model training.
- For a fair comparison, replay the same people, intensity, choices and timing after recovery. Compare with neutral feedback from a matching checkpoint. Show people who stayed consistent too. If you force an action by providing one option, label it as constrained.

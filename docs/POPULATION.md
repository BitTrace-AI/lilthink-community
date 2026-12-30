# Dynamic characters in Unity

[Guide index](README.md) · LilThink 1.1.0 · Windows x64 Mono / IL2CPP

For a changing population call OpenDynamic once, Arrive on entry and Depart after the last task settles. Get a read-only snapshot with Inspect even if the person is away. Keep using [Characters](CHARACTERS.md) for decisions and outcomes. All earlier fixed and dynamic calls remain available.

## First visit through restart

Use the two-need JSON from [Characters](CHARACTERS.md) as profile. Import BitTrace.LilThink. The game confirms the job succeeded at tick 802. The worker leaves one tick later.

```csharp
var setup = new CharacterSetup("harbor", profile, seed:903);
using var people = setup.OpenDynamic();
var visitor = people.Arrive("Rin", 800, variant:7);
var job = visitor.Observe("Coin",0).Decide(800, setup.All.Only("Work","Mill"));
visitor.Complete(job, 802, true);
var left = people.Depart("Rin", 803);
var manifest = new[] { new CharacterBinding("Rin", 7, false, 802) };
byte[] save = people.Save(810, manifest);
using var resumed = setup.ResumeDynamic(save, 810, manifest);
var away = resumed.Inspect("Rin");
var preference = away.Preference("Work"); // Mill 2/5, no activation
var back = resumed.Arrive("Rin", 820);    // existing variant and experience
```

## Upgrading an existing game

- Keep the setup ID, profile, seed, comparison mode and stable actor keys. OpenDynamic takes no Actor declarations. Arrive(key, tick, variant) replaces the IsAway then Register or Restore branch. For a known return, omitting variant preserves it. A new arrival defaults to variant zero. Duplicate active arrivals, case-only aliases, numeric ID collisions or an explicit changed variant fail. Use exact 1–32 character ASCII keys beginning with a letter, followed by letters, digits, underscores or hyphens. The seat, ship and display name belong to the host.
- New arrivals start at the arrival tick with authored pressure. Returning characters catch up on timed growth and cooldowns with no invented decisions or service. Use actor.Tick to initialize or refresh the host record. Use the same nondecreasing Int32 clock across all actors and save operations. One owner thread.
- Settle Pending with the real outcome or explicitly Finish with NeedResult.Postpone or NeedResult.Abandon for a cancellation. Complete or ClearObservations for any unfinished observation frame. Depart(key, tick) returns the same kind of snapshot as Inspect and releases the session. An outstanding task or partial observation blocks departure. Discard the old actor handle. Forget(key, tick) permanently releases an **away** identity in this timeline. A later Arrive of that key starts fresh. The game owns retirement policy.
- Inspect(key) returns detached CharacterInfo with Key, Active, Variant, Tick (last planner tick), nullable DepartedAt, Index (-1 idle), Started, Choice, Pressure(activity) and Preference(activity). A local task has no learned favorite. Away values describe the last planner state and never advance the clock. Query again for later state. Unknown or forgotten keys throw. IsActive(key) and IsAway(key) both return false for unknown identities. ActiveCount and AwayCount count registered people. Inspect never opens another population. Use people[key] only for active people and always reacquire Pending from that handle after load.

## One host manifest, one candidate

Provide an IEnumerable<CharacterBinding> covering **every** retained person once, in any order, including away records and archived visitors. Exclude future arrivals, retired keys and host-only actors. Derive these rows from saved host data independently of LilThink. The following helper shows the mapping for a game with stored character fields.

```csharp
CharacterBinding Bind(string key, int variant, bool present, int actorTick,
                      int taskIndex, int startTick, string destination)
    => new CharacterBinding(key, variant, present, actorTick, taskIndex, startTick, destination);
```

Use the last actor tick from Decide, Complete, Finish or Arrive. This can be earlier than the departure tick or world clock. An idle or away row has index -1, start 0 and null or empty choice. An unfinished local task has an index and start but no choice. Destination tasks use the exact offered choice. Preserve this data on departure. Use people.Validate(rows) alone to check a live manifest. Save(clock, rows) checks it before saving. ResumeDynamic(bytes, clock, rows) rejects and disposes a mismatched candidate. Both operations reject incomplete or duplicate identities, wrong case, variant, presence, tick or pending task. Do not build the manifest from the candidate itself.

Save the returned LDP1 bytes, game clock, physical and economic state atomically. On load validate physical locations, seats, timing, money and other game rules separately. Reacquire live people and their Pending, verify movement targets and only then swap populations. Dispose a failed candidate if your physical checks reject it. Dispose the old population on success. Never issue a fresh decision to recreate a trip. Inspect can replace duplicate cached preference text or a temporary second population. Retain any history you actually want to show.

## Compatibility and costs

0.8 dynamic LDP1 bytes and fixed LCW1 bytes are unchanged. Save(clock) and ResumeDynamic(bytes, clock) remain available without host validation. A changed host schema may still need a new slot. No fixed-to-dynamic conversion. Trusted local files only. The checksum detects corruption. The actor key, profile, seed, mapping and comparison mode must match.

Each active identity uses its own native session, two in comparison mode. Away identities hold serialized records and read-only summaries. Resuming validates each entry, including away state. It costs time and space proportional to retained identities. Prefer fixed rosters when membership never changes. Test your population, target hardware and available memory before selecting a frame budget.
